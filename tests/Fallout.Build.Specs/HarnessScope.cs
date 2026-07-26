using System;
using FluentAssertions;
using Fallout.Common.IO;
using Fallout.Common.Utilities;
using Serilog;

namespace Fallout.Common.Specs;

/// <summary>
/// Fixes the process-wide inputs a build needs to run under a test host, and restores them on dispose.
/// </summary>
/// <remarks>
/// The constructor also checks the <c>.fallout</c> marker. A local build without it waits for a key press
/// (<c>UpdateNotificationAttribute</c>), so a spec run from a root without the marker would hang.
/// </remarks>
internal sealed class HarnessScope : IDisposable
{
    private readonly ArgumentParser originalArguments = EnvironmentInfo.ArgumentParser;
    private readonly ILogger originalLogger = Log.Logger;

    /// <param name="arguments">The invoked targets <c>Execute</c> should see. Null keeps the current arguments.</param>
    public HarnessScope(string[] arguments = null)
    {
        Constants.GetFalloutDirectory(FalloutBuild.RootDirectory).DirectoryExists().Should().BeTrue(
            "the harness runs a local build, which prompts for input when the root has no .fallout marker");

        if (arguments is not null)
        {
            EnvironmentInfo.ArgumentParser = new ArgumentParser(arguments);
        }
    }

    public void Dispose()
    {
        EnvironmentInfo.ArgumentParser = originalArguments;
        Log.Logger = originalLogger;
    }
}
