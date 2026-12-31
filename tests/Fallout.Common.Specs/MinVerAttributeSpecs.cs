using Fallout.Common.Tools.MinVer;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs;

public class MinVerAttributeSpecs
{
    [Fact]
    public void The_build_number_is_not_updated_by_default()
    {
        // Act
        var attribute = new MinVerAttribute();

        // Assert
        attribute.UpdateBuildNumber.Should().BeFalse("existing builds must opt in to a changed CI build number");
    }
}
