using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using Fallout.Build.Execution;
using Fallout.Common.Execution;
using Serilog;
using Xunit;

namespace Fallout.Common.Specs;

/// <summary>
/// Derived from the FT-9 spec (#314, PR #454) only: two builds back-to-back in one process
/// must not leak per-run state, and the run's log file must be released when the run ends.
/// </summary>
[Collection(ProcessGlobalStateCollection.Name)]
public class QaDerivedReentrancySpecs
{
    private class QaBuild : FalloutBuild
    {
        public static Action OnRun = () => { };
        public static string LogPath;
        public static List<string> SinkTexts = [];

        public Target Work => _ => _.Executes(() => OnRun());
    }

    private static int Run(Action body = null)
    {
        QaBuild.OnRun = () =>
        {
            QaBuild.LogPath = Path.Combine(FalloutBuild.RootDirectory, ".fallout", "temp", "build.log");
            body?.Invoke();
            QaBuild.SinkTexts = InMemorySink.Instance.LogEvents.Select(x => x.RenderMessage()).ToList();
        };
        try
        {
            return BuildManager.Execute<QaBuild>([x => x.Work]);
        }
        catch (Exception)
        {
            return int.MinValue;
        }
    }

    private static string ReadLog()
    {
        using var stream = new FileStream(QaBuild.LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [Fact]
    public void A_second_run_succeeds_when_the_first_logged_no_warning()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run(() => Log.Information("QA quiet first run"));

        // Act
        var second = Run();

        // Assert
        second.Should().Be(0);
    }

    [Fact]
    public void A_second_run_succeeds_when_the_first_logged_a_warning_and_an_error()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run(() =>
        {
            Log.Warning("QA warning in run one");
            Log.Error("QA error in run one");
        });

        // Act
        var second = Run();

        // Assert
        second.Should().Be(0);
    }

    [Fact]
    public void The_log_file_can_be_reopened_exclusively_after_a_quiet_run()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run();

        // Act
        var open = () =>
        {
            using var stream = new FileStream(QaBuild.LogPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        };

        // Assert
        open.Should().NotThrow();
    }

    [Fact]
    public void The_current_context_is_null_after_a_run_whose_target_throws()
    {
        // Arrange
        using var scope = new HarnessScope();

        // Act
        Run(() => throw new InvalidOperationException("QA boom"));

        // Assert
        BuildContext.Current.Should().BeNull();
    }

    [Fact]
    public void A_second_run_succeeds_after_a_failing_first_run()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run(() => throw new InvalidOperationException("QA boom"));

        // Act
        var second = Run();

        // Assert
        second.Should().Be(0);
    }

    [Fact]
    public void A_second_run_after_a_failing_first_run_starts_with_an_empty_log()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run(() =>
        {
            Log.Warning("QA-ONE-WARNING");
            throw new InvalidOperationException("QA boom");
        });

        // Act
        Run(() => Log.Information("QA-TWO-SENTINEL"));

        // Assert
        QaBuild.SinkTexts.Should().NotContain(x => x.Contains("QA-ONE"));
        ReadLog().Should().NotContain("QA-ONE-WARNING");
    }

    [Fact]
    public void The_failing_runs_log_file_is_released()
    {
        // Arrange
        using var scope = new HarnessScope();
        Run(() => throw new InvalidOperationException("QA boom"));

        // Act
        var open = () =>
        {
            using var stream = new FileStream(QaBuild.LogPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        };

        // Assert
        open.Should().NotThrow();
    }
}
