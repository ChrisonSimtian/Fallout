using System;
using System.IO;
using Fallout.Common.CI.GitHubActions;
using Fallout.Common.Execution;
using Fallout.Testing;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs.CI;

// Spec: PR 750 and docs "Workflow Dispatch Inputs". Whole-YAML checks and every documented failure case.
public class GitHubActionsOptionsFromSnapshotSpecs
{
    private static string Render(string workflowName, string[] workflowNames, params GitHubActionsInputAttribute[] inputs)
    {
        var build = new ConfigurationGenerationSpecs.TestBuild();
        var relevantTargets = ExecutableTargetFactory.CreateAll(build, x => x.Compile);

        var stream = new MemoryStream();
        var attribute = new TestGitHubActionsAttribute(workflowName, GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[] { nameof(ConfigurationGenerationSpecs.TestBuild.Test) },
            Inputs = inputs,
            WorkflowNames = workflowNames
        };
        attribute.Build = build;
        attribute.Stream = new StreamWriter(stream, leaveOpen: true);
        attribute.Generate(relevantTargets);

        stream.Seek(offset: 0, SeekOrigin.Begin);
        return new StreamReader(stream).ReadToEnd();
    }

    private static string Render(params GitHubActionsInputAttribute[] inputs) => Render("test", null, inputs);

    private static GitHubActionsInputAttribute Choice(string name, Type optionsFrom, string @default = null) =>
        new(name) { Type = GitHubActionsInputType.Choice, OptionsFrom = optionsFrom, Default = @default };

    [Fact]
    public void Options_from_enum_render_the_same_full_yaml_as_identical_explicit_options()
    {
        // Act
        var fromEnum = Render(Choice("Category", typeof(Category), nameof(Category.ReadOnly)));
        var explicitOptions = Render(new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            Options = new[] { "All", "ReadOnly", "Write" },
            Default = "ReadOnly"
        });

        // Assert
        fromEnum.Should().Be(explicitOptions);
        Snapshot.Verify(fromEnum, "yaml");
    }

    [Fact]
    public void Docs_example_renders_all_three_options_in_order_with_read_only_default()
    {
        // Act
        var yaml = Render(Choice("Category", typeof(Category), nameof(Category.ReadOnly)));

        // Assert
        yaml.Should().Contain("type: choice");
        yaml.Should().Contain("default: ReadOnly");
        yaml.IndexOf("- \"All\"", StringComparison.Ordinal).Should().BePositive();
        yaml.IndexOf("- \"ReadOnly\"", StringComparison.Ordinal).Should().BeGreaterThan(yaml.IndexOf("- \"All\"", StringComparison.Ordinal));
        yaml.IndexOf("- \"Write\"", StringComparison.Ordinal).Should().BeGreaterThan(yaml.IndexOf("- \"ReadOnly\"", StringComparison.Ordinal));
    }

    [Fact]
    public void Non_enum_options_from_throws_naming_the_input()
    {
        var act = () => Render(Choice("Pick", typeof(string)));

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Empty_enum_throws_naming_the_input()
    {
        var act = () => Render(Choice("Pick", typeof(EmptyEnum)));

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Options_from_and_options_both_set_throws_naming_the_input()
    {
        var input = Choice("Pick", typeof(Category));
        input.Options = new[] { "x" };

        var act = () => Render(input);

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Options_from_on_a_non_choice_input_throws_naming_the_input()
    {
        var input = new GitHubActionsInputAttribute("Pick") { Type = GitHubActionsInputType.String, OptionsFrom = typeof(Category) };

        var act = () => Render(input);

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Default_that_is_not_an_enum_name_throws_naming_the_input()
    {
        var act = () => Render(Choice("Pick", typeof(Category), "Missing"));

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Default_differing_only_in_case_throws_naming_the_input()
    {
        var act = () => Render(Choice("Pick", typeof(Category), "readonly"));

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Nullable_enum_throws_naming_the_input()
    {
        var act = () => Render(Choice("Pick", typeof(Category?)));

        act.Should().Throw<ArgumentException>().WithMessage("*Pick*");
    }

    [Fact]
    public void Two_options_from_inputs_with_different_enums_each_keep_their_own_options()
    {
        // Act
        var yaml = Render(Choice("First", typeof(Category), "All"), Choice("Second", typeof(Color), "Red"));

        // Assert
        var first = yaml.IndexOf("First:", StringComparison.Ordinal);
        var second = yaml.IndexOf("Second:", StringComparison.Ordinal);
        first.Should().BeGreaterThan(-1);
        second.Should().BeGreaterThan(first);
        var firstBlock = yaml.Substring(first, second - first);
        var secondBlock = yaml.Substring(second);
        firstBlock.Should().Contain("- \"ReadOnly\"").And.NotContain("- \"Red\"");
        secondBlock.Should().Contain("- \"Red\"").And.Contain("- \"Blue\"").And.NotContain("- \"ReadOnly\"");
        firstBlock.Should().Contain("default: All");
        secondBlock.Should().Contain("default: Red");
    }

    [Fact]
    public void Nested_and_top_level_enums_with_the_same_names_render_identically()
    {
        // Act
        var nested = Render(Choice("Pick", typeof(NestedCategory), "ReadOnly"));
        var topLevel = Render(Choice("Pick", typeof(Category), "ReadOnly"));

        // Assert
        nested.Should().Be(topLevel);
    }

    private enum NestedCategory { All, ReadOnly, Write }

    private enum EmptyEnum { }

    private enum Color { Red, Green, Blue }
}

internal enum Category { All, ReadOnly, Write }
