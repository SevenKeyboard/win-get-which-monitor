# WinGetWhichMonitor

Finds a window's one-based monitor index. Version **2.0.0**, namespace
`SevenKeyboard`, targeting `net10.0-windows`.

```csharp
using SevenKeyboard;

int monitor = WinGetWhichMonitor.Get(hwnd);
int nearest = WinGetWhichMonitor.Get(hwnd, 2); // MONITOR_DEFAULTTONEAREST
```

`Get(nint hwnd, uint flags = 0)` returns the first matching index in
`MonitorExGetUtils.GetInfoList()`, or zero for an invalid HWND, missing native
monitor, or unmatched snapshot entry. Hidden windows are accepted; invalid
HWNDs return zero even with fallback flags. Dependency exceptions propagate.

Flags pass unchanged to `MonitorFromWindow`: `0` means no fallback, `1` primary,
and `2` nearest. Other numeric bit patterns also pass through. The helper does
not force a monitor refresh or change DPI awareness.

Version 2.0.0 accepts HWNDs only, replacing AHK title/text searches, last-found
window behavior and symbolic flag strings. Original lookup ordering is retained.

Requires external **MonitorExGetUtils 2.x, minimum 2.0.0**, checked by the sibling
`library-build` targets. See [build and smoke-test instructions](tests/README.md).

Source: `main-ahkv1.1/winGetWhichMonitor.ahk` version 1.0.1.
Author: SevenKeyboard Ltd. (2026). License: MIT License.
