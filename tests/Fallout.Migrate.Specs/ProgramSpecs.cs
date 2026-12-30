using System;
using System.IO;
using System.Threading.Tasks;
using Fallout.Common;
using Fallout.Common.IO;
using FluentAssertions;
using Spectre.Console;
using Spectre.Console.Cli;
using Xunit;

namespace Fallout.Migrate.Specs;

public class ProgramSpecs : IDisposable
{
    private const string OriginalCsproj =
        """
        <Project Sdk="Microsoft.NET.Sdk">
          <ItemGroup>
            <PackageReference Include="Nuke.Common" Version="9.0.0" />
          </ItemGroup>
        </Project>
        """;

    private readonly AbsolutePath tempDirectory;
    private readonly AbsolutePath csproj;
    private readonly IDisposable workingDirectory;
    private readonly StringWriter output = new();
    private readonly CommandApp<MigrateCommand> app;

    public ProgramSpecs()
    {
        // Arrange
        tempDirectory = AbsolutePath.Temp("fallout-migrate-program-test");
        (tempDirectory / "build").CreateDirectory();
        (tempDirectory / ".nuke").CreateDirectory();
        csproj = tempDirectory / "build" / "_build.csproj";
        csproj.WriteAllText(OriginalCsproj, eofLineBreak: false);

        // The specs pass no path argument, so the tool would migrate the working directory.
        workingDirectory = tempDirectory.SwitchWorkingDirectory();

        // Give the app its own console. The shared AnsiConsole.Console keeps the Console.Out
        // it saw first, so Console.SetOut misses its output once another spec has used it.
        app = Program.CreateApp();
        app.Configure(config => config.ConfigureConsole(
            AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) })));
    }

    [Fact]
    public async Task Unknown_option_fails_and_changes_nothing()
    {
        // Act
        var exitCode = await app.RunAsync(["--bogus-flag"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().NotBe(0);
        csproj.ReadAllText().Should().Be(OriginalCsproj);
        (tempDirectory / ".nuke").DirectoryExists().Should().BeTrue();
        (tempDirectory / ".fallout").DirectoryExists().Should().BeFalse();
    }

    [Fact]
    public async Task Arguments_after_a_double_dash_fail_and_change_nothing()
    {
        // Act
        var exitCode = await app.RunAsync(["--", "--dry-run"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().NotBe(0);
        output.ToString().Should().Contain("--dry-run");
        csproj.ReadAllText().Should().Be(OriginalCsproj);
        (tempDirectory / ".nuke").DirectoryExists().Should().BeTrue();
        (tempDirectory / ".fallout").DirectoryExists().Should().BeFalse();
    }

    [Fact]
    public async Task Version_option_prints_version_and_changes_nothing()
    {
        // Act
        var exitCode = await app.RunAsync(["--version"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(0, "--version is a valid option");
        output.ToString().Should().MatchRegex(@"^(\d+\.\d+\.\d+|LOCAL)");
        csproj.ReadAllText().Should().Be(OriginalCsproj);
        (tempDirectory / ".nuke").DirectoryExists().Should().BeTrue();
        (tempDirectory / ".fallout").DirectoryExists().Should().BeFalse();
    }

    public void Dispose()
    {
        workingDirectory.Dispose();
        tempDirectory.DeleteDirectory();
    }
}
