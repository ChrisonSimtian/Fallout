using System.Reflection;
using Fallout.Common.CI.AppVeyor;
using Fallout.Common.CI.AzurePipelines;
using Fallout.Common.CI.TeamCity;
using Fallout.Common.Tooling;
using Fallout.Common.ValueInjection;

namespace Fallout.Common.Tools.MinVer;

/// <summary>
/// Injects an instance of <see cref="MinVer"/> based on the local repository.
/// </summary>
public class MinVerAttribute : ValueInjectionAttributeBase
{
    public string Framework { get; set; }

    public bool UpdateBuildNumber { get; set; } = true;

    public MinVerVersionPart AutoIncrement { get; set; }

    public string BuildMetadata { get; set; }

    public string DefaultPreReleaseIdentifiers { get; set; }

    public bool IgnoreHeight { get; set; }

    public string MinimumMajorMinor { get; set; }

    public string TagPrefix { get; set; }

    public override object GetValue(MemberInfo member, object instance)
    {
        MinVer version = MinVerTasks.MinVer(s => s
                .SetFramework(Framework)
                .SetAutoIncrement(AutoIncrement)
                .SetBuildMetadata(BuildMetadata)
                .SetDefaultPreReleaseIdentifiers(DefaultPreReleaseIdentifiers)
                .SetIgnoreHeight(IgnoreHeight)
                .SetMinimumMajorMinor(MinimumMajorMinor)
                .SetTagPrefix(TagPrefix)
                .DisableProcessOutputLogging())
            .Result;

        if (UpdateBuildNumber)
        {
            AzurePipelines.Instance?.UpdateBuildNumber(version.Version);
            TeamCity.Instance?.SetBuildNumber(version.Version);
            AppVeyor.Instance?.UpdateBuildVersion(version.Version);
        }

        return version;
    }
}
