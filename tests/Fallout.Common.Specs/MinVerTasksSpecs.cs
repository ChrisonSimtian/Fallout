using Fallout.Common.Tools.MinVer;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs;

public class MinVerTasksSpecs
{
    [Theory]
    [InlineData("minver.dll")]
    [InlineData("minver-cli.dll")]
    public void Finds_the_executable_of_old_and_new_tool_versions(string fileName)
    {
        // Act
        var executables = MinVerTasks.PackageExecutable.Split('|');

        // Assert
        executables.Should().Contain(fileName, "version 7 renamed minver-cli.dll to minver.dll");
    }
}
