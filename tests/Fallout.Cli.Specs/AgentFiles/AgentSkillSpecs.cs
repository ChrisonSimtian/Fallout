using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Fallout.Cli.AgentFiles;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Fallout.Cli.Specs.AgentFiles;

public class AgentSkillSpecs
{
    private const string Template = "version: \"_FALLOUT_VERSION_\"\ncontent-hash: \"_CONTENT_HASH_\"\n\nText\n";

    [Fact]
    public void A_new_skill_names_its_version_and_is_not_edited()
    {
        // Act
        var content = AgentSkill.Create(Template, "10.6.0");

        // Assert
        content.Should().Contain("version: \"10.6.0\"").And.NotContain("_CONTENT_HASH_");
        AgentSkill.IsEdited(content).Should().BeFalse();
    }

    [Fact]
    public void Changed_text_is_an_edit()
    {
        // Arrange
        var content = AgentSkill.Create(Template, "10.6.0");

        // Act
        var isEdited = AgentSkill.IsEdited(content.Replace("Text", "Other text"));

        // Assert
        isEdited.Should().BeTrue();
    }

    [Fact]
    public void Other_line_endings_are_not_an_edit()
    {
        // Arrange
        var content = AgentSkill.Create(Template, "10.6.0");

        // Act
        var isEdited = AgentSkill.IsEdited(content.ReplaceLineEndings("\r\n"));

        // Assert
        isEdited.Should().BeFalse();
    }

    [Fact]
    public void A_file_without_a_hash_counts_as_edited()
    {
        // Act
        var isEdited = AgentSkill.IsEdited("A skill the user wrote");

        // Assert
        isEdited.Should().BeTrue();
    }

    [Fact]
    public void Every_csharp_example_in_the_skill_compiles()
    {
        // The first example is a complete file. All others are members of its class.

        // Arrange
        var scaffolder = new BuildScaffolder();
        var skill = string.Join("\n", scaffolder.GetTemplate("agent-skill.md"));
        var examples = Regex.Matches(skill, "```csharp\n(.*?)```", RegexOptions.Singleline)
            .Select(x => x.Groups[1].Value)
            .ToList();
        var buildClass = examples[0].TrimEnd().TrimEnd('}') + string.Join("\n", examples.Skip(1)) + "}";
        var configuration = string.Join("\n", scaffolder.GetTemplate("Configuration.cs"));

        // Act
        var errors = CSharpCompilation.Create(
                "Skill",
                new[] { buildClass, configuration }.Select(x => CSharpSyntaxTree.ParseText(x)),
                ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES"))!
                    .Split(Path.PathSeparator)
                    .Select(x => MetadataReference.CreateFromFile(x)))
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(x => x.Severity == DiagnosticSeverity.Error || x.Id is "CS0618" or "CS0612")
            .Select(x => x.ToString());

        // Assert
        examples.Should().HaveCountGreaterThan(1);
        errors.Should().BeEmpty();
    }
}
