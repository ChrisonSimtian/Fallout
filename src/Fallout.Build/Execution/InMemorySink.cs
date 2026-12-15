using System;
using System.Collections.Generic;
using Fallout.Build.Execution;
using Serilog.Core;
using Serilog.Events;

namespace Fallout.Common.Execution;

public class InMemorySink : ILogEventSink, IDisposable
{
    // The fallback is used outside a run. It is shared by the whole process,
    // but no other run exists that its events could leak into.
    private static readonly InMemorySink ambientInstance = new();

    /// <summary>
    /// The sink of the running build, or a shared fallback sink outside a run. The result changes
    /// between runs, so do not cache it across a run boundary. A sink fetched before
    /// <c>BuildManager.Execute</c> starts is the fallback, not the run's sink.
    /// </summary>
    public static InMemorySink Instance => BuildContext.Current?.LogSink ?? ambientInstance;

    private readonly List<LogEvent> logEvents;

    internal InMemorySink()
    {
        logEvents = new List<LogEvent>();
    }

    public IReadOnlyCollection<LogEvent> LogEvents => logEvents.AsReadOnly();

    public void Emit(LogEvent logEvent)
    {
        logEvent.AddOrUpdateProperty(Logging.ExecutingTargetLogEventEnricher.Current);
        logEvents.Add(logEvent);
    }

    /// <summary>
    /// Drops accumulated events. A run's sink is dropped with its <see cref="BuildContext"/>,
    /// so runs do not need this to stay apart. It stays for explicit resets and for <see cref="Dispose"/>.
    /// </summary>
    public void Clear()
    {
        logEvents.Clear();
    }

    public void Dispose()
    {
        Clear();
    }
}
