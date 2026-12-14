using System.Linq;
using FluentAssertions;
using Xunit;

namespace Fallout.Cli.Specs;

public class BuildScaffolderSpecs
{
    [Fact]
    public void Build_project_template_is_embedded_under_a_non_csproj_name()
    {
        // The file must not end in .csproj. GitHub's dependency submission restores every
        // *.csproj it finds, and this template has placeholders that cannot be restored.

        // Arrange
        var scaffolder = new BuildScaffolder();

        // Act
        var lines = scaffolder.GetTemplate("_build.csproj.template");

        // Assert
        lines.Should().NotBeEmpty();
        lines.Any(x => x.Contains("_TARGET_FRAMEWORK_")).Should().BeTrue();
        lines.Any(x => x.Contains("_FALLOUT_VERSION_")).Should().BeTrue();
    }
}
