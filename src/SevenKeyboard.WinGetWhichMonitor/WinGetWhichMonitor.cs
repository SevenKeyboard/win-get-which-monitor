//==============================================================
// WinGetWhichMonitor — Determine the monitor index for a window
//
// GitHub: https://github.com/SevenKeyboard/win-get-which-monitor
// Author: SevenKeyboard Ltd. (2026)
// License: MIT License
//==============================================================

using System.Runtime.InteropServices;

namespace SevenKeyboard;

public static partial class WinGetWhichMonitor
{
    /// <summary>Returns the first matching one-based monitor index, or zero.</summary>
    public static int Get(nint hwnd, uint flags = 0)
    {
        if (IsWindow(hwnd) == 0)
            return 0;

        nint monitor = MonitorFromWindow(hwnd, flags);
        return monitor == 0 ? 0 : FindIndex(monitor, MonitorExGetUtils.GetInfoList());
    }

    internal static int FindIndex(nint monitor, IReadOnlyList<DisplayMonitorInfo> monitors)
    {
        for (int index = 0; index < monitors.Count; index++)
            if (monitors[index].HMonitor == monitor)
                return index + 1;
        return 0;
    }

    [LibraryImport("user32.dll", EntryPoint = "IsWindow")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int IsWindow(nint hwnd);

    [LibraryImport("user32.dll", EntryPoint = "MonitorFromWindow")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial nint MonitorFromWindow(nint hwnd, uint flags);
}
