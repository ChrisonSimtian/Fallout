using System;
using System.IO;
using Fallout.Build.Utilities;
using FluentAssertions;
using Xunit;

namespace Fallout.Common.Specs;

public class SystemConsoleSpecs
{
    [Fact]
    public void Redirected_output_uses_the_default_width_without_reading_the_console()
    {
        // Act
        var width = SystemConsole.GetBufferWidth(
            isOutputRedirected: true,
            isWindows: true,
            () => throw new InvalidOperationException("The console must not be read."));

        // Assert
        width.Should().Be(SystemConsole.DefaultBufferWidth);
    }

    [Fact]
    public void A_missing_console_uses_the_default_width()
    {
        // Act
        var width = SystemConsole.GetBufferWidth(
            isOutputRedirected: false,
            isWindows: true,
            () => throw new IOException("The handle is invalid."));

        // Assert
        width.Should().Be(SystemConsole.DefaultBufferWidth);
    }

    [Fact]
    public void A_console_without_a_width_uses_the_default_width()
    {
        // Act
        var width = SystemConsole.GetBufferWidth(isOutputRedirected: false, isWindows: false, () => 0);

        // Assert
        width.Should().Be(SystemConsole.DefaultBufferWidth);
    }

    [Theory]
    [InlineData(true, 119)]
    [InlineData(false, 120)]
    public void The_last_column_is_left_free_on_windows_only(bool isWindows, int expected)
    {
        // Act
        var width = SystemConsole.GetBufferWidth(isOutputRedirected: false, isWindows, () => 120);

        // Assert
        width.Should().Be(expected);
    }
}
