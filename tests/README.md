# Build and smoke tests

Run from the `main-cs` directory in PowerShell:

```powershell
$artifacts = Join-Path $PWD ('.artifacts/check-' + [guid]::NewGuid().ToString('N'))
dotnet build tests/WinGetWhichMonitor.Smoke/WinGetWhichMonitor.Smoke.csproj -c Release -p:PlatformTarget=x64 --artifacts-path $artifacts
dotnet "$artifacts/bin/WinGetWhichMonitor.Smoke/release/WinGetWhichMonitor.Smoke.dll"
```

For x86, use a fresh artifacts directory, `-p:PlatformTarget=x86`, and
`C:/Program Files (x86)/dotnet/dotnet.exe` to run the DLL. NativeAOT publishing
uses `-r win-x64` or `-r win-x86` with `-p:PublishAot=true`.

The source project references the sibling
`monitor-ex-get-utils/main-cs/src/SevenKeyboard.MonitorExGetUtils/SevenKeyboard.MonitorExGetUtils.csproj`.
The bundled `build/CheckLibraryVersions.targets` checks for MonitorExGetUtils
**2.x, at least 2.0.0**. That project also needs the sibling
`display-monitor-info-manager/main-cs` checkout (2.x, at least 2.0.0). Keep all
checkouts under a common parent in `<repo>/main-cs`. Override
`MonitorExGetUtilsProjectPath` and, if needed,
`DisplayMonitorInfoManagerProjectPath` for a different layout.

Tests cover first-match indexing, full-width handles, missing/invalid handles,
default and raw flags, and native results for one hidden, inactive test-owned
window. Only that window is moved and destroyed. No input is injected and no
settings or existing application windows are changed.
