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
public class QaDerivedReentrancySpecs : IDisposable
{
    private readonly ILogger originalLogger = Log.Logger;

    public void Dispose() => Log.Logger = originalLogger;

    private class QaBuild : FalloutBuild
    {
        public static Action OnRun = () => { };
        public Target Work => _ => _.Executes(() => OnRun());
    }

    private static string _logPath;
    private static List<string> _sinkTexts = [];
    private static BuildContext _contextInRun;

    private static int Run(Action body = null)
    {
        QaBuild.OnRun = () =>
        {
            _logPath = Path.Combine(FalloutBuild.RootDirectory, ".fallout", "temp", "build.log");
            _contextInRun = BuildContext.Current;
            body?.Invoke();
            _sinkTexts = Logging.InMemorySink.Instance.LogEvents.Select(x => x.RenderMessage()).ToList();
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
        using var stream = new FileStream(_logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [Fact]
    public void A_second_run_succeeds_when_the_first_logged_no_warning()
    {
        // Arrange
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
        Run();

        // Act
        var open = () =>
        {
            using var stream = new FileStream(_logPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        };

        // Assert
        open.Should().NotThrow();
    }

    [Fact]
    public void The_current_context_is_null_after_a_run_whose_target_throws()
    {
        // Act
        Run(() => throw new InvalidOperationException("QA boom"));

        // Assert
        BuildContext.Current.Should().BeNull();
    }

    [Fact]
    public void A_second_run_succeeds_after_a_failing_first_run()
    {
        // Arrange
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
        Run(() =>
        {
            Log.Warning("QA-ONE-WARNING");
            throw new InvalidOperationException("QA boom");
        });

        // Act
        Run(() => Log.Information("QA-TWO-SENTINEL"));

        // Assert
        _sinkTexts.Should().NotContain(x => x.Contains("QA-ONE"));
        ReadLog().Should().NotContain("QA-ONE-WARNING");
    }

    [Fact]
    public void The_failing_runs_log_file_is_released()
    {
        // Arrange
        Run(() => throw new InvalidOperationException("QA boom"));

        // Act
        var open = () =>
        {
            using var stream = new FileStream(_logPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        };

        // Assert
        open.Should().NotThrow();
    }
}
