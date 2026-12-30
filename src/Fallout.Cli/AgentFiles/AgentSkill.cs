using System;
using System.Text.RegularExpressions;
using Fallout.Common.Utilities;

namespace Fallout.Cli.AgentFiles;

/// <summary>
/// The text of the skill file for AI agents. The file stores a hash of its own content, so a later
/// update can tell whether the user has edited it.
/// </summary>
internal static class AgentSkill
{
    private const string VersionPlaceholder = "_FALLOUT_VERSION_";
    private const string HashPlaceholder = "_CONTENT_HASH_";

    private static readonly Regex hashPattern = new("(?<=content-hash: \")[0-9a-fA-F]{64}(?=\")");

    /// <summary>
    /// Fills in the Fallout version and the content hash.
    /// </summary>
    public static string Create(string template, string version)
    {
        string content = template.Replace(VersionPlaceholder, version);
        return content.Replace(HashPlaceholder, ComputeHash(content));
    }

    /// <summary>
    /// Returns <c>true</c> when the text differs from what Fallout wrote, or when its hash is missing.
    /// A change of line endings, for example by Git, does not count as an edit.
    /// </summary>
    public static bool IsEdited(string content)
    {
        Match match = hashPattern.Match(content);
        if (!match.Success)
        {
            return true;
        }

        string unstamped = hashPattern.Replace(content, HashPlaceholder, count: 1);
        return !ComputeHash(unstamped).Equals(match.Value, StringComparison.OrdinalIgnoreCase);
    }

    private static string ComputeHash(string content)
        => content.ReplaceLineEndings("\n").TrimEnd('\n').GetSHA256Hash();
}
