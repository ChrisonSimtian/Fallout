using Fallout.Common.Tooling;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs;

public class NuGetVersionSelectionSpecs
{
    [Fact]
    public void The_latest_stable_version_in_the_major_is_selected()
    {
        // Arrange
        string[] versions = ["10.3.49", "10.4.0-rc.5", "10.4.0", "10.5.0-rc.3", "10.5.0", "11.0.18", "not-a-version"];

        // Act
        string result = NuGetVersionResolver.FindLatestMatchingVersion(versions, major: 10, includePrereleases: false);

        // Assert
        result.Should().Be("10.5.0");
    }

    [Fact]
    public void A_prerelease_is_selected_when_it_is_the_newest_and_prereleases_are_included()
    {
        // Arrange
        string[] versions = ["10.4.0", "10.5.0-rc.3"];

        // Act
        string result = NuGetVersionResolver.FindLatestMatchingVersion(versions, major: 10, includePrereleases: true);

        // Assert
        result.Should().Be("10.5.0-rc.3");
    }

    [Fact]
    public void Prereleases_are_skipped_when_they_are_not_included()
    {
        // Arrange
        string[] versions = ["10.4.0", "10.5.0-rc.3"];

        // Act
        string result = NuGetVersionResolver.FindLatestMatchingVersion(versions, major: 10, includePrereleases: false);

        // Assert
        result.Should().Be("10.4.0");
    }

    [Fact]
    public void Nothing_is_selected_when_no_version_has_the_major()
    {
        // Arrange
        string[] versions = ["10.4.0", "11.0.18"];

        // Act
        string result = NuGetVersionResolver.FindLatestMatchingVersion(versions, major: 12, includePrereleases: true);

        // Assert
        result.Should().BeNull();
    }
}
