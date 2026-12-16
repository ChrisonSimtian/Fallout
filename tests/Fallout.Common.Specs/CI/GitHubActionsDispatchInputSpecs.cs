using System;
using System.IO;
using Fallout.Common.CI.GitHubActions;
using Fallout.Common.Execution;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs.CI;

// End-to-end behaviour of workflow_dispatch inputs through the attribute → generator → YAML pipeline,
// across the obsolete and new APIs.
public class GitHubActionsDispatchInputSpecs
{
    private static string Render(TestGitHubActionsAttribute attribute)
    {
        var build = new ConfigurationGenerationSpecs.TestBuild();
        var relevantTargets = ExecutableTargetFactory.CreateAll(build, x => x.Compile);

        var stream = new MemoryStream();
        attribute.Build = build;
        attribute.Stream = new StreamWriter(stream, leaveOpen: true);
        attribute.Generate(relevantTargets);

        stream.Seek(offset: 0, SeekOrigin.Begin);
        return new StreamReader(stream).ReadToEnd();
    }

    private static string RenderInputs(params GitHubActionsInputAttribute[] inputs)
    {
        return Render(new TestGitHubActionsAttribute(GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[] { nameof(ConfigurationGenerationSpecs.TestBuild.Test) },
            Inputs = inputs
        });
    }

    // Regression guard: the obsolete OnWorkflowDispatch*Inputs arrays and equivalent typed String inputs
    // generate byte-identical YAML — migrating off the obsolete API is a no-op on the output.
    [Fact]
    public void Legacy_arrays_and_typed_string_inputs_emit_identical_yaml()
    {
#pragma warning disable FALLOUTOBS001 // comparing the obsolete API against its typed replacement on purpose
        var legacy = Render(new TestGitHubActionsAttribute(GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[]
            {
                nameof(ConfigurationGenerationSpecs.TestBuild.Test)
            },
            OnWorkflowDispatchOptionalInputs = new[]
            {
                "Opt"
            },
            OnWorkflowDispatchRequiredInputs = new[]
            {
                "Req"
            }
        });
#pragma warning restore FALLOUTOBS001

        var typed = Render(new TestGitHubActionsAttribute(GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[]
            {
                nameof(ConfigurationGenerationSpecs.TestBuild.Test)
            },
            Inputs = new[]
            {
                new GitHubActionsInputAttribute("Opt"),
                new GitHubActionsInputAttribute("Req")
                {
                    Required = true
                }
            }
        });

        typed.Should().Be(legacy);
    }

    [Fact]
    public void An_enum_supplies_the_same_choice_yaml_as_the_same_names_typed_out()
    {
        // Arrange
        var typedOut = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            Options = new[] { "Write", "All", "ReadOnly" },
            Default = "ReadOnly"
        };

        var fromEnum = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            OptionsFrom = typeof(Category),
            Default = "ReadOnly"
        };

        // Act
        var typedOutYaml = RenderInputs(typedOut);
        var fromEnumYaml = RenderInputs(fromEnum);

        // Assert
        fromEnumYaml.Should().Be(typedOutYaml);
    }

    [Fact]
    public void A_choice_options_type_that_is_not_an_enum_is_rejected()
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            OptionsFrom = typeof(string)
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*must be an enum*");
    }

    [Fact]
    public void A_choice_enum_without_members_is_rejected()
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            OptionsFrom = typeof(EmptyCategory)
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*requires non-empty*");
    }

    [Fact]
    public void A_nullable_enum_is_not_accepted_as_the_choice_enum()
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            OptionsFrom = typeof(Category?)
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*must be an enum*");
    }

    [Fact]
    public void Typed_out_options_and_a_choice_enum_cannot_be_combined()
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            Options = new[] { "All" },
            OptionsFrom = typeof(Category)
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*both*");
    }

    [Fact]
    public void A_choice_enum_needs_the_choice_input_type()
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.String,
            OptionsFrom = typeof(Category)
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*not 'Choice'*");
    }

    [Theory]
    [InlineData("Missing")]
    [InlineData("readonly")]
    public void A_default_must_match_an_enum_member_name_exactly(string defaultValue)
    {
        // Arrange
        var input = new GitHubActionsInputAttribute("Category")
        {
            Type = GitHubActionsInputType.Choice,
            OptionsFrom = typeof(Category),
            Default = defaultValue
        };

        // Act
        var render = () => RenderInputs(input);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*not one of its options*");
    }

    [Fact]
    public void A_bad_choice_enum_is_rejected_even_when_the_input_targets_another_workflow()
    {
        // Arrange
        var attribute = new TestGitHubActionsAttribute(GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[] { nameof(ConfigurationGenerationSpecs.TestBuild.Test) },
            WorkflowNames = new[] { "test", "other" },
            Inputs = new[]
            {
                new GitHubActionsInputAttribute("Plain"),
                new GitHubActionsInputAttribute("Category")
                {
                    Type = GitHubActionsInputType.Choice,
                    OptionsFrom = typeof(string),
                    Workflows = new[] { "other" }
                }
            }
        };

        // Act
        var render = () => Render(attribute);

        // Assert
        render.Should().Throw<ArgumentException>().WithMessage("*'Category'*must be an enum*");
    }

    private enum Category { Write = 2, All = 0, ReadOnly = 1 }

    private enum EmptyCategory { }

    // Regression guard: a workflow name with spaces is normalized to underscores; an input scoped to the
    // same spelled name must still resolve (not silently drop, not throw "unknown workflow").
    [Fact]
    public void Input_scoped_to_a_spaced_workflow_name_is_included()
    {
        var attribute = new TestGitHubActionsAttribute("My Workflow", GitHubActionsImage.UbuntuLatest)
        {
            InvokedTargets = new[]
            {
                nameof(ConfigurationGenerationSpecs.TestBuild.Test)
            },
            Inputs = new[]
            {
                new GitHubActionsInputAttribute("Scoped")
                {
                    Workflows = new[]
                    {
                        "My Workflow"
                    }
                }
            }
        };

        var render = () => Render(attribute);

        render.Should().NotThrow();
        render().Should().Contain("Scoped:");
    }
}
