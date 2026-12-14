using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Fallout.Common;
using Fallout.Common.Tooling;
using Fallout.Common.Utilities;
using Fallout.Core;
using Serilog;
using static Fallout.Common.Utilities.ReflectionUtility;

namespace Fallout.Build.Execution;

/// <summary>
/// Finds the value of a build parameter, and describes <c>[Parameter]</c> members (names, descriptions, value sets).
/// </summary>
/// <remarks>
/// <para>
/// The static members describe a <c>[Parameter]</c> member and do not depend on a run.
/// The instance members look up values. <see cref="GetParameter(string, Type, char?)"/> checks these sources in order:
/// commit message, command line, positional command-line arguments, environment variables, parameter files.
/// </para>
/// <para>
/// Each build run has its own instance, owned by <see cref="BuildContext.Parameters"/>. The two settable sources
/// (<see cref="ArgumentsFromFilesService"/> and <see cref="ArgumentsFromCommitMessageService"/>) are therefore
/// discarded when the run ends. The static <see cref="Instance"/> returns the instance of the current
/// <see cref="BuildContext"/>. Outside a run, it returns one shared instance.
/// </para>
/// </remarks>
internal partial class ParameterService(
    Func<ArgumentParser> argumentParserProvider,
    Func<IReadOnlyDictionary<string, string>> environmentVariablesProvider)
{
    /// <summary>Reads arguments from parameter files. Set by <c>ArgumentsFromParametersFileAttribute</c>.</summary>
    internal Func<string, Type, object> ArgumentsFromFilesService;

    /// <summary>Reads arguments from the commit message. Set by <c>ArgumentsFromGitCommitMessageAttribute</c>.</summary>
    internal ArgumentParser ArgumentsFromCommitMessageService;

    private ArgumentParser ArgumentsParser => argumentParserProvider.Invoke();

    private IReadOnlyDictionary<string, string> Variables => environmentVariablesProvider.Invoke();

    public static string GetParameterDashedName(MemberInfo member)
    {
        return GetParameterDashedName(GetParameterMemberName(member));
    }

    public static string GetParameterDashedName(string name)
    {
        return name.SplitCamelHumpsWithKnownWords().JoinDash().ToLowerInvariant();
    }

    public static string GetParameterMemberName<T>(Expression<Func<T>> expression)
    {
        var member = expression.GetMemberInfo();
        return GetParameterMemberName(member);
    }

    public static string GetParameterMemberName(MemberInfo member)
    {
        var attribute = member.GetCustomAttribute<ParameterAttribute>().NotNull();
        var prefix = member.DeclaringType.NotNull().GetCustomAttribute<ParameterPrefixAttribute>()?.Prefix;
        return prefix + (attribute.Name ?? member.Name);
    }

    public static string GetParameterDescription(MemberInfo member)
    {
        var attribute = member.GetCustomAttribute<ParameterAttribute>().NotNull();
        return attribute.Description?.TrimEnd('.');
    }

    public static IEnumerable<(string Text, object Object)> GetParameterValueSet(MemberInfo member, object instance)
    {
        var attribute = member.GetCustomAttribute<ParameterAttribute>().NotNull();
        var memberType = member.GetMemberType().GetScalarType();

        IEnumerable<(string Text, object Object)> TryGetFromValueProvider()
        {
            if (attribute.ValueProviderMember == null)
            {
                return null;
            }

            var valueProviderType = attribute.ValueProviderType ?? instance.GetType();
            var valueProvider = valueProviderType
                .GetMember(attribute.ValueProviderMember, All)
                .SingleOrDefault()
                .NotNull($"No single provider '{valueProviderType.Name}.{member.Name}' found");

            Assert.True(valueProvider.GetMemberType() == typeof(IEnumerable<string>),
                $"Value provider '{valueProvider.Name}' must be of type '{typeof(IEnumerable<string>).GetDisplayShortName()}'");

            return valueProvider.GetValue<IEnumerable<string>>(instance).Select(x => (x, (object)x));
        }

        IEnumerable<(string Text, object Object)> TryGetFromEnumerationClass() =>
            memberType.IsSubclassOf(typeof(Enumeration))
                ? memberType.GetFields(BindingFlags.Public | BindingFlags.Static).Select(x => (x.Name, x.GetValue()))
                : null;

        IEnumerable<(string Text, object Object)> TryGetFromEnum()
        {
            var enumType = memberType.IsEnum
                ? memberType
                : Nullable.GetUnderlyingType(memberType) is { } underlyingType && underlyingType.IsEnum
                    ? underlyingType
                    : null;

            return enumType?.GetEnumNames().Select(x => (x, Enum.Parse(enumType, x)));
        }

        try
        {
            return (attribute.GetValueSet(member, instance) ??
                    TryGetFromValueProvider() ??
                    TryGetFromEnumerationClass() ??
                    TryGetFromEnum())
                ?.OrderBy(x => x.Item1);
        }
        catch (Exception exception)
        {
            Log.Warning(exception.Unwrap(), "Could not resolve value-set for {Parameter}", member.GetDisplayName());
            return null;
        }
    }

    public static object GetFromMemberInfo(MemberInfo member, Type destinationType, Func<string, Type, char?, object> provider)
    {
        var attribute = member.GetCustomAttribute<ParameterAttribute>().NotNull();
        var separator = (attribute.Separator ?? string.Empty).SingleOrDefault();
        return provider.Invoke(GetParameterMemberName(member), destinationType ?? member.GetMemberType(), separator);
    }

    public object GetParameter(string parameterName, Type destinationType, char? separator)
    {
        object TryFromCommandLineArguments() =>
            HasCommandLineArgument(parameterName)
                ? GetCommandLineArgument(parameterName, destinationType, separator)
                : null;

        object TryFromCommandLinePositionalArguments() =>
            parameterName == Constants.InvokedTargetsParameterName
                ? GetPositionalCommandLineArguments(destinationType, separator)
                : null;

        object TryFromEnvironmentVariables() =>
            GetEnvironmentVariable(parameterName, destinationType, separator);

        // TODO: nuke <target> ?
        object TryFromProfileArguments() =>
            // ArgumentsFromFilesService?.GetNamedArgument(parameterName, destinationType, separator);
            ArgumentsFromFilesService?.Invoke(parameterName, destinationType);

        object TryFromCommitMessageArguments() =>
            ArgumentsFromCommitMessageService?.GetNamedArgument(parameterName, destinationType, separator);

        return TryFromCommitMessageArguments() ??
               TryFromCommandLineArguments() ??
               TryFromCommandLinePositionalArguments() ??
               TryFromEnvironmentVariables() ??
               TryFromProfileArguments();
    }

    private object GetCommandLineArgument(string argumentName, Type destinationType, char? separator)
    {
        return ArgumentsParser.GetNamedArgument(argumentName, destinationType, separator);
    }

    private object GetCommandLineArgument(int position, Type destinationType, char? separator)
    {
        return ArgumentsParser.GetPositionalArgument(position, destinationType, separator);
    }

    private object GetPositionalCommandLineArguments(Type destinationType, char? separator = null)
    {
        return ArgumentsParser.GetAllPositionalArguments(destinationType, separator);
    }

    private bool HasCommandLineArgument(string argumentName)
    {
        return ArgumentsParser.HasArgument(argumentName);
    }

    private object GetEnvironmentVariable(string variableName, Type destinationType, char? separator)
    {
        static string GetTrimmedName(string name)
            => new(name.Where(char.IsLetterOrDigit).ToArray());

        if (!Variables.TryGetValue(variableName, out var value))
        {
            var trimmedVariableName = GetTrimmedName(variableName);

            // Prefixed names are matched before the bare parameter name. Otherwise an unrelated
            // bare variable would shadow the prefixed one, for example the HOST variable that login
            // shells on openSUSE export would shadow FALLOUT_HOST.
            var prefixedValues = Variables
                .Where(x => GetTrimmedName(x.Key).EqualsOrdinalIgnoreCase($"FALLOUT{trimmedVariableName}") ||
                            GetTrimmedName(x.Key).EqualsOrdinalIgnoreCase($"NUKE{trimmedVariableName}")).ToList();

            var alternativeValues = prefixedValues.Count > 0
                ? prefixedValues
                : Variables.Where(x => GetTrimmedName(x.Key).EqualsOrdinalIgnoreCase(trimmedVariableName)).ToList();

            if (alternativeValues.Count > 1)
            {
                Log.Warning("Could not resolve {VariableName} since multiple values are provided", variableName);
            }

            if (alternativeValues.Count == 1)
            {
                value = alternativeValues.Single().Value;
            }
            else
            {
                return destinationType.GetDefaultValue();
            }
        }

        try
        {
            return Convert(value, destinationType, separator, booleanDefault: false);
        }
        catch (Exception ex)
        {
            // The environment is shared with the operating system, so an unrelated variable such as
            // the Unix HOST can match a parameter by accident. Built-in parameters are also resolved
            // in FalloutBuild's static constructor, where throwing aborts the process before any
            // target runs. Warn and use the default instead.
            Log.Warning(
                "Could not resolve {VariableName} from environment variable value {Value}. Using the default value instead. {Reason}",
                variableName,
                value,
                ex.Message);

            return destinationType.GetDefaultValue();
        }
    }
}
