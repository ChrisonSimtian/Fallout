using System.Linq;
using System.Text.RegularExpressions;
using Fallout.Common;
using Fallout.Common.Git;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.GitHub;
using Fallout.Common.Tools.WingetCreate;
using Fallout.Common.Utilities;
using Fallout.Components;
using Serilog;
using static Fallout.Common.Tools.WingetCreate.WingetCreateTasks;

// Opens a pull request against microsoft/winget-pkgs for each GA release (#775).
// The package must already exist there: the first version is submitted by hand, see docs/winget.md.
interface IPublishWinget : IPublishWindowsPortable, IHasGitRepository
{
    const string WingetPackageIdentifier = "Fallout.Fallout";

    // winget-pkgs accepts stable versions only, so -rc and other prerelease tags are skipped.
    static readonly Regex GeneralAvailabilityVersion = new(@"^\d+\.\d+\.\d+$");

    // Without a token the target does a dry run: it writes the manifests locally and submits nothing.
    [Parameter]
    [Secret]
    string WingetToken => TryGetValue(() => WingetToken);

    AbsolutePath WingetManifestDirectory => TemporaryDirectory / "winget";

    // The zips are attached to the GitHub Release for the tag, so the release must exist before this runs.
    string WingetInstallerUrl(string runtime) =>
        $"https://github.com/{GitRepository.GetGitHubOwner()}/{GitRepository.GetGitHubName()}" +
        $"/releases/download/{Versioning.NuGetVersionV2}/{WindowsPortableArchiveName(runtime)}";

    Target PublishWinget => _ => _
        .Description("Open a winget-pkgs pull request for the released Windows portable zips (GA tags only)")
        .OnlyWhenStatic(() => GeneralAvailabilityVersion.IsMatch(Versioning.NuGetVersionV2))
        .Executes(() =>
        {
            var submit = !WingetToken.IsNullOrWhiteSpace();
            if (!submit)
                Log.Warning("No WingetToken set. Dry run: writing manifests to {Directory} without submitting", WingetManifestDirectory);

            WingetManifestDirectory.CreateOrCleanDirectory();

            WingetCreateUpdate(_ => _
                .SetPackageIdentifier(WingetPackageIdentifier)
                .SetVersion(Versioning.NuGetVersionV2)
                .SetUrls(WindowsPortableRuntimes.Select(WingetInstallerUrl))
                .SetOutput(WingetManifestDirectory)
                .SetPullRequestTitle($"New version: {WingetPackageIdentifier} version {Versioning.NuGetVersionV2}")
                .SetSubmit(submit)
                .EnableNoOpen()
                // The token goes in the environment, not on the command line, so it stays out of logs.
                .When(submit, _ => _
                    .AddProcessEnvironmentVariable("WINGET_CREATE_GITHUB_TOKEN", WingetToken)));
        });
}
