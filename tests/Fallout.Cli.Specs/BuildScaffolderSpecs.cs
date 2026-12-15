using System.Linq;
using System.Reflection;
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

    [Fact]
    public void No_embedded_template_is_named_like_a_csproj_file()
    {
        // GitHub's dependency submission restores the first 20 *.csproj files it finds.
        // A template with placeholders in a .csproj file breaks that job. The templates\* folder
        // is embedded as a whole, so any .csproj file placed there shows up in this list.

        // Arrange
        var assembly = typeof(BuildScaffolder).Assembly;

        // Act
        var names = assembly.GetManifestResourceNames()
            .Where(x => x.Contains(".templates."))
            .ToList();

        // Assert
        names.Should().NotBeEmpty();
        names.Should().NotContain(x => x.EndsWith(".csproj", System.StringComparison.OrdinalIgnoreCase));
    }
}
