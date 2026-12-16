using System;
using System.IO;
using Fallout.Common.IO;

namespace Fallout.Migrate.Common;

/// <summary>
/// Plain data carried between <see cref="Migration"/> and each <see cref="IMigrationStep"/>.
/// Holds no behavior itself; see <see cref="MigrationFileOperations"/> for the shared
/// file-walking / rewrite-application helpers steps call into.
/// </summary>
internal sealed class MigrationContext
{
    /// <summary>The repository root being migrated.</summary>
    public required AbsolutePath RootDirectory { get; init; }

    /// <summary>When <c>true</c>, steps must report intended changes without writing them.</summary>
    public required bool DryRun { get; init; }

    /// <summary>
    /// When <c>true</c>, <see cref="Fallout.Migrate.Steps.SwitchGlobalToolStep"/> may change which
    /// tools are installed machine-wide.
    /// </summary>
    /// <remarks>
    /// Off unless the user passed <c>--switch-global-tool</c>: migrating a repository must not install
    /// or uninstall software by surprise, and the specs run the real pipeline with <c>dryRun: false</c>.
    /// </remarks>
    public bool SwitchGlobalTool { get; init; }

    /// <summary>The writer steps use to report progress.</summary>
    public required TextWriter Log { get; init; }

    /// <summary>
    /// The Fallout version to pin in rewritten package references.
    /// Set by <see cref="Fallout.Migrate.Steps.ResolveFalloutVersionStep"/>, which always runs first;
    /// subsequent steps read it.
    /// </summary>
    public string FalloutVersion { get; internal set; }

    /// <summary>
    /// The version to pin for the <c>fallout.globaltool</c> dotnet tool in a rewritten
    /// <c>dotnet-tools.json</c>, or <c>null</c> when it could not be resolved.
    /// </summary>
    /// <remarks>
    /// Tracked separately from <see cref="FalloutVersion"/> because the tool ships under its own
    /// package id, which was introduced later and so has a different set of published versions (#575).
    /// Set by <see cref="Fallout.Migrate.Steps.ResolveFalloutVersionStep"/>; read by
    /// <see cref="Fallout.Migrate.Steps.RewriteToolManifestStep"/>.
    /// </remarks>
    public string ToolVersion { get; internal set; }
}
