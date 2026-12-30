using Fallout.Cli.AgentFiles;
using FluentAssertions;
using Xunit;

namespace Fallout.Cli.Specs.AgentFiles;

public class AgentsFileSectionSpecs
{
    private const string Section = "<!-- fallout:start -->\nNew\n<!-- fallout:end -->\n";

    [Fact]
    public void An_empty_file_gets_only_the_section()
    {
        // Act
        AgentsFileSection.TryMerge("", Section, out var merged);

        // Assert
        merged.Should().Be(Section);
    }

    [Fact]
    public void The_section_is_added_after_the_existing_text()
    {
        // Act
        AgentsFileSection.TryMerge("# Rules\n", Section, out var merged);

        // Assert
        merged.Should().Be("# Rules\n\n" + Section);
    }

    [Fact]
    public void Only_the_text_between_the_markers_is_replaced()
    {
        // Act
        AgentsFileSection.TryMerge(
            "Before  \n<!-- fallout:start -->\nOld\n<!-- fallout:end -->\n\n\nAfter",
            Section,
            out var merged);

        // Assert
        merged.Should().Be("Before  \n<!-- fallout:start -->\nNew\n<!-- fallout:end -->\n\n\nAfter");
    }

    [Fact]
    public void The_section_takes_over_windows_line_endings()
    {
        // Act
        AgentsFileSection.TryMerge("# Rules\r\n", Section, out var merged);

        // Assert
        merged.Should().Be("# Rules\r\n\r\n<!-- fallout:start -->\r\nNew\r\n<!-- fallout:end -->\r\n");
    }

    [Theory]
    [InlineData("<!-- fallout:start -->\nText without an end marker")]
    [InlineData("Text without a start marker\n<!-- fallout:end -->")]
    [InlineData("<!-- fallout:end -->\nWrong order\n<!-- fallout:start -->")]
    [InlineData("<!-- fallout:start -->\n<!-- fallout:start -->\nRepeated\n<!-- fallout:end -->")]
    public void Text_with_unclear_markers_is_left_alone(string existing)
    {
        // Act
        var isMerged = AgentsFileSection.TryMerge(existing, Section, out var merged);

        // Assert
        isMerged.Should().BeFalse();
        merged.Should().Be(existing);
    }
}
