using System.Collections.Generic;
using System.Threading;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using NuGet.Versioning;

namespace Fallout.Common.Tooling;

public static class NuGetVersionResolver
{
    private static readonly HttpClient client = new();

    public static async Task<string> GetLatestVersion(string packageId, bool includePrereleases, bool includeUnlisted = false)
    {
        try
        {
            var url = includeUnlisted
                ? $"https://api.nuget.org/v3/flatcontainer/{packageId.ToLowerInvariant()}/index.json"
                : $"https://api-v2v3search-0.nuget.org/query?q=packageid:{packageId}&prerelease={includePrereleases}";

            var jsonString = await client.GetStringAsync(url);
            var jsonObject = JsonNode.Parse(jsonString)?.AsObject().NotNull();

            if (includeUnlisted)
            {
                var versions = jsonObject!.First().Value.NotNull().AsArray()
                    .Select(x => x!.GetValue<string>());

                return versions.Last(x => includePrereleases || !x.Contains("-"));
            }

            return jsonObject!["data"].NotNull().AsArray().Single()!["version"].NotNull().ToString();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Finds the latest published version of <paramref name="packageId"/> within one major version.
    /// </summary>
    /// <param name="packageId">The package to look up.</param>
    /// <param name="major">Only versions with this major version are considered.</param>
    /// <param name="includePrereleases">
    /// When <c>false</c>, prerelease versions are skipped. When <c>true</c>, the newest version wins
    /// whether or not it is a prerelease.
    /// </param>
    /// <param name="cancellationToken">Cancels the lookup, for example to enforce a timeout.</param>
    /// <returns>The version, or <c>null</c> when NuGet cannot be reached or has no matching version.</returns>
    /// <remarks>
    /// Reads the package's full version list, so unlisted versions count too. The search endpoint used by
    /// the other overload returns only the single latest version, which cannot be filtered by major.
    /// </remarks>
    public static async Task<string> FindLatestVersion(
        string packageId,
        int major,
        bool includePrereleases,
        CancellationToken cancellationToken = default)
    {
        try
        {
            string url = $"https://api.nuget.org/v3-flatcontainer/{packageId.ToLowerInvariant()}/index.json";
            using HttpResponseMessage response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            string jsonString = await response.Content.ReadAsStringAsync();
            JsonNode versions = JsonNode.Parse(jsonString)?["versions"];

            return FindLatestMatchingVersion(
                versions?.AsArray().Select(x => x?.GetValue<string>()) ?? [],
                major,
                includePrereleases);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Picks the highest version within <paramref name="major"/> from <paramref name="versions"/>.
    /// </summary>
    /// <returns>The version as written, or <c>null</c> when none matches. Entries that are not versions are ignored.</returns>
    internal static string FindLatestMatchingVersion(IEnumerable<string> versions, int major, bool includePrereleases)
    {
        return versions
            .Select(x => NuGetVersion.TryParse(x, out NuGetVersion parsed) ? parsed : null)
            .Where(x => x is not null && x.Major == major && (includePrereleases || !x.IsPrerelease))
            .OrderByDescending(x => x)
            .FirstOrDefault()
            ?.OriginalVersion;
    }
}
