using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Fallout.Common.IO;
using Fallout.Migrate.Common;
using Fallout.Migrate.Steps;
using FluentAssertions;
using Xunit;

namespace Fallout.Migrate.Specs;

/// <summary>
/// Covers the <c>dotnet-tools.json</c> rewrite. See #575: the tool has shipped under
/// <c>nuke.globaltool</c>, <c>fallout.cli</c> and <c>fallout.globaltools</c>, and a manifest pinning
/// one of those retired ids cannot reach current releases. The id it moves to is
/// <c>fallout.globaltool</c>, settled in #581.
/// </summary>
public class RewriteToolManifestStepSpecs
{
    private const string ToolVersion = "10.4.0";

    private const string CurrentId = "\"fallout.globaltool\"";

    [Theory]
    [InlineData("nuke.globaltool")]
    [InlineData("fallout.globaltools")]
    [InlineData("fallout.cli")]
    public async Task A_retired_tool_id_is_renamed_to_the_current_one(string retiredId)
    {
        // Arrange
        string manifest = Manifest(retiredId, "10.3.49");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Contain(CurrentId);
        result.After.Should().NotContain($"\"{retiredId}\"");
    }

    [Fact]
    public async Task A_manifest_already_on_the_current_id_is_left_alone()
    {
        // Arrange
        // The point of #581: a consumer already pinning fallout.globaltool has nothing to migrate,
        // so the manifest must come back untouched, including its version pin.
        string manifest = Manifest("fallout.globaltool", "10.3.49");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Be(result.Before);
        result.Summary.EditCount.Should().Be(0);
    }

    [Fact]
    public async Task The_renamed_entry_is_repinned_to_a_version_that_exists_under_the_new_id()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Contain($"\"version\": \"{ToolVersion}\"");
        result.After.Should().NotContain("11.0.18");
    }

    [Fact]
    public async Task A_rename_and_a_repin_count_as_two_edits_in_one_file()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.Summary.EditCount.Should().Be(2);
        result.Summary.FilesChanged.Should().Be(1);
    }

    [Fact]
    public async Task An_unrelated_tool_keeps_its_own_pin()
    {
        // Arrange
        const string manifest = """
                                {
                                  "version": 1,
                                  "isRoot": true,
                                  "tools": {
                                    "fallout.cli": { "version": "11.0.18", "commands": [ "fallout" ] },
                                    "dotnet-format": { "version": "5.1.250801", "commands": [ "dotnet-format" ] }
                                  }
                                }
                                """;

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Contain(CurrentId);
        result.After.Should().Contain("\"version\": \"5.1.250801\"");
        result.After.Should().Contain($"\"version\": \"{ToolVersion}\"");
    }

    [Fact]
    public async Task A_manifest_without_a_fallout_tool_is_left_alone()
    {
        // Arrange
        string manifest = Manifest("dotnet-format", "5.1.250801");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Be(result.Before);
        result.Summary.EditCount.Should().Be(0);
    }

    [Fact]
    public async Task A_second_run_changes_nothing()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion, runs: 2);

        // Assert
        result.Summary.EditCount.Should().Be(0);
    }

    [Fact]
    public async Task A_tool_id_is_matched_without_regard_to_case()
    {
        // Arrange
        string manifest = Manifest("Fallout.Cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Contain(CurrentId);
        result.After.Should().NotContain("Fallout.Cli\"");
    }

    [Fact]
    public async Task The_rest_of_the_renamed_entry_is_kept()
    {
        // Arrange
        const string manifest = """
                                {
                                  "version": 1,
                                  "isRoot": true,
                                  "tools": {
                                    "fallout.cli": {
                                      "version": "11.0.18",
                                      "commands": [ "fallout" ],
                                      "rollForward": true
                                    }
                                  }
                                }
                                """;

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Contain("\"commands\": [ \"fallout\" ]");
        result.After.Should().Contain("\"rollForward\": true");
    }

    [Fact]
    public async Task A_tool_id_that_only_starts_with_a_retired_id_is_not_renamed()
    {
        // Arrange
        string manifest = Manifest("fallout.cli.extras", "1.0.0");

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        result.After.Should().Be(result.Before);
    }

    [Fact]
    public async Task A_manifest_in_a_nested_folder_is_rewritten()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion, manifestPath: "samples/app/.config/dotnet-tools.json");

        // Assert
        result.After.Should().Contain(CurrentId);
    }

    [Fact]
    public async Task A_dry_run_writes_nothing()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, ToolVersion, dryRun: true);

        // Assert
        result.After.Should().Be(result.Before);
        result.Summary.EditCount.Should().Be(2);
    }

    [Fact]
    public async Task Two_retired_ids_in_one_manifest_merge_into_one_entry()
    {
        // Arrange
        const string manifest = """
                                {
                                  "version": 1,
                                  "isRoot": true,
                                  "tools": {
                                    "nuke.globaltool": { "version": "10.1.0", "commands": [ "nuke" ] },
                                    "fallout.cli": { "version": "11.0.18", "commands": [ "fallout" ] }
                                  }
                                }
                                """;

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        (string Name, JsonElement Value)[] tools = ToolsOf(result.After);
        tools.Select(x => x.Name).Should().Equal("fallout.globaltool");
        tools.Single().Value.GetProperty("version").GetString().Should().Be(ToolVersion);
    }

    [Fact]
    public async Task A_retired_entry_merges_into_an_existing_current_entry()
    {
        // Arrange
        const string manifest = """
                                {
                                  "version": 1,
                                  "isRoot": true,
                                  "tools": {
                                    "fallout.globaltool": { "version": "10.3.49", "commands": [ "fallout" ] },
                                    "dotnet-ef": { "version": "9.0.0", "commands": [ "dotnet-ef" ] },
                                    "fallout.cli": { "version": "10.3.45", "commands": [ "fallout" ] }
                                  }
                                }
                                """;

        // Act
        var result = await Migrate(manifest, ToolVersion);

        // Assert
        (string Name, JsonElement Value)[] tools = ToolsOf(result.After);
        tools.Select(x => x.Name).Should().BeEquivalentTo("fallout.globaltool", "dotnet-ef");
        tools.Single(x => x.Name == "dotnet-ef").Value.GetProperty("version").GetString().Should().Be("9.0.0");
    }

    [Fact]
    public async Task Pinning_a_prerelease_adds_a_warning()
    {
        // Arrange
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, "10.4.0-rc.5");

        // Assert
        result.Summary.Warnings.Should().ContainSingle().Which.Should().Contain("10.4.0-rc.5");
    }

    [Fact]
    public async Task The_migration_stops_before_writing_when_no_tool_version_resolved()
    {
        // Arrange
        // NuGet could not be reached. Renaming the id and keeping the old pin would leave a manifest
        // that no longer restores, so the step stops the whole migration instead.
        string manifest = Manifest("fallout.cli", "11.0.18");

        // Act
        var result = await Migrate(manifest, toolVersion: null);

        // Assert
        result.Summary.Failure.Should().Contain("fallout.globaltool");
        result.After.Should().Be(result.Before);
        result.Summary.EditCount.Should().Be(0);
    }

    [Fact]
    public async Task A_missing_tool_version_is_no_problem_when_no_manifest_needs_it()
    {
        // Arrange
        string manifest = Manifest("fallout.globaltool", "10.3.49");

        // Act
        var result = await Migrate(manifest, toolVersion: null);

        // Assert
        result.Summary.Failure.Should().BeNull();
    }

    [Fact]
    public async Task A_repository_without_a_manifest_is_left_alone()
    {
        // Act
        var result = await Migrate(manifest: null, ToolVersion);

        // Assert
        result.Summary.Failure.Should().BeNull();
        result.After.Should().BeNull();
    }

    /// <summary>
    /// Runs the step against a temporary repository holding <paramref name="manifest"/>, and returns
    /// the manifest before and after (<c>null</c> when there is none) and the summary of the last run.
    /// </summary>
    private static async Task<(string Before, string After, Summary Summary)> Migrate(
        string manifest,
        string toolVersion,
        bool dryRun = false,
        int runs = 1,
        string manifestPath = ".config/dotnet-tools.json")
    {
        AbsolutePath root = AbsolutePath.Temp("fallout-rewrite-tool-manifest");
        root.CreateDirectory();

        try
        {
            AbsolutePath path = root / manifestPath;
            if (manifest is not null)
            {
                path.WriteAllText(manifest);
            }

            string before = path.FileExists() ? path.ReadAllText() : null;
            MigrationContext context = new()
            {
                RootDirectory = root,
                DryRun = dryRun,
                Log = TextWriter.Null,
                ToolVersion = toolVersion
            };

            Summary summary = new();
            for (int run = 0; run < runs; run++)
            {
                summary = new Summary();
                await new RewriteToolManifestStep().ExecuteAsync(context, summary);
            }

            return (before, path.FileExists() ? path.ReadAllText() : null, summary);
        }
        finally
        {
            root.DeleteDirectory();
        }
    }

    private static (string Name, JsonElement Value)[] ToolsOf(string manifest)
    {
        using JsonDocument document = JsonDocument.Parse(manifest);
        return document.RootElement.GetProperty("tools").EnumerateObject()
            .Select(x => (x.Name, x.Value.Clone()))
            .ToArray();
    }

    private static string Manifest(string toolId, string version) =>
        $$"""
          {
            "version": 1,
            "isRoot": true,
            "tools": {
              "{{toolId}}": {
                "version": "{{version}}",
                "commands": [ "fallout" ]
              }
            }
          }
          """;
}
