using System;
using System.Collections.Generic;
using System.Threading;
using Fallout.Common.Execution;
using Fallout.Common.Tooling;
using Fallout.Common.Utilities.Collections;
using Fallout.Common.ValueInjection;

namespace Fallout.Build.Execution;

/// <summary>
/// Holds the state of one build run. <see cref="BuildManager.Execute{T}"/> creates it with
/// <see cref="Activate"/> and disposes it when the run ends.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Current"/> is stored in an <see cref="AsyncLocal{T}"/>, so concurrent runs each see their own context.
/// The context owns the cancellation handlers, the event subscriptions, the <see cref="ParameterService"/>
/// and the in-memory log sink.
/// Serilog's <c>Log.Logger</c> is still process-wide, so two runs at the same time can send events
/// to each other's sink. The sink itself is not shared.
/// </para>
/// <para>
/// On dispose, the context also resets some process-wide state: the value-injection cache
/// and the NuGet and npm tool path resolvers. That state is shared, so concurrent runs in one process can still
/// affect each other through it.
/// </para>
/// <para>
/// Part of the engine de-statification plan, which moves the logging scope and the tool-path config onto this context too.
/// See <c>docs/engine-de-statification.md</c>.
/// </para>
/// <para>
/// Internal until the SDK has a public contract (see <see href="https://github.com/Fallout-build/Fallout/issues/307">#307</see>).
/// </para>
/// </remarks>
internal sealed class BuildContext : IDisposable
{
    private static readonly AsyncLocal<BuildContext> currentInstance = new();

    /// <summary>The context for the current build run, or <c>null</c> outside a run.</summary>
    public static BuildContext Current => currentInstance.Value;

    private readonly LinkedList<Action> cancellationHandlers = new();
    private readonly ConsoleCancelEventHandler onCancelKeyPress;
    private readonly EventHandler onToolOptionsCreated;

    /// <summary>
    /// The parameter service for this run. <see cref="ParameterService.Instance"/> returns it while this context
    /// is <see cref="Current"/>. It is discarded with the context, so the next run starts with no arguments
    /// from files or from the commit message.
    /// </summary>
    public ParameterService Parameters { get; } = ParameterService.CreateDefault();

    /// <summary>
    /// The in-memory log sink for this run. <c>Logging.ConfigureInMemory</c> connects Serilog to it when the run starts.
    /// The build summary reads it back when the run ends. It is dropped with the context,
    /// so a run's warnings and errors do not show up again in the next build.
    /// </summary>
    public InMemorySink LogSink { get; } = new();

    private BuildContext()
    {
        onCancelKeyPress = (_, _) => RunCancellationHandlers();
        onToolOptionsCreated = (options, _) => VerbosityMapping.Apply((ToolOptions)options);
        Console.CancelKeyPress += onCancelKeyPress;
        ToolOptions.Created += onToolOptionsCreated;
    }

    /// <summary>Creates the ambient context for a build run and installs it as <see cref="Current"/>.</summary>
    public static BuildContext Activate() => currentInstance.Value = new BuildContext();

    /// <summary>
    /// Runs the cancellation handlers with this context as <see cref="Current"/>. <c>Console.CancelKeyPress</c>
    /// fires on a thread that does not carry the run's <see cref="AsyncLocal{T}"/>, and the handlers
    /// (for example the build summary) read run state such as <see cref="LogSink"/> through it.
    /// </summary>
    internal void RunCancellationHandlers()
    {
        currentInstance.Value = this;
        cancellationHandlers.ForEach(x => x());
    }

    /// <summary>
    /// Adds a handler that runs when the build is cancelled (Ctrl+C). The newest handler runs first.
    /// See <see cref="RunCancellationHandlers"/>.
    /// </summary>
    public void RegisterCancellationHandler(Action handler) => cancellationHandlers.AddFirst(handler);

    /// <summary>Removes a handler that was added with <see cref="RegisterCancellationHandler"/>.</summary>
    public void UnregisterCancellationHandler(Action handler) => cancellationHandlers.Remove(handler);

    public void Dispose()
    {
        // These subscriptions belong to this instance, so removing them never affects another context.
        // The per-run services (Parameters, LogSink) are dropped with the context, so they need no reset.
        Console.CancelKeyPress -= onCancelKeyPress;
        ToolOptions.Created -= onToolOptionsCreated;

        // The rest is process-wide state. Only the current context may reset it, so a context that was
        // replaced and is disposed late does not clear the state of the newer run.
        if (!ReferenceEquals(currentInstance.Value, this))
        {
            return;
        }

        ValueInjectionUtility.ClearCache();
        NuGetToolPathResolver.Reset();
        NpmToolPathResolver.Reset();

        currentInstance.Value = null;
    }
}
