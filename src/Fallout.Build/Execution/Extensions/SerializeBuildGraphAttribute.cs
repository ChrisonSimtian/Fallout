using System;
using System.Collections.Generic;
using System.Reflection;
using Fallout.Common.Execution;
using Fallout.Common.ValueInjection;
using Fallout.Common.IO;
using Serilog;

namespace Fallout.Build.Execution.Extensions;

/// <summary>
/// Writes <c>build-graph.json</c> into the temporary directory when the build starts.
/// It writes the file again each time a target changes state.
/// Editor tooling (the VS Code extension) can watch the file and show the run live.
/// The graph content comes from <see cref="BuildGraphUtility"/>. This attribute only handles
/// the build hooks and the file write. A write failure never fails the build.
/// </summary>
internal class SerializeBuildGraphAttribute : BuildExtensionAttributeBase,
    IOnBuildInitialized, IOnTargetRunning, IOnTargetSucceeded, IOnTargetFailed, IOnTargetSkipped
{
    private const string GraphFileName = "build-graph.json";

    // Guards the file write only. The executor updates target.Status in place,
    // so each write reads the current statuses from the same target collection.
    private readonly object writeLock = new();
    private IReadOnlyCollection<ExecutableTarget> targets;
    private string falloutVersion;
    private IReadOnlyCollection<MemberInfo> parameters;

    private AbsolutePath GraphFile => Build.TemporaryDirectory / GraphFileName;

    public void OnBuildInitialized(
        IReadOnlyCollection<ExecutableTarget> executableTargets,
        IReadOnlyCollection<ExecutableTarget> executionPlan)
    {
        targets = executableTargets;
        falloutVersion = FindFalloutVersion();
        // Same set as --help: listed parameters only, including those inherited from components.
        parameters = ValueInjectionUtility.GetParameterMembers(Build.GetType(), includeUnlisted: false);
        WriteGraph();
    }

    // Each transition writes the whole graph again. The executor sets target.Status
    // before it calls these hooks, so the file shows the change that just happened.
    public void OnTargetRunning(ExecutableTarget target) => WriteGraph();

    public void OnTargetSucceeded(ExecutableTarget target) => WriteGraph();

    public void OnTargetFailed(ExecutableTarget target) => WriteGraph();

    public void OnTargetSkipped(ExecutableTarget target) => WriteGraph();

    private void WriteGraph()
    {
        try
        {
            var json = BuildGraphUtility.GetJsonString(targets, falloutVersion, parameters);
            lock (writeLock)
            {
                GraphFile.WriteAllText(json);
            }
        }
        catch (Exception exception)
        {
            // Emission is a convenience for editor tooling — never let it break a build.
            Log.Verbose(exception, "Failed to emit {GraphFileName}", GraphFileName);
        }
    }

    // Mirrors Fallout.Migrate: the informational version of the running Fallout assembly, up to the
    // build-metadata separator, so the pin aligns with the running tool. Null when unstamped.
    private static string FindFalloutVersion()
        => BuildGraphUtility.NormalizeVersion(
            typeof(SerializeBuildGraphAttribute).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion);
}
