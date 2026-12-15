// Generated from https://github.com/Fallout-build/Fallout/blob/develop/src/Fallout.Common/Tools/WingetCreate/WingetCreate.json

using Fallout.Common;
using Fallout.Common.Tooling;
using Fallout.Common.Tools;
using Fallout.Common.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace Fallout.Common.Tools.WingetCreate;

/// <summary><p>The Windows Package Manager Manifest Creator (<c>wingetcreate</c>) generates and updates manifests for the <a href="https://github.com/microsoft/winget-pkgs">winget-pkgs</a> repository and submits them as pull requests. Windows only.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create">official website</a>.</p></summary>
[ExcludeFromCodeCoverage]
[PathTool(Executable = PathExecutable)]
public partial class WingetCreateTasks : ToolTasks, IRequirePathTool
{
    public static string WingetCreatePath { get => new WingetCreateTasks().GetToolPathInternal(); set => new WingetCreateTasks().SetToolPath(value); }
    public const string PathExecutable = "wingetcreate";
    /// <summary><p>The Windows Package Manager Manifest Creator (<c>wingetcreate</c>) generates and updates manifests for the <a href="https://github.com/microsoft/winget-pkgs">winget-pkgs</a> repository and submits them as pull requests. Windows only.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create">official website</a>.</p></summary>
    public static IReadOnlyCollection<Output> WingetCreate(ArgumentStringHandler arguments, string workingDirectory = null, IReadOnlyDictionary<string, string> environmentVariables = null, int? timeout = null, bool? logOutput = null, bool? logInvocation = null, Action<OutputType, string> logger = null, Func<IProcess, object> exitHandler = null) => new WingetCreateTasks().Run(arguments, workingDirectory, environmentVariables, timeout, logOutput, logInvocation, logger, exitHandler);
    /// <summary><p>Updates an existing manifest in the Windows Package Manager repo with new installer URLs and a new version, and optionally submits it as a pull request.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create/blob/main/doc/update.md">official website</a>.</p></summary>
    /// <remarks><p>This is a <a href="https://github.com/Fallout-build/Fallout">CLI wrapper with fluent API</a> that allows to modify the following arguments:</p><ul><li><c>&lt;packageIdentifier&gt;</c> via <see cref="WingetCreateUpdateSettings.PackageIdentifier"/></li><li><c>--allow-unsecure-downloads</c> via <see cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/></li><li><c>--display-version</c> via <see cref="WingetCreateUpdateSettings.DisplayVersion"/></li><li><c>--format</c> via <see cref="WingetCreateUpdateSettings.Format"/></li><li><c>--interactive</c> via <see cref="WingetCreateUpdateSettings.Interactive"/></li><li><c>--no-open</c> via <see cref="WingetCreateUpdateSettings.NoOpen"/></li><li><c>--out</c> via <see cref="WingetCreateUpdateSettings.Output"/></li><li><c>--prtitle</c> via <see cref="WingetCreateUpdateSettings.PullRequestTitle"/></li><li><c>--release-date</c> via <see cref="WingetCreateUpdateSettings.ReleaseDate"/></li><li><c>--release-notes-url</c> via <see cref="WingetCreateUpdateSettings.ReleaseNotesUrl"/></li><li><c>--replace</c> via <see cref="WingetCreateUpdateSettings.Replace"/></li><li><c>--submit</c> via <see cref="WingetCreateUpdateSettings.Submit"/></li><li><c>--token</c> via <see cref="WingetCreateUpdateSettings.Token"/></li><li><c>--urls</c> via <see cref="WingetCreateUpdateSettings.Urls"/></li><li><c>--version</c> via <see cref="WingetCreateUpdateSettings.Version"/></li></ul></remarks>
    public static IReadOnlyCollection<Output> WingetCreateUpdate(WingetCreateUpdateSettings options = null) => new WingetCreateTasks().Run<WingetCreateUpdateSettings>(options);
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateUpdate(Fallout.Common.Tools.WingetCreate.WingetCreateUpdateSettings)"/>
    public static IReadOnlyCollection<Output> WingetCreateUpdate(Configure<WingetCreateUpdateSettings> configurator) => new WingetCreateTasks().Run<WingetCreateUpdateSettings>(configurator.Invoke(new WingetCreateUpdateSettings()));
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateUpdate(Fallout.Common.Tools.WingetCreate.WingetCreateUpdateSettings)"/>
    public static IEnumerable<(WingetCreateUpdateSettings Settings, IReadOnlyCollection<Output> Output)> WingetCreateUpdate(CombinatorialConfigure<WingetCreateUpdateSettings> configurator, int degreeOfParallelism = 1, bool completeOnFailure = false) => configurator.Invoke(WingetCreateUpdate, degreeOfParallelism, completeOnFailure);
    /// <summary><p>Creates a new manifest from installer URLs.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create/blob/main/doc/new.md">official website</a>.</p></summary>
    /// <remarks><p>This is a <a href="https://github.com/Fallout-build/Fallout">CLI wrapper with fluent API</a> that allows to modify the following arguments:</p><ul><li><c>&lt;urls&gt;</c> via <see cref="WingetCreateNewSettings.Urls"/></li><li><c>--allow-unsecure-downloads</c> via <see cref="WingetCreateNewSettings.AllowUnsecureDownloads"/></li><li><c>--format</c> via <see cref="WingetCreateNewSettings.Format"/></li><li><c>--no-open</c> via <see cref="WingetCreateNewSettings.NoOpen"/></li><li><c>--out</c> via <see cref="WingetCreateNewSettings.Output"/></li><li><c>--token</c> via <see cref="WingetCreateNewSettings.Token"/></li></ul></remarks>
    public static IReadOnlyCollection<Output> WingetCreateNew(WingetCreateNewSettings options = null) => new WingetCreateTasks().Run<WingetCreateNewSettings>(options);
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateNew(Fallout.Common.Tools.WingetCreate.WingetCreateNewSettings)"/>
    public static IReadOnlyCollection<Output> WingetCreateNew(Configure<WingetCreateNewSettings> configurator) => new WingetCreateTasks().Run<WingetCreateNewSettings>(configurator.Invoke(new WingetCreateNewSettings()));
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateNew(Fallout.Common.Tools.WingetCreate.WingetCreateNewSettings)"/>
    public static IEnumerable<(WingetCreateNewSettings Settings, IReadOnlyCollection<Output> Output)> WingetCreateNew(CombinatorialConfigure<WingetCreateNewSettings> configurator, int degreeOfParallelism = 1, bool completeOnFailure = false) => configurator.Invoke(WingetCreateNew, degreeOfParallelism, completeOnFailure);
    /// <summary><p>Submits a local manifest to the Windows Package Manager repo.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create/blob/main/doc/submit.md">official website</a>.</p></summary>
    /// <remarks><p>This is a <a href="https://github.com/Fallout-build/Fallout">CLI wrapper with fluent API</a> that allows to modify the following arguments:</p><ul><li><c>&lt;path&gt;</c> via <see cref="WingetCreateSubmitSettings.Path"/></li><li><c>--no-open</c> via <see cref="WingetCreateSubmitSettings.NoOpen"/></li><li><c>--prtitle</c> via <see cref="WingetCreateSubmitSettings.PullRequestTitle"/></li><li><c>--replace</c> via <see cref="WingetCreateSubmitSettings.Replace"/></li><li><c>--token</c> via <see cref="WingetCreateSubmitSettings.Token"/></li></ul></remarks>
    public static IReadOnlyCollection<Output> WingetCreateSubmit(WingetCreateSubmitSettings options = null) => new WingetCreateTasks().Run<WingetCreateSubmitSettings>(options);
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateSubmit(Fallout.Common.Tools.WingetCreate.WingetCreateSubmitSettings)"/>
    public static IReadOnlyCollection<Output> WingetCreateSubmit(Configure<WingetCreateSubmitSettings> configurator) => new WingetCreateTasks().Run<WingetCreateSubmitSettings>(configurator.Invoke(new WingetCreateSubmitSettings()));
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateSubmit(Fallout.Common.Tools.WingetCreate.WingetCreateSubmitSettings)"/>
    public static IEnumerable<(WingetCreateSubmitSettings Settings, IReadOnlyCollection<Output> Output)> WingetCreateSubmit(CombinatorialConfigure<WingetCreateSubmitSettings> configurator, int degreeOfParallelism = 1, bool completeOnFailure = false) => configurator.Invoke(WingetCreateSubmit, degreeOfParallelism, completeOnFailure);
    /// <summary><p>Shows the manifests of an existing package in the Windows Package Manager repo.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create/blob/main/doc/show.md">official website</a>.</p></summary>
    /// <remarks><p>This is a <a href="https://github.com/Fallout-build/Fallout">CLI wrapper with fluent API</a> that allows to modify the following arguments:</p><ul><li><c>&lt;packageIdentifier&gt;</c> via <see cref="WingetCreateShowSettings.PackageIdentifier"/></li><li><c>--defaultlocale-manifest</c> via <see cref="WingetCreateShowSettings.DefaultLocaleManifest"/></li><li><c>--format</c> via <see cref="WingetCreateShowSettings.Format"/></li><li><c>--installer-manifest</c> via <see cref="WingetCreateShowSettings.InstallerManifest"/></li><li><c>--locale-manifests</c> via <see cref="WingetCreateShowSettings.LocaleManifests"/></li><li><c>--token</c> via <see cref="WingetCreateShowSettings.Token"/></li><li><c>--version</c> via <see cref="WingetCreateShowSettings.Version"/></li><li><c>--version-manifest</c> via <see cref="WingetCreateShowSettings.VersionManifest"/></li></ul></remarks>
    public static IReadOnlyCollection<Output> WingetCreateShow(WingetCreateShowSettings options = null) => new WingetCreateTasks().Run<WingetCreateShowSettings>(options);
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateShow(Fallout.Common.Tools.WingetCreate.WingetCreateShowSettings)"/>
    public static IReadOnlyCollection<Output> WingetCreateShow(Configure<WingetCreateShowSettings> configurator) => new WingetCreateTasks().Run<WingetCreateShowSettings>(configurator.Invoke(new WingetCreateShowSettings()));
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateShow(Fallout.Common.Tools.WingetCreate.WingetCreateShowSettings)"/>
    public static IEnumerable<(WingetCreateShowSettings Settings, IReadOnlyCollection<Output> Output)> WingetCreateShow(CombinatorialConfigure<WingetCreateShowSettings> configurator, int degreeOfParallelism = 1, bool completeOnFailure = false) => configurator.Invoke(WingetCreateShow, degreeOfParallelism, completeOnFailure);
    /// <summary><p>Stores or clears the GitHub token cached for submissions.</p><p>For more details, visit the <a href="https://github.com/microsoft/winget-create/blob/main/doc/token.md">official website</a>.</p></summary>
    /// <remarks><p>This is a <a href="https://github.com/Fallout-build/Fallout">CLI wrapper with fluent API</a> that allows to modify the following arguments:</p><ul><li><c>--clear</c> via <see cref="WingetCreateTokenSettings.Clear"/></li><li><c>--store</c> via <see cref="WingetCreateTokenSettings.Store"/></li><li><c>--token</c> via <see cref="WingetCreateTokenSettings.Token"/></li></ul></remarks>
    public static IReadOnlyCollection<Output> WingetCreateToken(WingetCreateTokenSettings options = null) => new WingetCreateTasks().Run<WingetCreateTokenSettings>(options);
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateToken(Fallout.Common.Tools.WingetCreate.WingetCreateTokenSettings)"/>
    public static IReadOnlyCollection<Output> WingetCreateToken(Configure<WingetCreateTokenSettings> configurator) => new WingetCreateTasks().Run<WingetCreateTokenSettings>(configurator.Invoke(new WingetCreateTokenSettings()));
    /// <inheritdoc cref="WingetCreateTasks.WingetCreateToken(Fallout.Common.Tools.WingetCreate.WingetCreateTokenSettings)"/>
    public static IEnumerable<(WingetCreateTokenSettings Settings, IReadOnlyCollection<Output> Output)> WingetCreateToken(CombinatorialConfigure<WingetCreateTokenSettings> configurator, int degreeOfParallelism = 1, bool completeOnFailure = false) => configurator.Invoke(WingetCreateToken, degreeOfParallelism, completeOnFailure);
}
#region WingetCreateUpdateSettings
/// <inheritdoc cref="WingetCreateTasks.WingetCreateUpdate(Fallout.Common.Tools.WingetCreate.WingetCreateUpdateSettings)"/>
[ExcludeFromCodeCoverage]
[Command(Type = typeof(WingetCreateTasks), Command = nameof(WingetCreateTasks.WingetCreateUpdate), Arguments = "update")]
public partial class WingetCreateUpdateSettings : ToolOptions
{
    /// <summary>Package identifier used to look up the existing manifest. The id is case-sensitive.</summary>
    [Argument(Format = "{value}", Position = 1)] public string PackageIdentifier => Get<string>(() => PackageIdentifier);
    /// <summary>Version to be used when updating the package version field.</summary>
    [Argument(Format = "--version {value}")] public string Version => Get<string>(() => Version);
    /// <summary>Version to be used when updating the display version field.</summary>
    [Argument(Format = "--display-version {value}")] public string DisplayVersion => Get<string>(() => DisplayVersion);
    /// <summary>Installer URLs used to extract metadata. Append <c>|x64</c> or <c>|arm64</c> to override the detected architecture.</summary>
    [Argument(Format = "--urls {value}", Separator = " ")] public IReadOnlyList<string> Urls => Get<List<string>>(() => Urls);
    /// <summary>URL to be used when updating the release notes url field.</summary>
    [Argument(Format = "--release-notes-url {value}")] public string ReleaseNotesUrl => Get<string>(() => ReleaseNotesUrl);
    /// <summary>Date to be used when updating the release date field. Format <c>YYYY-MM-DD</c>.</summary>
    [Argument(Format = "--release-date {value}")] public string ReleaseDate => Get<string>(() => ReleaseDate);
    /// <summary>The output directory to store the generated manifests locally.</summary>
    [Argument(Format = "--out {value}")] public string Output => Get<string>(() => Output);
    /// <summary>The title of the pull request submitted to GitHub.</summary>
    [Argument(Format = "--prtitle {value}")] public string PullRequestTitle => Get<string>(() => PullRequestTitle);
    /// <summary>Submit the updated manifest as a pull request, using the provided token.</summary>
    [Argument(Format = "--submit")] public bool? Submit => Get<bool?>(() => Submit);
    /// <summary>Replace an existing manifest from the Windows Package Manager repo.</summary>
    [Argument(Format = "--replace")] public bool? Replace => Get<bool?>(() => Replace);
    /// <summary>Prompt for input.</summary>
    [Argument(Format = "--interactive")] public bool? Interactive => Get<bool?>(() => Interactive);
    /// <summary>Output format of the manifest. Default is <c>yaml</c>.</summary>
    [Argument(Format = "--format {value}")] public string Format => Get<string>(() => Format);
    /// <summary>Allow unsecure downloads (HTTP) for this operation.</summary>
    [Argument(Format = "--allow-unsecure-downloads")] public bool? AllowUnsecureDownloads => Get<bool?>(() => AllowUnsecureDownloads);
    /// <summary>GitHub personal access token used to submit to the Windows Package Manager repo. Prefer the <c>WINGET_CREATE_GITHUB_TOKEN</c> environment variable: this argument can end up in logs.</summary>
    [Argument(Format = "--token {value}", Secret = true)] public string Token => Get<string>(() => Token);
    /// <summary>Do not open the pull request in the browser after submitting.</summary>
    [Argument(Format = "--no-open")] public bool? NoOpen => Get<bool?>(() => NoOpen);
}
#endregion
#region WingetCreateNewSettings
/// <inheritdoc cref="WingetCreateTasks.WingetCreateNew(Fallout.Common.Tools.WingetCreate.WingetCreateNewSettings)"/>
[ExcludeFromCodeCoverage]
[Command(Type = typeof(WingetCreateTasks), Command = nameof(WingetCreateTasks.WingetCreateNew), Arguments = "new")]
public partial class WingetCreateNewSettings : ToolOptions
{
    /// <summary>Installer URLs used to extract metadata.</summary>
    [Argument(Format = "{value}", Position = 1, Separator = ",")] public IReadOnlyList<string> Urls => Get<List<string>>(() => Urls);
    /// <summary>The output directory to store the generated manifests locally.</summary>
    [Argument(Format = "--out {value}")] public string Output => Get<string>(() => Output);
    /// <summary>Output format of the manifest. Default is <c>yaml</c>.</summary>
    [Argument(Format = "--format {value}")] public string Format => Get<string>(() => Format);
    /// <summary>Allow unsecure downloads (HTTP) for this operation.</summary>
    [Argument(Format = "--allow-unsecure-downloads")] public bool? AllowUnsecureDownloads => Get<bool?>(() => AllowUnsecureDownloads);
    /// <summary>GitHub personal access token used to submit to the Windows Package Manager repo. Prefer the <c>WINGET_CREATE_GITHUB_TOKEN</c> environment variable: this argument can end up in logs.</summary>
    [Argument(Format = "--token {value}", Secret = true)] public string Token => Get<string>(() => Token);
    /// <summary>Do not open the pull request in the browser after submitting.</summary>
    [Argument(Format = "--no-open")] public bool? NoOpen => Get<bool?>(() => NoOpen);
}
#endregion
#region WingetCreateSubmitSettings
/// <inheritdoc cref="WingetCreateTasks.WingetCreateSubmit(Fallout.Common.Tools.WingetCreate.WingetCreateSubmitSettings)"/>
[ExcludeFromCodeCoverage]
[Command(Type = typeof(WingetCreateTasks), Command = nameof(WingetCreateTasks.WingetCreateSubmit), Arguments = "submit")]
public partial class WingetCreateSubmitSettings : ToolOptions
{
    /// <summary>Path to a manifest file or a directory containing the manifests.</summary>
    [Argument(Format = "{value}", Position = 1)] public string Path => Get<string>(() => Path);
    /// <summary>The title of the pull request submitted to GitHub.</summary>
    [Argument(Format = "--prtitle {value}")] public string PullRequestTitle => Get<string>(() => PullRequestTitle);
    /// <summary>Replace an existing manifest from the Windows Package Manager repo.</summary>
    [Argument(Format = "--replace")] public bool? Replace => Get<bool?>(() => Replace);
    /// <summary>GitHub personal access token used to submit to the Windows Package Manager repo. Prefer the <c>WINGET_CREATE_GITHUB_TOKEN</c> environment variable: this argument can end up in logs.</summary>
    [Argument(Format = "--token {value}", Secret = true)] public string Token => Get<string>(() => Token);
    /// <summary>Do not open the pull request in the browser after submitting.</summary>
    [Argument(Format = "--no-open")] public bool? NoOpen => Get<bool?>(() => NoOpen);
}
#endregion
#region WingetCreateShowSettings
/// <inheritdoc cref="WingetCreateTasks.WingetCreateShow(Fallout.Common.Tools.WingetCreate.WingetCreateShowSettings)"/>
[ExcludeFromCodeCoverage]
[Command(Type = typeof(WingetCreateTasks), Command = nameof(WingetCreateTasks.WingetCreateShow), Arguments = "show")]
public partial class WingetCreateShowSettings : ToolOptions
{
    /// <summary>Package identifier used to look up the existing manifest. The id is case-sensitive.</summary>
    [Argument(Format = "{value}", Position = 1)] public string PackageIdentifier => Get<string>(() => PackageIdentifier);
    /// <summary>The version of the package to show the manifest for.</summary>
    [Argument(Format = "--version {value}")] public string Version => Get<string>(() => Version);
    /// <summary>Display the installer manifest.</summary>
    [Argument(Format = "--installer-manifest")] public bool? InstallerManifest => Get<bool?>(() => InstallerManifest);
    /// <summary>Display the default locale manifest.</summary>
    [Argument(Format = "--defaultlocale-manifest")] public bool? DefaultLocaleManifest => Get<bool?>(() => DefaultLocaleManifest);
    /// <summary>Display all locale manifests.</summary>
    [Argument(Format = "--locale-manifests")] public bool? LocaleManifests => Get<bool?>(() => LocaleManifests);
    /// <summary>Display the version manifest.</summary>
    [Argument(Format = "--version-manifest")] public bool? VersionManifest => Get<bool?>(() => VersionManifest);
    /// <summary>Output format of the manifest. Default is <c>yaml</c>.</summary>
    [Argument(Format = "--format {value}")] public string Format => Get<string>(() => Format);
    /// <summary>GitHub personal access token used to submit to the Windows Package Manager repo. Prefer the <c>WINGET_CREATE_GITHUB_TOKEN</c> environment variable: this argument can end up in logs.</summary>
    [Argument(Format = "--token {value}", Secret = true)] public string Token => Get<string>(() => Token);
}
#endregion
#region WingetCreateTokenSettings
/// <inheritdoc cref="WingetCreateTasks.WingetCreateToken(Fallout.Common.Tools.WingetCreate.WingetCreateTokenSettings)"/>
[ExcludeFromCodeCoverage]
[Command(Type = typeof(WingetCreateTasks), Command = nameof(WingetCreateTasks.WingetCreateToken), Arguments = "token")]
public partial class WingetCreateTokenSettings : ToolOptions
{
    /// <summary>Set the cached GitHub token. Uses <c>--token</c> if given, otherwise starts an OAuth flow.</summary>
    [Argument(Format = "--store")] public bool? Store => Get<bool?>(() => Store);
    /// <summary>Clear the cached GitHub token.</summary>
    [Argument(Format = "--clear")] public bool? Clear => Get<bool?>(() => Clear);
    /// <summary>GitHub personal access token used to submit to the Windows Package Manager repo. Prefer the <c>WINGET_CREATE_GITHUB_TOKEN</c> environment variable: this argument can end up in logs.</summary>
    [Argument(Format = "--token {value}", Secret = true)] public string Token => Get<string>(() => Token);
}
#endregion
#region WingetCreateUpdateSettingsExtensions
/// <inheritdoc cref="WingetCreateTasks.WingetCreateUpdate(Fallout.Common.Tools.WingetCreate.WingetCreateUpdateSettings)"/>
[ExcludeFromCodeCoverage]
public static partial class WingetCreateUpdateSettingsExtensions
{
    #region PackageIdentifier
    /// <inheritdoc cref="WingetCreateUpdateSettings.PackageIdentifier"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.PackageIdentifier))]
    public static T SetPackageIdentifier<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.PackageIdentifier, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.PackageIdentifier"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.PackageIdentifier))]
    public static T ResetPackageIdentifier<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.PackageIdentifier));
    #endregion
    #region Version
    /// <inheritdoc cref="WingetCreateUpdateSettings.Version"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Version))]
    public static T SetVersion<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Version, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Version"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Version))]
    public static T ResetVersion<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Version));
    #endregion
    #region DisplayVersion
    /// <inheritdoc cref="WingetCreateUpdateSettings.DisplayVersion"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.DisplayVersion))]
    public static T SetDisplayVersion<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.DisplayVersion, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.DisplayVersion"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.DisplayVersion))]
    public static T ResetDisplayVersion<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.DisplayVersion));
    #endregion
    #region Urls
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T SetUrls<T>(this T o, params string[] v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T SetUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T AddUrls<T>(this T o, params string[] v) where T : WingetCreateUpdateSettings => o.Modify(b => b.AddCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T AddUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateUpdateSettings => o.Modify(b => b.AddCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T RemoveUrls<T>(this T o, params string[] v) where T : WingetCreateUpdateSettings => o.Modify(b => b.RemoveCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T RemoveUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateUpdateSettings => o.Modify(b => b.RemoveCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Urls))]
    public static T ClearUrls<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.ClearCollection(() => o.Urls));
    #endregion
    #region ReleaseNotesUrl
    /// <inheritdoc cref="WingetCreateUpdateSettings.ReleaseNotesUrl"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.ReleaseNotesUrl))]
    public static T SetReleaseNotesUrl<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.ReleaseNotesUrl, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.ReleaseNotesUrl"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.ReleaseNotesUrl))]
    public static T ResetReleaseNotesUrl<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.ReleaseNotesUrl));
    #endregion
    #region ReleaseDate
    /// <inheritdoc cref="WingetCreateUpdateSettings.ReleaseDate"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.ReleaseDate))]
    public static T SetReleaseDate<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.ReleaseDate, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.ReleaseDate"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.ReleaseDate))]
    public static T ResetReleaseDate<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.ReleaseDate));
    #endregion
    #region Output
    /// <inheritdoc cref="WingetCreateUpdateSettings.Output"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Output))]
    public static T SetOutput<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Output, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Output"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Output))]
    public static T ResetOutput<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Output));
    #endregion
    #region PullRequestTitle
    /// <inheritdoc cref="WingetCreateUpdateSettings.PullRequestTitle"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.PullRequestTitle))]
    public static T SetPullRequestTitle<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.PullRequestTitle, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.PullRequestTitle"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.PullRequestTitle))]
    public static T ResetPullRequestTitle<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.PullRequestTitle));
    #endregion
    #region Submit
    /// <inheritdoc cref="WingetCreateUpdateSettings.Submit"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Submit))]
    public static T SetSubmit<T>(this T o, bool? v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Submit, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Submit"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Submit))]
    public static T ResetSubmit<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Submit));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Submit"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Submit))]
    public static T EnableSubmit<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Submit, true));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Submit"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Submit))]
    public static T DisableSubmit<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Submit, false));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Submit"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Submit))]
    public static T ToggleSubmit<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Submit, !o.Submit));
    #endregion
    #region Replace
    /// <inheritdoc cref="WingetCreateUpdateSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Replace))]
    public static T SetReplace<T>(this T o, bool? v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Replace, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Replace))]
    public static T ResetReplace<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Replace));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Replace))]
    public static T EnableReplace<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Replace, true));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Replace))]
    public static T DisableReplace<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Replace, false));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Replace))]
    public static T ToggleReplace<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Replace, !o.Replace));
    #endregion
    #region Interactive
    /// <inheritdoc cref="WingetCreateUpdateSettings.Interactive"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Interactive))]
    public static T SetInteractive<T>(this T o, bool? v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Interactive, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Interactive"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Interactive))]
    public static T ResetInteractive<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Interactive));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Interactive"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Interactive))]
    public static T EnableInteractive<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Interactive, true));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Interactive"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Interactive))]
    public static T DisableInteractive<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Interactive, false));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Interactive"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Interactive))]
    public static T ToggleInteractive<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Interactive, !o.Interactive));
    #endregion
    #region Format
    /// <inheritdoc cref="WingetCreateUpdateSettings.Format"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Format))]
    public static T SetFormat<T>(this T o, string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Format, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Format"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Format))]
    public static T ResetFormat<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Format));
    #endregion
    #region AllowUnsecureDownloads
    /// <inheritdoc cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.AllowUnsecureDownloads))]
    public static T SetAllowUnsecureDownloads<T>(this T o, bool? v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.AllowUnsecureDownloads))]
    public static T ResetAllowUnsecureDownloads<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.AllowUnsecureDownloads));
    /// <inheritdoc cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.AllowUnsecureDownloads))]
    public static T EnableAllowUnsecureDownloads<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, true));
    /// <inheritdoc cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.AllowUnsecureDownloads))]
    public static T DisableAllowUnsecureDownloads<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, false));
    /// <inheritdoc cref="WingetCreateUpdateSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.AllowUnsecureDownloads))]
    public static T ToggleAllowUnsecureDownloads<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, !o.AllowUnsecureDownloads));
    #endregion
    #region Token
    /// <inheritdoc cref="WingetCreateUpdateSettings.Token"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Token))]
    public static T SetToken<T>(this T o, [Secret] string v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.Token, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.Token"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.Token))]
    public static T ResetToken<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.Token));
    #endregion
    #region NoOpen
    /// <inheritdoc cref="WingetCreateUpdateSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.NoOpen))]
    public static T SetNoOpen<T>(this T o, bool? v) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.NoOpen, v));
    /// <inheritdoc cref="WingetCreateUpdateSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.NoOpen))]
    public static T ResetNoOpen<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Remove(() => o.NoOpen));
    /// <inheritdoc cref="WingetCreateUpdateSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.NoOpen))]
    public static T EnableNoOpen<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.NoOpen, true));
    /// <inheritdoc cref="WingetCreateUpdateSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.NoOpen))]
    public static T DisableNoOpen<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.NoOpen, false));
    /// <inheritdoc cref="WingetCreateUpdateSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateUpdateSettings), Property = nameof(WingetCreateUpdateSettings.NoOpen))]
    public static T ToggleNoOpen<T>(this T o) where T : WingetCreateUpdateSettings => o.Modify(b => b.Set(() => o.NoOpen, !o.NoOpen));
    #endregion
}
#endregion
#region WingetCreateNewSettingsExtensions
/// <inheritdoc cref="WingetCreateTasks.WingetCreateNew(Fallout.Common.Tools.WingetCreate.WingetCreateNewSettings)"/>
[ExcludeFromCodeCoverage]
public static partial class WingetCreateNewSettingsExtensions
{
    #region Urls
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T SetUrls<T>(this T o, params string[] v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T SetUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T AddUrls<T>(this T o, params string[] v) where T : WingetCreateNewSettings => o.Modify(b => b.AddCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T AddUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateNewSettings => o.Modify(b => b.AddCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T RemoveUrls<T>(this T o, params string[] v) where T : WingetCreateNewSettings => o.Modify(b => b.RemoveCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T RemoveUrls<T>(this T o, IEnumerable<string> v) where T : WingetCreateNewSettings => o.Modify(b => b.RemoveCollection(() => o.Urls, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Urls"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Urls))]
    public static T ClearUrls<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.ClearCollection(() => o.Urls));
    #endregion
    #region Output
    /// <inheritdoc cref="WingetCreateNewSettings.Output"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Output))]
    public static T SetOutput<T>(this T o, string v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.Output, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Output"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Output))]
    public static T ResetOutput<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Remove(() => o.Output));
    #endregion
    #region Format
    /// <inheritdoc cref="WingetCreateNewSettings.Format"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Format))]
    public static T SetFormat<T>(this T o, string v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.Format, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Format"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Format))]
    public static T ResetFormat<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Remove(() => o.Format));
    #endregion
    #region AllowUnsecureDownloads
    /// <inheritdoc cref="WingetCreateNewSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.AllowUnsecureDownloads))]
    public static T SetAllowUnsecureDownloads<T>(this T o, bool? v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, v));
    /// <inheritdoc cref="WingetCreateNewSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.AllowUnsecureDownloads))]
    public static T ResetAllowUnsecureDownloads<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Remove(() => o.AllowUnsecureDownloads));
    /// <inheritdoc cref="WingetCreateNewSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.AllowUnsecureDownloads))]
    public static T EnableAllowUnsecureDownloads<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, true));
    /// <inheritdoc cref="WingetCreateNewSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.AllowUnsecureDownloads))]
    public static T DisableAllowUnsecureDownloads<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, false));
    /// <inheritdoc cref="WingetCreateNewSettings.AllowUnsecureDownloads"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.AllowUnsecureDownloads))]
    public static T ToggleAllowUnsecureDownloads<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.AllowUnsecureDownloads, !o.AllowUnsecureDownloads));
    #endregion
    #region Token
    /// <inheritdoc cref="WingetCreateNewSettings.Token"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Token))]
    public static T SetToken<T>(this T o, [Secret] string v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.Token, v));
    /// <inheritdoc cref="WingetCreateNewSettings.Token"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.Token))]
    public static T ResetToken<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Remove(() => o.Token));
    #endregion
    #region NoOpen
    /// <inheritdoc cref="WingetCreateNewSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.NoOpen))]
    public static T SetNoOpen<T>(this T o, bool? v) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.NoOpen, v));
    /// <inheritdoc cref="WingetCreateNewSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.NoOpen))]
    public static T ResetNoOpen<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Remove(() => o.NoOpen));
    /// <inheritdoc cref="WingetCreateNewSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.NoOpen))]
    public static T EnableNoOpen<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.NoOpen, true));
    /// <inheritdoc cref="WingetCreateNewSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.NoOpen))]
    public static T DisableNoOpen<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.NoOpen, false));
    /// <inheritdoc cref="WingetCreateNewSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateNewSettings), Property = nameof(WingetCreateNewSettings.NoOpen))]
    public static T ToggleNoOpen<T>(this T o) where T : WingetCreateNewSettings => o.Modify(b => b.Set(() => o.NoOpen, !o.NoOpen));
    #endregion
}
#endregion
#region WingetCreateSubmitSettingsExtensions
/// <inheritdoc cref="WingetCreateTasks.WingetCreateSubmit(Fallout.Common.Tools.WingetCreate.WingetCreateSubmitSettings)"/>
[ExcludeFromCodeCoverage]
public static partial class WingetCreateSubmitSettingsExtensions
{
    #region Path
    /// <inheritdoc cref="WingetCreateSubmitSettings.Path"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Path))]
    public static T SetPath<T>(this T o, string v) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Path, v));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Path"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Path))]
    public static T ResetPath<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Remove(() => o.Path));
    #endregion
    #region PullRequestTitle
    /// <inheritdoc cref="WingetCreateSubmitSettings.PullRequestTitle"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.PullRequestTitle))]
    public static T SetPullRequestTitle<T>(this T o, string v) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.PullRequestTitle, v));
    /// <inheritdoc cref="WingetCreateSubmitSettings.PullRequestTitle"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.PullRequestTitle))]
    public static T ResetPullRequestTitle<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Remove(() => o.PullRequestTitle));
    #endregion
    #region Replace
    /// <inheritdoc cref="WingetCreateSubmitSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Replace))]
    public static T SetReplace<T>(this T o, bool? v) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Replace, v));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Replace))]
    public static T ResetReplace<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Remove(() => o.Replace));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Replace))]
    public static T EnableReplace<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Replace, true));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Replace))]
    public static T DisableReplace<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Replace, false));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Replace"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Replace))]
    public static T ToggleReplace<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Replace, !o.Replace));
    #endregion
    #region Token
    /// <inheritdoc cref="WingetCreateSubmitSettings.Token"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Token))]
    public static T SetToken<T>(this T o, [Secret] string v) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.Token, v));
    /// <inheritdoc cref="WingetCreateSubmitSettings.Token"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.Token))]
    public static T ResetToken<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Remove(() => o.Token));
    #endregion
    #region NoOpen
    /// <inheritdoc cref="WingetCreateSubmitSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.NoOpen))]
    public static T SetNoOpen<T>(this T o, bool? v) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.NoOpen, v));
    /// <inheritdoc cref="WingetCreateSubmitSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.NoOpen))]
    public static T ResetNoOpen<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Remove(() => o.NoOpen));
    /// <inheritdoc cref="WingetCreateSubmitSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.NoOpen))]
    public static T EnableNoOpen<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.NoOpen, true));
    /// <inheritdoc cref="WingetCreateSubmitSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.NoOpen))]
    public static T DisableNoOpen<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.NoOpen, false));
    /// <inheritdoc cref="WingetCreateSubmitSettings.NoOpen"/>
    [Builder(Type = typeof(WingetCreateSubmitSettings), Property = nameof(WingetCreateSubmitSettings.NoOpen))]
    public static T ToggleNoOpen<T>(this T o) where T : WingetCreateSubmitSettings => o.Modify(b => b.Set(() => o.NoOpen, !o.NoOpen));
    #endregion
}
#endregion
#region WingetCreateShowSettingsExtensions
/// <inheritdoc cref="WingetCreateTasks.WingetCreateShow(Fallout.Common.Tools.WingetCreate.WingetCreateShowSettings)"/>
[ExcludeFromCodeCoverage]
public static partial class WingetCreateShowSettingsExtensions
{
    #region PackageIdentifier
    /// <inheritdoc cref="WingetCreateShowSettings.PackageIdentifier"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.PackageIdentifier))]
    public static T SetPackageIdentifier<T>(this T o, string v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.PackageIdentifier, v));
    /// <inheritdoc cref="WingetCreateShowSettings.PackageIdentifier"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.PackageIdentifier))]
    public static T ResetPackageIdentifier<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.PackageIdentifier));
    #endregion
    #region Version
    /// <inheritdoc cref="WingetCreateShowSettings.Version"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Version))]
    public static T SetVersion<T>(this T o, string v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.Version, v));
    /// <inheritdoc cref="WingetCreateShowSettings.Version"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Version))]
    public static T ResetVersion<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.Version));
    #endregion
    #region InstallerManifest
    /// <inheritdoc cref="WingetCreateShowSettings.InstallerManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.InstallerManifest))]
    public static T SetInstallerManifest<T>(this T o, bool? v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.InstallerManifest, v));
    /// <inheritdoc cref="WingetCreateShowSettings.InstallerManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.InstallerManifest))]
    public static T ResetInstallerManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.InstallerManifest));
    /// <inheritdoc cref="WingetCreateShowSettings.InstallerManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.InstallerManifest))]
    public static T EnableInstallerManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.InstallerManifest, true));
    /// <inheritdoc cref="WingetCreateShowSettings.InstallerManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.InstallerManifest))]
    public static T DisableInstallerManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.InstallerManifest, false));
    /// <inheritdoc cref="WingetCreateShowSettings.InstallerManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.InstallerManifest))]
    public static T ToggleInstallerManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.InstallerManifest, !o.InstallerManifest));
    #endregion
    #region DefaultLocaleManifest
    /// <inheritdoc cref="WingetCreateShowSettings.DefaultLocaleManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.DefaultLocaleManifest))]
    public static T SetDefaultLocaleManifest<T>(this T o, bool? v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.DefaultLocaleManifest, v));
    /// <inheritdoc cref="WingetCreateShowSettings.DefaultLocaleManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.DefaultLocaleManifest))]
    public static T ResetDefaultLocaleManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.DefaultLocaleManifest));
    /// <inheritdoc cref="WingetCreateShowSettings.DefaultLocaleManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.DefaultLocaleManifest))]
    public static T EnableDefaultLocaleManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.DefaultLocaleManifest, true));
    /// <inheritdoc cref="WingetCreateShowSettings.DefaultLocaleManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.DefaultLocaleManifest))]
    public static T DisableDefaultLocaleManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.DefaultLocaleManifest, false));
    /// <inheritdoc cref="WingetCreateShowSettings.DefaultLocaleManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.DefaultLocaleManifest))]
    public static T ToggleDefaultLocaleManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.DefaultLocaleManifest, !o.DefaultLocaleManifest));
    #endregion
    #region LocaleManifests
    /// <inheritdoc cref="WingetCreateShowSettings.LocaleManifests"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.LocaleManifests))]
    public static T SetLocaleManifests<T>(this T o, bool? v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.LocaleManifests, v));
    /// <inheritdoc cref="WingetCreateShowSettings.LocaleManifests"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.LocaleManifests))]
    public static T ResetLocaleManifests<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.LocaleManifests));
    /// <inheritdoc cref="WingetCreateShowSettings.LocaleManifests"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.LocaleManifests))]
    public static T EnableLocaleManifests<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.LocaleManifests, true));
    /// <inheritdoc cref="WingetCreateShowSettings.LocaleManifests"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.LocaleManifests))]
    public static T DisableLocaleManifests<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.LocaleManifests, false));
    /// <inheritdoc cref="WingetCreateShowSettings.LocaleManifests"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.LocaleManifests))]
    public static T ToggleLocaleManifests<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.LocaleManifests, !o.LocaleManifests));
    #endregion
    #region VersionManifest
    /// <inheritdoc cref="WingetCreateShowSettings.VersionManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.VersionManifest))]
    public static T SetVersionManifest<T>(this T o, bool? v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.VersionManifest, v));
    /// <inheritdoc cref="WingetCreateShowSettings.VersionManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.VersionManifest))]
    public static T ResetVersionManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.VersionManifest));
    /// <inheritdoc cref="WingetCreateShowSettings.VersionManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.VersionManifest))]
    public static T EnableVersionManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.VersionManifest, true));
    /// <inheritdoc cref="WingetCreateShowSettings.VersionManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.VersionManifest))]
    public static T DisableVersionManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.VersionManifest, false));
    /// <inheritdoc cref="WingetCreateShowSettings.VersionManifest"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.VersionManifest))]
    public static T ToggleVersionManifest<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.VersionManifest, !o.VersionManifest));
    #endregion
    #region Format
    /// <inheritdoc cref="WingetCreateShowSettings.Format"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Format))]
    public static T SetFormat<T>(this T o, string v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.Format, v));
    /// <inheritdoc cref="WingetCreateShowSettings.Format"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Format))]
    public static T ResetFormat<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.Format));
    #endregion
    #region Token
    /// <inheritdoc cref="WingetCreateShowSettings.Token"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Token))]
    public static T SetToken<T>(this T o, [Secret] string v) where T : WingetCreateShowSettings => o.Modify(b => b.Set(() => o.Token, v));
    /// <inheritdoc cref="WingetCreateShowSettings.Token"/>
    [Builder(Type = typeof(WingetCreateShowSettings), Property = nameof(WingetCreateShowSettings.Token))]
    public static T ResetToken<T>(this T o) where T : WingetCreateShowSettings => o.Modify(b => b.Remove(() => o.Token));
    #endregion
}
#endregion
#region WingetCreateTokenSettingsExtensions
/// <inheritdoc cref="WingetCreateTasks.WingetCreateToken(Fallout.Common.Tools.WingetCreate.WingetCreateTokenSettings)"/>
[ExcludeFromCodeCoverage]
public static partial class WingetCreateTokenSettingsExtensions
{
    #region Store
    /// <inheritdoc cref="WingetCreateTokenSettings.Store"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Store))]
    public static T SetStore<T>(this T o, bool? v) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Store, v));
    /// <inheritdoc cref="WingetCreateTokenSettings.Store"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Store))]
    public static T ResetStore<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Remove(() => o.Store));
    /// <inheritdoc cref="WingetCreateTokenSettings.Store"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Store))]
    public static T EnableStore<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Store, true));
    /// <inheritdoc cref="WingetCreateTokenSettings.Store"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Store))]
    public static T DisableStore<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Store, false));
    /// <inheritdoc cref="WingetCreateTokenSettings.Store"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Store))]
    public static T ToggleStore<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Store, !o.Store));
    #endregion
    #region Clear
    /// <inheritdoc cref="WingetCreateTokenSettings.Clear"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Clear))]
    public static T SetClear<T>(this T o, bool? v) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Clear, v));
    /// <inheritdoc cref="WingetCreateTokenSettings.Clear"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Clear))]
    public static T ResetClear<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Remove(() => o.Clear));
    /// <inheritdoc cref="WingetCreateTokenSettings.Clear"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Clear))]
    public static T EnableClear<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Clear, true));
    /// <inheritdoc cref="WingetCreateTokenSettings.Clear"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Clear))]
    public static T DisableClear<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Clear, false));
    /// <inheritdoc cref="WingetCreateTokenSettings.Clear"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Clear))]
    public static T ToggleClear<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Clear, !o.Clear));
    #endregion
    #region Token
    /// <inheritdoc cref="WingetCreateTokenSettings.Token"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Token))]
    public static T SetToken<T>(this T o, [Secret] string v) where T : WingetCreateTokenSettings => o.Modify(b => b.Set(() => o.Token, v));
    /// <inheritdoc cref="WingetCreateTokenSettings.Token"/>
    [Builder(Type = typeof(WingetCreateTokenSettings), Property = nameof(WingetCreateTokenSettings.Token))]
    public static T ResetToken<T>(this T o) where T : WingetCreateTokenSettings => o.Modify(b => b.Remove(() => o.Token));
    #endregion
}
#endregion
