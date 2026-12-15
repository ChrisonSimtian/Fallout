namespace Fallout.Common;

/// <summary>
/// Shared text for APIs that are scheduled for removal. Use these constants in <c>[Obsolete]</c>
/// messages. Searching for their usages lists everything that must go in the next major version.
/// </summary>
public static class Retirement
{
    /// <summary>Marks an API that will be removed in v11.</summary>
    public const string V11 = "Will retire in v11";

    /// <summary>Help link for <c>FALLOUTOBS0xx</c> diagnostics. Lists the allocated IDs.</summary>
    public const string UrlFormat = "https://github.com/Fallout-build/Fallout/blob/main/docs/obsolete_apis.md";
}
