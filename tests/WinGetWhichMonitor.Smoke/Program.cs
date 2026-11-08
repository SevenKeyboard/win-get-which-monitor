using System.ComponentModel;
using System.Runtime.InteropServices;
using SevenKeyboard;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

internal static partial class Program
{
    private static int checks;

    private static int Main()
    {
        try
        {
            CheckMapping();
            CheckNative();
            Console.WriteLine($"PASS: {checks} checks, {RuntimeInformation.ProcessArchitecture}.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void CheckMapping()
    {
        nint first = 11;
        nint second = (nint)(IntPtr.Size == 8 ? 0x1234567800000021L : 33L);
        DisplayMonitorInfo[] monitors =
        [
            new(first, 0, "first", default, default),
            new(second, 0, "second", default, default),
            new(second, 0, "duplicate", default, default)
        ];
        Check(WinGetWhichMonitor.FindIndex(first, monitors) == 1, "Index is one-based.");
        Check(WinGetWhichMonitor.FindIndex(second, monitors) == 2, "First matching entry wins.");
        Check(WinGetWhichMonitor.FindIndex(99, monitors) == 0, "Missing monitor returns zero.");
        Check(WinGetWhichMonitor.FindIndex(first, []) == 0, "Empty snapshot returns zero.");
        if (IntPtr.Size == 8)
            Check(WinGetWhichMonitor.FindIndex(33, monitors) == 0, "Handle comparison retains upper bits.");
    }

    private static void CheckNative()
    {
        CheckInvalid(0);
        CheckInvalid(-1);
        nint originalContext = GetThreadDpiAwarenessContext();
        DisplayMonitorInfo[] monitors = MonitorExGetUtils.GetInfoList().ToArray();
        Check(monitors.Length != 0, "Native monitor snapshot is nonempty.");
        MonitorRectangle area = monitors[0].Monitor;
        int x = checked(area.Left + (area.Right - area.Left) / 2);
        int y = checked(area.Top + (area.Bottom - area.Top) / 2);
        // Hidden WS_POPUP with WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW.
        nint window = CreateWindowExW(0x08000080, "STATIC", "WinGetWhichMonitor smoke", 0x80000000,
            x, y, 16, 16, 0, 0, 0, 0);
        if (window == 0)
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        try
        {
            Check(IsWindowVisible(window) == 0, "Owned window is hidden.");
            Check(GetActiveWindow() != window && GetFocus() != window, "Owned window is inactive and unfocused.");
            Check(WinGetWhichMonitor.Get(window) > 0, "Hidden owned window resolves to a monitor.");
            CheckFlags(window, monitors);

            int outsideX = checked(monitors.Max(info => info.Monitor.Right) + 4096);
            int outsideY = checked(monitors.Max(info => info.Monitor.Bottom) + 4096);
            // SWP_NOZORDER | SWP_NOACTIVATE | SWP_NOOWNERZORDER; only this fixture moves.
            if (SetWindowPos(window, 0, outsideX, outsideY, 16, 16, 0x0214) == 0)
                throw new Win32Exception(Marshal.GetLastPInvokeError());
            Check(MonitorFromWindow(window, 0) == 0, "Fixture lies outside every monitor.");
            Check(WinGetWhichMonitor.Get(window) == 0, "Omitted flags use MONITOR_DEFAULTTONULL.");
            Check(WinGetWhichMonitor.Get(window, 1) > 0, "Primary fallback accepts a valid offscreen window.");
            Check(WinGetWhichMonitor.Get(window, 2) > 0, "Nearest fallback accepts a valid offscreen window.");
            CheckFlags(window, monitors);
            Check(GetThreadDpiAwarenessContext() == originalContext, "Caller DPI context is unchanged.");
        }
        finally
        {
            if (DestroyWindow(window) == 0)
                throw new Win32Exception(Marshal.GetLastPInvokeError());
        }
        CheckInvalid(window);
    }

    private static void CheckFlags(nint window, DisplayMonitorInfo[] monitors)
    {
        foreach (uint flags in new uint[] { 0, 1, 2, 0x80000000, uint.MaxValue })
        {
            nint native = MonitorFromWindow(window, flags);
            int expected = native == 0 ? 0 : Array.FindIndex(monitors, info => info.HMonitor == native) + 1;
            Check(WinGetWhichMonitor.Get(window, flags) == expected, $"Native result agrees for raw flags 0x{flags:X8}.");
        }
    }

    private static void CheckInvalid(nint window)
    {
        Check(WinGetWhichMonitor.Get(window) == 0, "Invalid HWND with default flags returns zero.");
        foreach (uint flags in new uint[] { 1, 2, uint.MaxValue })
            Check(WinGetWhichMonitor.Get(window, flags) == 0, "Fallback flags cannot resolve an invalid HWND.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
        checks++;
    }

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    private static partial nint CreateWindowExW(uint extendedStyle, string className, string title, uint style,
        int x, int y, int width, int height, nint parent, nint menu, nint instance, nint parameter);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
    private static partial int SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "DestroyWindow", SetLastError = true)]
    private static partial int DestroyWindow(nint window);

    [LibraryImport("user32.dll", EntryPoint = "IsWindowVisible")]
    private static partial int IsWindowVisible(nint window);

    [LibraryImport("user32.dll", EntryPoint = "GetActiveWindow")]
    private static partial nint GetActiveWindow();

    [LibraryImport("user32.dll", EntryPoint = "GetFocus")]
    private static partial nint GetFocus();

    [LibraryImport("user32.dll", EntryPoint = "MonitorFromWindow")]
    private static partial nint MonitorFromWindow(nint window, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "GetThreadDpiAwarenessContext")]
    private static partial nint GetThreadDpiAwarenessContext();
}
