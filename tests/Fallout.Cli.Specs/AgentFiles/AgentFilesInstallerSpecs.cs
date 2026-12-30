using System;
using System.IO;
using System.Text;
using Fallout.Cli.AgentFiles;
using Fallout.Cli.Specs.Commands;
using Fallout.Common.IO;
using FluentAssertions;
using Xunit;

namespace Fallout.Cli.Specs.AgentFiles;

public class AgentFilesInstallerSpecs
{
    [Fact]
    public void Nothing_is_added_when_the_user_declines()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        var prompts = new FakeConsolePrompts { ConfirmationResult = false };

        // Act
        new AgentFilesInstaller(prompts).OfferToAdd(repository.Root, isRequested: false);

        // Assert
        prompts.Questions.Should().ContainSingle();
        repository.Root.GlobFiles("**/*").Should().BeEmpty();
    }

    [Fact]
    public void Nothing_is_added_when_nobody_can_answer()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        var prompts = new FakeConsolePrompts { IsInteractive = false, ConfirmationResult = true };

        // Act
        new AgentFilesInstaller(prompts).OfferToAdd(repository.Root, isRequested: false);

        // Assert
        prompts.Questions.Should().BeEmpty();
        repository.Root.GlobFiles("**/*").Should().BeEmpty();
    }

    [Fact]
    public void The_flag_adds_the_files_without_a_question()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        var prompts = new FakeConsolePrompts();

        // Act
        new AgentFilesInstaller(prompts).OfferToAdd(repository.Root, isRequested: true);

        // Assert
        prompts.Questions.Should().BeEmpty();
        repository.Root.GlobFiles("**/*").Should().BeEquivalentTo([repository.AgentsFile, repository.Skill]);
    }

    [Fact]
    public void A_repository_that_uses_claude_code_gets_a_second_copy()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        (repository.Root / "CLAUDE.md").WriteAllText("# Rules");

        // Act
        new AgentFilesInstaller(new FakeConsolePrompts()).OfferToAdd(repository.Root, isRequested: true);

        // Assert
        repository.ClaudeSkill.ReadAllText().Should().Be(repository.Skill.ReadAllText());
    }

    [Fact]
    public void An_update_without_the_flag_does_not_add_missing_files()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        repository.AgentsFile.WriteAllText("# Rules");
        var prompts = new FakeConsolePrompts { ConfirmationResult = true };

        // Act
        new AgentFilesInstaller(prompts).Update(repository.Root, isRequested: false);

        // Assert
        prompts.Questions.Should().BeEmpty();
        repository.Skill.FileExists().Should().BeFalse();
        repository.AgentsFile.ReadAllText().Should().Be("# Rules\n");
    }

    [Fact]
    public void An_update_replaces_an_older_skill_that_was_not_edited()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        repository.Skill.WriteAllText(AgentSkill.Create("content-hash: \"_CONTENT_HASH_\"\nOld text", "10.0.0"));
        var prompts = new FakeConsolePrompts { ConfirmationResult = true };

        // Act
        new AgentFilesInstaller(prompts).Update(repository.Root, isRequested: false);

        // Assert
        prompts.Questions.Should().ContainSingle();
        repository.Skill.ReadAllText().Should().NotContain("Old text").And.Contain("name: fallout-build");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_edited_skill_is_kept_unless_the_user_agrees(bool isInteractive)
    {
        // Arrange
        using var repository = new TemporaryRepository();
        repository.Skill.WriteAllText("My own text");
        var prompts = new FakeConsolePrompts { IsInteractive = isInteractive, ConfirmationResult = false };

        // Act
        new AgentFilesInstaller(prompts).Update(repository.Root, isRequested: true);

        // Assert
        prompts.Questions.Should().HaveCount(isInteractive ? 1 : 0);
        repository.Skill.ReadAllText().Should().Be("My own text\n");
    }

    [Fact]
    public void An_edited_skill_is_replaced_when_the_user_agrees()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        repository.Skill.WriteAllText("My own text");
        var prompts = new FakeConsolePrompts { ConfirmationResult = true };

        // Act
        new AgentFilesInstaller(prompts).Update(repository.Root, isRequested: true);

        // Assert
        repository.Skill.ReadAllText().Should().Contain("name: fallout-build");
    }

    [Fact]
    public void Existing_agent_instructions_keep_their_bytes()
    {
        // Arrange
        using var repository = new TemporaryRepository();
        var original = Encoding.UTF8.GetBytes("\uFEFF# Regeln für Agenten\r\n");
        repository.AgentsFile.WriteAllBytes(original);

        // Act
        new AgentFilesInstaller(new FakeConsolePrompts()).OfferToAdd(repository.Root, isRequested: true);

        // Assert
        File.ReadAllBytes(repository.AgentsFile).Should().StartWith(original);
    }

    private sealed class TemporaryRepository : IDisposable
    {
        public TemporaryRepository() => Root.CreateDirectory();

        public AbsolutePath Root { get; } =
            (AbsolutePath)Path.Combine(Path.GetTempPath(), "fallout-agent-files-" + Guid.NewGuid().ToString("N"));

        public AbsolutePath AgentsFile => Root / "AGENTS.md";
        public AbsolutePath Skill => Root / ".agents" / "skills" / "fallout-build" / "SKILL.md";
        public AbsolutePath ClaudeSkill => Root / ".claude" / "skills" / "fallout-build" / "SKILL.md";

        public void Dispose() => Root.DeleteDirectory();
    }
}
