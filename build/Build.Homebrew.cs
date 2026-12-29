using System;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Fallout.Common;
using Fallout.Common.Utilities;
using Octokit;
using Serilog;
using static Fallout.Common.ControlFlow;

// Homebrew tap bump (#496). After a GA release is on nuget.org, point Formula/fallout.rb in the
// tap at the new nupkg and open a PR. Run by the homebrew job in publish-packages-release.yml:
//   dotnet fallout UpdateHomebrewTap --skip
// GA tags only: the formula follows stable releases, not -rc builds.
partial class Build
{
    const string HomebrewTapOwner = "Fallout-build";
    const string HomebrewTapRepository = "homebrew-fallout";
    const string HomebrewFormulaPath = "Formula/fallout.rb";

    // Fine-grained PAT on the tap repo: contents + pull requests (read and write).
    [Parameter]
    [Secret]
    readonly string HomebrewTapToken;

    Target UpdateHomebrewTap => _ => _
        .Description("Open a PR in the Homebrew tap that points the fallout formula at the GA nupkg on nuget.org")
        .Requires(() => HomebrewTapToken)
        .Requires(() => ReleaseTag)
        .Executes(async () =>
        {
            Assert.True(Regex.IsMatch(ReleaseTag, @"^\d+\.\d+\.\d+$"),
                $"Tag '{ReleaseTag}' is not a GA version (X.Y.Z). The Homebrew tap only follows GA releases.");

            var url = $"https://api.nuget.org/v3-flatcontainer/fallout.globaltool/{ReleaseTag}/fallout.globaltool.{ReleaseTag}.nupkg";
            var sha256 = await DownloadSha256(url);
            Log.Information("{Url} has sha256 {Sha256}", url, sha256);

            var github = new GitHubClient(new ProductHeaderValue("fallout-build"))
            {
                Credentials = new Credentials(HomebrewTapToken)
            };

            var repository = await github.Repository.Get(HomebrewTapOwner, HomebrewTapRepository);
            var baseBranch = repository.DefaultBranch;
            var file = (await github.Repository.Content.GetAllContentsByRef(
                HomebrewTapOwner, HomebrewTapRepository, HomebrewFormulaPath, baseBranch))[0];

            var updated = RewriteFormula(file.Content, url, sha256);
            if (updated == file.Content)
            {
                Log.Information("Formula already points at {Version}. Nothing to do.", ReleaseTag);
                return;
            }

            // Safe to re-run: reuse the branch and the open PR if an earlier run already made them.
            var branch = $"fallout-{ReleaseTag}";
            var message = $"Update fallout to {ReleaseTag}";
            var fileSha = file.Sha;
            try
            {
                await github.Git.Reference.Get(HomebrewTapOwner, HomebrewTapRepository, $"heads/{branch}");
                var branchFile = (await github.Repository.Content.GetAllContentsByRef(
                    HomebrewTapOwner, HomebrewTapRepository, HomebrewFormulaPath, branch))[0];
                fileSha = branchFile.Sha;
                Log.Information("Branch {Branch} already exists. Reusing it.", branch);
            }
            catch (NotFoundException)
            {
                var baseRef = await github.Git.Reference.Get(HomebrewTapOwner, HomebrewTapRepository, $"heads/{baseBranch}");
                await github.Git.Reference.Create(HomebrewTapOwner, HomebrewTapRepository,
                    new NewReference($"refs/heads/{branch}", baseRef.Object.Sha));
            }

            var branchContent = (await github.Repository.Content.GetAllContentsByRef(
                HomebrewTapOwner, HomebrewTapRepository, HomebrewFormulaPath, branch))[0].Content;
            if (branchContent != updated)
            {
                await github.Repository.Content.UpdateFile(HomebrewTapOwner, HomebrewTapRepository, HomebrewFormulaPath,
                    new UpdateFileRequest(message, updated, fileSha, branch));
            }

            var existing = await github.PullRequest.GetAllForRepository(HomebrewTapOwner, HomebrewTapRepository,
                new PullRequestRequest { State = ItemStateFilter.Open, Head = $"{HomebrewTapOwner}:{branch}" });
            if (existing.Count > 0)
            {
                Log.Information("PR already open: {Url}", existing[0].HtmlUrl);
                return;
            }

            var pullRequest = await github.PullRequest.Create(HomebrewTapOwner, HomebrewTapRepository,
                new NewPullRequest(message, branch, baseBranch)
                {
                    Body = $"Automated bump from the GA release {ReleaseTag}.\n\nsha256: `{sha256}`"
                });
            Log.Information("Opened {Url}", pullRequest.HtmlUrl);
        });

    // nuget.org can take a few minutes to serve a new version. The hash must come from the file
    // nuget.org serves: it re-signs packages, so our own build output has a different sha256.
    static async Task<string> DownloadSha256(string url)
    {
        using var http = new HttpClient();
        for (var attempt = 1; ; attempt++)
        {
            var response = await http.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            }

            Assert.True(attempt < 30, $"{url} is not available on nuget.org (last status: {(int) response.StatusCode})");
            Log.Information("Not on nuget.org yet (attempt {Attempt}). Waiting.", attempt);
            await Task.Delay(TimeSpan.FromSeconds(30));
        }
    }

    // Replaces the nupkg url and sha256. Also pins the package id: earlier placeholders used the
    // plural Fallout.GlobalTools, the real id is Fallout.GlobalTool.
    static string RewriteFormula(string formula, string url, string sha256)
    {
        var result = Regex.Replace(formula, @"(?m)^(\s*url\s+)""[^""]*""", $"$1\"{url}\"");
        result = Regex.Replace(result, @"(?m)^(\s*sha256\s+)""[^""]*""", $"$1\"{sha256}\"");
        return result.Replace("\"Fallout.GlobalTools\"", "\"Fallout.GlobalTool\"");
    }
}
