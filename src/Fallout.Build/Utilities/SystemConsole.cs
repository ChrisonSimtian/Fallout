using System;
using System.Drawing;
using System.IO;
using Fallout.Common;

namespace Fallout.Build.Utilities;

public class SystemConsole : IConsole
{
    /// <summary>
    /// The width that is used when there is no console to measure.
    /// </summary>
    internal const int DefaultBufferWidth = 90;

    /// <summary>
    /// The usable width of the console, or 90 when the output is redirected or there is no console.
    /// </summary>
    public int BufferWidth => GetBufferWidth(Console.IsOutputRedirected, EnvironmentInfo.IsWin, () => Console.BufferWidth);

    public int CursorLeft
    {
        get => Console.CursorLeft;
        set => Console.CursorLeft = value;
    }

    public int CursorTop
    {
        get => Console.CursorTop;
        set => Console.CursorTop = value;
    }

    public void Write(string value, Color? color = null)
    {
        Console.Write(value);
    }

    public void WriteLine()
    {
        Console.WriteLine();
    }

    public void WriteLine(string value, Color? color = null)
    {
        Console.WriteLine(value);
    }

    public ConsoleKeyInfo ReadKey(bool intercept) => Console.ReadKey(intercept);

    /// <summary>
    /// Returns <see cref="DefaultBufferWidth"/> when the output is redirected, or when
    /// <paramref name="readBufferWidth"/> fails or returns no usable width.
    /// </summary>
    internal static int GetBufferWidth(bool isOutputRedirected, bool isWindows, Func<int> readBufferWidth)
    {
        if (isOutputRedirected)
        {
            return DefaultBufferWidth;
        }

        try
        {
            int width = isWindows ? readBufferWidth() - 1 : readBufferWidth();
            return width > 0 ? width : DefaultBufferWidth;
        }
        catch (IOException)
        {
            // Windows throws when the process has no console, for example in the output pane of an IDE.
            return DefaultBufferWidth;
        }
    }
}
