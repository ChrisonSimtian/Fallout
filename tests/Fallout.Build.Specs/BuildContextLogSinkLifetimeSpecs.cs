using System;
using System.IO;
using System.Linq;
using FluentAssertions;
using Fallout.Build.Execution;
using Fallout.Common.Execution;
using Serilog;
using Serilog.Events;
using Serilog.Parsing;
using Xunit;

namespace Fallout.Common.Specs.Execution;

[Collection(ProcessGlobalStateCollection.Name)]
public class BuildContextLogSinkLifetimeSpecs
{
    private static LogEvent Event(string text, LogEventLevel level = LogEventLevel.Warning)
        => new(DateTimeOffset.UtcNow, level, null, new MessageTemplateParser().Parse(text), []);

    private static string[] RenderedMessages(InMemorySink sink)
        => sink.LogEvents.Select(x => x.RenderMessage()).ToArray();

    private static string CaptureConsole(Action action)
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try { action(); }
        finally { Console.SetOut(original); }
        return writer.ToString();
    }

    // End to end through BuildManager.Execute. Only one Execute per process works:
    // a second one fails to open .fallout/temp/build.log, which the first still holds.

    [Fact]
    public void Execute_of_a_failing_noisy_run_prints_its_events_and_leaves_no_current_context()
    {
        // Arrange
        // Act
        var output = CaptureConsole(() =>
        {
            try { BuildManager.Execute<NoisyBuild>([x => x.Noisy]); } catch (Exception) { }
        });

        // Assert
        output.Should().Contain("qa-warning-one");
        output.Should().Contain("qa-error-one");
        BuildContext.Current.Should().BeNull();
    }

    [Fact]
    public void Disposing_a_context_after_an_exception_inside_its_scope_clears_Current()
    {
        // Arrange
        // Act
        try
        {
            using var run = BuildContext.Activate();
            throw new InvalidOperationException("boom");
        }
        catch (InvalidOperationException)
        {
        }

        // Assert
        BuildContext.Current.Should().BeNull();
    }

    // Nested and superseded contexts

    [Fact]
    public void Disposing_the_inner_context_restores_nothing_but_keeps_the_outer_sink_distinct()
    {
        // Arrange
        using var outer = BuildContext.Activate();
        var outerSink = InMemorySink.Instance;
        outerSink.Emit(Event("outer event"));

        // Act
        var inner = BuildContext.Activate();
        inner.Dispose();

        // Assert
        // Spec does not say whether Current reverts to outer; either way the outer sink must keep its events
        outer.LogSink.Should().BeSameAs(outerSink);
        RenderedMessages(outer.LogSink).Should().Contain("outer event");
    }

    [Fact]
    public void Disposing_a_superseded_outer_context_does_not_affect_the_inner_sink()
    {
        // Arrange
        var outer = BuildContext.Activate();
        using var inner = BuildContext.Activate();
        InMemorySink.Instance.Emit(Event("inner event"));

        // Act
        outer.Dispose();

        // Assert
        BuildContext.Current.Should().BeSameAs(inner);
        RenderedMessages(InMemorySink.Instance).Should().Contain("inner event");
    }

    // Public contract of InMemorySink.Instance

    [Fact]
    public void Instance_fetched_before_a_run_is_not_the_runs_sink()
    {
        // Arrange
        var before = InMemorySink.Instance;

        // Act
        using var run = BuildContext.Activate();

        // Assert
        InMemorySink.Instance.Should().NotBeSameAs(before);
    }

    [Fact]
    public void Instance_fetched_during_a_run_is_not_the_fallback_after_the_run()
    {
        // Arrange
        InMemorySink during;
        using (BuildContext.Activate())
            during = InMemorySink.Instance;

        // Act
        var after = InMemorySink.Instance;

        // Assert
        after.Should().NotBeSameAs(during);
    }

    [Fact]
    public void Instance_is_a_public_static_property_on_a_public_type()
    {
        // Arrange
        var type = typeof(InMemorySink);

        // Act
        var property = type.GetProperty("Instance");

        // Assert
        type.IsPublic.Should().BeTrue();
        property.Should().NotBeNull();
        property!.GetMethod!.IsPublic.Should().BeTrue();
        property.GetMethod.IsStatic.Should().BeTrue();
    }

    [Fact]
    public void Sink_constructor_is_not_public()
    {
        // Arrange
        var type = typeof(InMemorySink);

        // Act
        var publicCtors = type.GetConstructors();

        // Assert
        publicCtors.Should().BeEmpty();
    }

    [Fact]
    public void Obsolete_nested_sink_still_resolves_to_the_run_sink()
    {
        // Arrange
        using var context = BuildContext.Activate();

        // Act
#pragma warning disable FALLOUTOBS002 // deliberate use of the obsolete shim
        var viaShim = Logging.InMemorySink.Instance;
#pragma warning restore FALLOUTOBS002

        // Assert
        viaShim.Should().BeSameAs(context.LogSink);
    }

    // Test builds

    private class NoisyBuild : FalloutBuild
    {
        public Target Noisy => _ => _.Executes(() =>
        {
            Log.Warning("qa-warning-one");
            Log.Error("qa-error-one");
            throw new InvalidOperationException("qa boom");
        });
    }
}
