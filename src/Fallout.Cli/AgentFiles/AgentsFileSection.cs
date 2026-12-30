using System;

namespace Fallout.Cli.AgentFiles;

/// <summary>
/// The part of <c>AGENTS.md</c> that Fallout owns. Two marker comments enclose it.
/// </summary>
internal static class AgentsFileSection
{
    private const string StartMarker = "<!-- fallout:start -->";
    private const string EndMarker = "<!-- fallout:end -->";

    /// <summary>
    /// Returns <c>true</c> when the text has at least one of the two markers, even if the other one is missing.
    /// </summary>
    public static bool HasMarker(string content)
        => content.Contains(StartMarker, StringComparison.Ordinal) || content.Contains(EndMarker, StringComparison.Ordinal);

    /// <summary>
    /// Replaces the existing section, or appends it when there is none. All other text stays as it is, and
    /// the section takes over the line endings of the existing text.
    /// </summary>
    /// <returns>
    /// <c>false</c> when the markers are incomplete, repeated or in the wrong order. It is then not clear
    /// which text belongs to Fallout.
    /// </returns>
    public static bool TryMerge(string existing, string section, out string merged)
    {
        string lineEnding = existing.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        string newSection = section.Trim().ReplaceLineEndings(lineEnding);

        if (!HasMarker(existing))
        {
            merged = Append(existing, newSection, lineEnding);
            return true;
        }

        int start = existing.IndexOf(StartMarker, StringComparison.Ordinal);
        int end = existing.IndexOf(EndMarker, StringComparison.Ordinal);
        bool isRepeated = start != existing.LastIndexOf(StartMarker, StringComparison.Ordinal) ||
                          end != existing.LastIndexOf(EndMarker, StringComparison.Ordinal);

        if (start == -1 || end < start || isRepeated)
        {
            merged = existing;
            return false;
        }

        merged = existing[..start] + newSection + existing[(end + EndMarker.Length)..];
        return true;
    }

    private static string Append(string existing, string section, string lineEnding)
    {
        if (string.IsNullOrWhiteSpace(existing))
        {
            return section + lineEnding;
        }

        string separator = existing.EndsWith('\n') ? lineEnding : lineEnding + lineEnding;
        return existing + separator + section + lineEnding;
    }
}
