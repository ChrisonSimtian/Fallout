using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Fallout.Build.Execution.Extensions;
using Fallout.Common.Execution;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs.Execution;

public class SerializeBuildGraphAttributeSpecs
{
    [Fact]
    public void Written_graph_lists_the_declared_parameters_of_the_build()
    {
        // Arrange
        // FalloutBuild.TemporaryDirectory is static, so the file lands in the run's real temp directory.
        var attribute = new SerializeBuildGraphAttribute { Build = new ParameterBuild() };
        var graphFile = FalloutBuild.TemporaryDirectory / "build-graph.json";

        // Act
        attribute.OnBuildInitialized(new List<ExecutableTarget>(), new List<ExecutableTarget>());

        // Assert
        using var doc = JsonDocument.Parse(File.ReadAllText(graphFile));
        var parameters = doc.RootElement.GetProperty("parameters").EnumerateArray().ToList();
        parameters.Should().Contain(x => x.GetProperty("name").GetString() == "sample-secret"
                                         && x.GetProperty("secret").GetBoolean());
        parameters.Should().Contain(x => x.GetProperty("name").GetString() == "sample-plain"
                                         && !x.GetProperty("secret").GetBoolean());
    }

    private class ParameterBuild : FalloutBuild
    {
        [Parameter("A plain parameter")]
        public string SamplePlain { get; set; }

        [Parameter("A secret parameter"), Secret]
        public string SampleSecret { get; set; }
    }
}
