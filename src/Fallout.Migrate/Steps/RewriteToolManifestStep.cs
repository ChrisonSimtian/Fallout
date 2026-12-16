using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Fallout.Common.IO;
using Fallout.Migrate.Common;

namespace Fallout.Migrate.Steps;

/// <summary>
/// Rewrites every <c>dotnet-tools.json</c> manifest under the repository root: a tool entry naming a
/// retired Fallout or NUKE tool package is renamed to <c>fallout.globaltool</c> and re-pinned to a
/// version that exists under that id.
/// </summary>
/// <remarks>
/// The Fallout tool has shipped under three ids. <c>nuke.globaltool</c> is the NUKE-era id.
/// <c>fallout.cli</c> and <c>fallout.globaltools</c> were both short-lived and are retired. The
/// current id is <c>fallout.globaltool</c>, which #581 settled on because it carries the whole
/// existing install base. A manifest pinning a retired id cannot reach current releases, because
/// <c>rollForward</c> resolves inside a single package id and cannot cross to a different one.
/// See #575 and #582.
/// </remarks>
internal sealed class RewriteToolManifestStep : IMigrationStep
{
    /// <summary>
    /// The current published tool package id.
    /// </summary>
    internal const string CurrentToolId = "fallout.globaltool";

    /// <summary>
    /// Tool ids this step migrates away from.
    /// </summary>
    internal static readonly IReadOnlyList<string> RetiredToolIds =
    [
        "nuke.globaltool",
        "fallout.globaltools",
        "fallout.cli"
    ];

    /// <summary>
    /// One tool entry in a manifest's <c>"tools"</c> object whose key is a retired id, captured
    /// together with its body so the version inside it can be re-pinned without touching the pins of
    /// any other tool in the same manifest. <c>[^{}]*</c> is enough for a tool entry: its properties
    /// are a string, a string array, and a boolean, so the body contains no nested object.
    /// Case-insensitive, because a hand-written manifest may use the package's display casing rather
    /// than the lowercase form <c>dotnet tool install</c> writes.
    /// </summary>
    private static readonly Regex retiredToolEntry = new(
        $@"""(?:{string.Join("|", RetiredToolIds.Select(x => x.Replace(".", @"\.")))})""(?<between>\s*:\s*\{{)(?<body>[^{{}}]*)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>The <c>version</c> property inside a single tool entry body.</summary>
    private static readonly Regex versionProperty = new(
        @"(?<prefix>""version""\s*:\s*"")(?<version>[^""]*)(?="")",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <inheritdoc />
    public Task ExecuteAsync(MigrationContext context, Summary summary)
    {
        List<AbsolutePath> manifests = MigrationFileOperations
            .EnumerateFiles(context.RootDirectory, "dotnet-tools.json")
            .ToList();

        if (context.ToolVersion is null && manifests.Any(x => PinsARetiredTool(context, x, summary)))
        {
            // Stop before any file is written. Renaming the id and leaving the old version in place
            // would produce a manifest that no longer restores.
            summary.Failure =
                $"could not resolve a {CurrentToolId} version from NuGet, so dotnet-tools.json cannot be migrated. " +
                $"Check the network connection and run fallout-migrate again.";

            return Task.CompletedTask;
        }

        foreach (AbsolutePath path in manifests)
        {
            MigrationFileOperations.ApplyRewrite(
                context,
                path,
                content => Rewrite(content, context.ToolVersion),
                summary);
        }

        if (context.ToolVersion is not null && context.ToolVersion.Contains('-') && summary.FilesChanged > 0)
        {
            summary.Warnings.Add(
                $"{CurrentToolId} has no stable release yet; pinned the prerelease {context.ToolVersion} in dotnet-tools.json");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Whether the manifest at <paramref name="path"/> pins a tool this step would rewrite.
    /// </summary>
    private static bool PinsARetiredTool(MigrationContext context, AbsolutePath path, Summary summary)
    {
        return MigrationFileOperations.TryRead(context, path, summary, out string content) &&
               Rewrite(content, toolVersion: null).EditCount > 0;
    }

    /// <summary>
    /// Rewrites <paramref name="original"/> manifest content, renaming retired tool ids to
    /// <see cref="CurrentToolId"/> and re-pinning each renamed entry's version to
    /// <paramref name="toolVersion"/>.
    /// </summary>
    /// <param name="original">The original <c>dotnet-tools.json</c> content.</param>
    /// <param name="toolVersion">
    /// The version to pin under the new id. When <c>null</c> the version is left untouched, so an
    /// offline run renames the id rather than writing a version it could not verify.
    /// </param>
    /// <returns>The rewritten content and the number of edits made.</returns>
    public static RewriteResult Rewrite(string original, string toolVersion)
    {
        if (CountEntriesNamingTheCurrentTool(original) > 1)
        {
            return MergeEntries(original, toolVersion);
        }

        int edits = 0;

        string content = retiredToolEntry.Replace(original, match =>
        {
            edits++;

            string body = match.Groups["body"].Value;
            if (toolVersion is not null)
            {
                body = versionProperty.Replace(body, versionMatch =>
                {
                    if (versionMatch.Groups["version"].Value == toolVersion)
                    {
                        return versionMatch.Value;
                    }

                    edits++;
                    return versionMatch.Groups["prefix"].Value + toolVersion;
                });
            }

            return $"\"{CurrentToolId}\"" + match.Groups["between"].Value + body;
        });

        return new RewriteResult(content, edits);
    }
    /// <summary>
    /// Counts the tool entries that would end up under <see cref="CurrentToolId"/>: retired ids and
    /// the current id itself. More than one means a plain rename would write the same key twice.
    /// </summary>
    private static int CountEntriesNamingTheCurrentTool(string content)
    {
        int retired = retiredToolEntry.Matches(content).Count;
        int current = Regex.Matches(
            content,
            $@"""{Regex.Escape(CurrentToolId)}""\s*:\s*\{{",
            RegexOptions.IgnoreCase).Count;
        return retired + current;
    }

    /// <summary>
    /// Handles a manifest where several entries name the same tool under different ids. Keeps one
    /// <see cref="CurrentToolId"/> entry in the position of the first one, pinned to
    /// <paramref name="toolVersion"/>, or with its own pin when that is <c>null</c>. This
    /// path re-serializes the manifest, so its formatting is normalised. It only runs for manifests
    /// that would otherwise get a duplicate key.
    /// </summary>
    private static RewriteResult MergeEntries(string original, string toolVersion)
    {
        JsonNode root = ParseOrNull(original);
        if (root?["tools"] is not JsonObject tools)
        {
            return new RewriteResult(original, 0);
        }

        JsonObject merged = new();
        (JsonObject kept, int edits) = MoveEntries(tools, merged);

        if (kept is not null && toolVersion is not null && kept["version"]?.GetValue<string>() != toolVersion)
        {
            kept["version"] = toolVersion;
            edits++;
        }

        root["tools"] = merged;

        return new RewriteResult(
            root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine,
            edits);
    }

    /// <summary>
    /// Moves every entry of <paramref name="tools"/> into <paramref name="merged"/>, keeping one entry
    /// under <see cref="CurrentToolId"/> in the position of the first entry that named the tool.
    /// </summary>
    /// <returns>The kept entry, and the number of renames and removals.</returns>
    private static (JsonObject Kept, int Edits) MoveEntries(JsonObject tools, JsonObject merged)
    {
        JsonObject kept = null;
        int edits = 0;

        foreach ((string key, JsonNode value) in tools.ToArray())
        {
            tools.Remove(key);

            if (!NamesTheTool(key))
            {
                merged.Add(key, value);
            }
            else if (kept is null)
            {
                kept = value as JsonObject ?? new JsonObject();
                merged.Add(CurrentToolId, kept);
                edits += key == CurrentToolId ? 0 : 1;
            }
            else
            {
                edits++;
            }
        }

        return (kept, edits);
    }

    /// <summary>
    /// Whether <paramref name="key"/> is the current tool id or a retired one, ignoring case.
    /// </summary>
    private static bool NamesTheTool(string key)
    {
        return key.Equals(CurrentToolId, StringComparison.OrdinalIgnoreCase) ||
               RetiredToolIds.Contains(key, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Parses <paramref name="content"/> as JSON.
    /// </summary>
    /// <returns>The parsed node, or <c>null</c> when the content is not valid JSON.</returns>
    private static JsonNode ParseOrNull(string content)
    {
        try
        {
            return JsonNode.Parse(content);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
