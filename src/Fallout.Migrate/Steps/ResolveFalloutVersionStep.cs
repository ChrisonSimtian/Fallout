using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Fallout.Common.Tooling;
using Fallout.Migrate.Common;
using Spectre.Console;

namespace Fallout.Migrate.Steps;

// Pinned into migrated `<PackageReference Include="Fallout.X" Version="..." />` lines.

// Prefers the latest published, non-prerelease Fallout.Common version from NuGet within the
// running tool's own major (calendar year), so a migration always pins to what's actually
// installable without jumping to a newer, potentially breaking yearly major the tool wasn't
// built against. Falls back to the running migrate tool's own SemVer (Nerdbank.GitVersioning,
// set on AssemblyInformationalVersion) when NuGet can't be reached (offline, corporate proxy,
// etc.) or has no matching-major stable release yet. For dev/local builds without a `+` in
// InformationalVersion (i.e. no build-metadata suffix), falls back further to a
// known-published floor so we never emit a bogus pin like Version="LOCAL".

/// <summary>
/// Resolves the Fallout version to pin and stores it on <see cref="MigrationContext.FalloutVersion"/>.
/// Must run first in <see cref="Migration.steps"/>: <see cref="Steps.RewriteCsprojsStep"/> reads the
/// resolved version to pin rewritten package references.
/// </summary>
internal sealed class ResolveFalloutVersionStep : IMigrationStep
{
    /// <summary>
    /// The version to fall back to when the assembly carries no build-metadata suffix.
    /// </summary>
    private const string Fallback = "10.5.0";

    /// <summary>
    /// The NuGet package whose latest stable version is used to pin migrated references.
    /// </summary>
    private const string PackageId = "fallout.common";

    /// <summary>
    /// The dotnet-tool package id pinned in a migrated <c>dotnet-tools.json</c>. Resolved separately
    /// from <see cref="PackageId"/>: the tool id was introduced later, so it has its own, much
    /// shorter, set of published versions (#575).
    /// </summary>
    private const string ToolPackageId = RewriteToolManifestStep.CurrentToolId;

    /// <summary>
    /// How long a NuGet lookup may take before the migration treats NuGet as unreachable.
    /// </summary>
    private static readonly TimeSpan lookupTimeout = TimeSpan.FromSeconds(3);

    /// <inheritdoc />
    public async Task ExecuteAsync(MigrationContext context, Summary summary)
    {
        string localVersion = ResolveFromAssembly();
        int localMajor = ExtractMajor(localVersion);

        string nuGetVersion = await FindLatestVersion(PackageId, localMajor, includePrereleases: false);
        if (nuGetVersion is not null)
        {
            AnsiConsole.MarkupLineInterpolated(
                $"[grey]Resolved Fallout version [bold]{nuGetVersion}[/] from NuGet (latest stable {localMajor}.x release).[/]");

            context.FalloutVersion = nuGetVersion;
        }
        else
        {
            AnsiConsole.MarkupLineInterpolated(
                $"[grey]No stable {localMajor}.x release found on NuGet; using the running tool's own version [bold]{localVersion}[/].[/]");

            context.FalloutVersion = localVersion;
        }

        context.ToolVersion = await ResolveToolVersion(localMajor);
    }

    /// <summary>
    /// Resolves the version to pin for <see cref="ToolPackageId"/>, preferring the latest stable
    /// release within <paramref name="major"/> and falling back to the latest prerelease when the id
    /// has no stable release yet.
    /// </summary>
    /// <param name="major">The major version to restrict the lookup to.</param>
    /// <returns>The version to pin, or <c>null</c> when NuGet could not be reached or has nothing for this major.</returns>
    /// <remarks>
    /// Resolves quietly. Warning about a prerelease pin, or failing because nothing resolved, is
    /// <see cref="RewriteToolManifestStep"/>'s job — it is the only step that knows whether the repo
    /// being migrated has a tool manifest for this to matter to.
    /// </remarks>
    private static async Task<string> ResolveToolVersion(int major)
    {
        return await FindLatestVersion(ToolPackageId, major, includePrereleases: false)
               ?? await FindLatestVersion(ToolPackageId, major, includePrereleases: true);
    }

    /// <summary>
    /// Looks up the latest version of <paramref name="packageId"/> within <paramref name="major"/>,
    /// giving up after <see cref="lookupTimeout"/>.
    /// </summary>
    /// <returns>The version, or <c>null</c> when NuGet could not be reached or has no match.</returns>
    private static async Task<string> FindLatestVersion(string packageId, int major, bool includePrereleases)
    {
        using CancellationTokenSource timeout = new(lookupTimeout);
        return await NuGetVersionResolver.FindLatestVersion(packageId, major, includePrereleases, timeout.Token);
    }

    /// <summary>
    /// Reads the tool assembly's <see cref="AssemblyInformationalVersionAttribute"/> and strips the
    /// build-metadata suffix, falling back to <see cref="Fallback"/> when none is present.
    /// </summary>
    /// <returns>The Fallout version to pin into rewritten package references.</returns>
    private static string ResolveFromAssembly()
    {
        string informational = typeof(ResolveFalloutVersionStep).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion;

        if (string.IsNullOrEmpty(informational))
        {
            return Fallback;
        }

        int plusIndex = informational.IndexOf('+');
        if (plusIndex == -1)
        {
            return Fallback;
        }

        return informational[..plusIndex];
    }

    /// <summary>
    /// Extracts the major version segment (e.g. the calendar year) from a version string, ignoring
    /// any prerelease or build-metadata suffix.
    /// </summary>
    /// <param name="version">A version string such as <c>"2026.1.0-preview.134"</c>.</param>
    /// <returns>The parsed major version.</returns>
    private static int ExtractMajor(string version)
    {
        int dotIndex = version.IndexOf('.');
        string majorSegment = dotIndex == -1 ? version : version[..dotIndex];

        return int.Parse(majorSegment, CultureInfo.InvariantCulture);
    }
}
