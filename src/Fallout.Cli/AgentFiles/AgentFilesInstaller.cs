using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Fallout.Cli.Prompts;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Utilities;

namespace Fallout.Cli.AgentFiles;

/// <summary>
/// Adds and updates the files that teach AI agents to use Fallout: a skill file and a section in <c>AGENTS.md</c>.
/// </summary>
internal sealed class AgentFilesInstaller(IConsolePrompts prompts)
{
    private const string RequestArgument = "--agent-skill";
    private const string AgentsFileName = "AGENTS.md";
    private const string SkillFile = "skills/fallout-build/SKILL.md";

    /// <summary>
    /// Returns <c>true</c> when the command line asks for the agent files, so no question is needed.
    /// </summary>
    public static bool IsRequested(IEnumerable<string> args)
        => args.Any(x => x.EqualsOrdinalIgnoreCase(RequestArgument));

    /// <summary>
    /// Adds the files if <paramref name="isRequested"/> is set or the user agrees. Without a user to ask,
    /// it adds nothing.
    /// </summary>
    public void OfferToAdd(AbsolutePath rootDirectory, bool isRequested)
    {
        if (isRequested || Confirm($"Add a skill for AI agents and a Fallout section in {AgentsFileName}?"))
        {
            AddOrUpdate(rootDirectory);
        }
    }

    /// <summary>
    /// Updates the files that exist, after the user agrees. Missing files are only added when
    /// <paramref name="isRequested"/> is set.
    /// </summary>
    public void Update(AbsolutePath rootDirectory, bool isRequested)
    {
        if (isRequested)
        {
            AddOrUpdate(rootDirectory);
            return;
        }

        List<AbsolutePath> skillFiles = GetPossibleSkillFiles(rootDirectory).Where(x => x.FileExists()).ToList();
        AbsolutePath agentsFile = rootDirectory / AgentsFileName;
        bool hasSection = agentsFile.FileExists() && AgentsFileSection.HasMarker(agentsFile.ReadAllText());

        if ((skillFiles.Count == 0 && !hasSection) || !Confirm("Update the files for AI agents?"))
        {
            return;
        }

        skillFiles.ForEach(WriteSkill);
        if (hasSection)
        {
            WriteSection(agentsFile);
        }
    }

    private void AddOrUpdate(AbsolutePath rootDirectory)
    {
        GetSkillFiles(rootDirectory).ForEach(WriteSkill);
        WriteSection(rootDirectory / AgentsFileName);
    }

    /// <summary>
    /// Claude Code does not read <c>.agents/skills</c>, so a repository that uses it gets a second copy.
    /// </summary>
    private static List<AbsolutePath> GetSkillFiles(AbsolutePath rootDirectory)
    {
        bool usesClaudeCode = (rootDirectory / ".claude").DirectoryExists() || (rootDirectory / "CLAUDE.md").FileExists();
        return GetPossibleSkillFiles(rootDirectory).Take(usesClaudeCode ? 2 : 1).ToList();
    }

    private static AbsolutePath[] GetPossibleSkillFiles(AbsolutePath rootDirectory)
        => [rootDirectory / ".agents" / SkillFile, rootDirectory / ".claude" / SkillFile];

    private void WriteSkill(AbsolutePath file)
    {
        bool isEdited = file.FileExists() && AgentSkill.IsEdited(file.ReadAllText());
        if (isEdited && !Confirm($"{file} has been edited. Overwrite it?"))
        {
            Host.Warning($"Kept {file} because it has been edited.");
            return;
        }

        string version = typeof(AgentFilesInstaller).GetTypeInfo().Assembly.GetVersionText();
        file.WriteAllText(AgentSkill.Create(GetTemplate("agent-skill.md"), version));
        Host.Information($"Wrote {file}");
    }

    private static void WriteSection(AbsolutePath file)
    {
        (string existing, Encoding encoding) = ReadWithEncoding(file);
        if (!AgentsFileSection.TryMerge(existing, GetTemplate("agents-section.md"), out string merged))
        {
            Host.Warning($"Did not change {file} because its fallout:start and fallout:end markers do not form one pair.");
            return;
        }

        file.WriteAllText(merged, encoding, eofLineBreak: false);
        Host.Information($"Wrote {file}");
    }

    /// <summary>
    /// Also returns the encoding, so that writing the file back keeps its byte order mark.
    /// </summary>
    private static (string Content, Encoding Encoding) ReadWithEncoding(AbsolutePath file)
    {
        var defaultEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        if (!file.FileExists())
        {
            return (string.Empty, defaultEncoding);
        }

        using var reader = new StreamReader(file, defaultEncoding, detectEncodingFromByteOrderMarks: true);
        string content = reader.ReadToEnd();
        return (content, reader.CurrentEncoding);
    }

    private static string GetTemplate(string name)
        => ResourceUtility.GetResourceAllText<BuildScaffolder>($"templates.{name}").ReplaceLineEndings("\n");

    private bool Confirm(string question)
        => prompts.IsInteractive && prompts.PromptForConfirmation(question);
}
