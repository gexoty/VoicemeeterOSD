# Windows 10 and Windows 11 compatibility

[Documentation](README.md) · [Installation](installation.md) · [Validation](cicd-validation.md)

## Target systems

- **Windows 10 22H2, x64, build 19045**.
- **Windows 11, x64**.

ARM64 and x86 editions are outside this target. Compatibility of the application
is distinct from Microsoft's lifecycle, support eligibility and security updates
for the OS or .NET. No claim is made that an OS edition remains vendor-supported
merely because this application targets it.

## Source audit

The supplied native imports are `GetCursorPos`, `GetForegroundWindow`, `GetWindowRect`,
`GetWindowLongPtrW`, `SetWindowLongPtrW`, `SetWindowPos` and `EnumDisplayDevices` from
User32. They are available on Windows 10. NativeLibrary loads the separately installed
Voicemeeter x64 DLL; the mixer API is not a Windows 11-only API. WPF window rendering,
WinForms NotifyIcon/Screen and Microsoft.Win32 registry/system events are used.
There are no Windows 11-specific DWM backdrop, Mica, rounded-corner or composition
attribute calls, so no additional UI fallback is required.

Light/dark/system appearance uses the AppsUseLightTheme registry setting, with an
existing light-palette fallback when the setting is unavailable. Fonts are Segoe UI
and Segoe MDL2 Assets available on Windows 10; font files are not redistributed.
PerMonitorV2 dates from Windows 10 version 1703, below the product minimum, and
longPathAware is also supported by the target Windows 10 release. No design change
was made to accommodate the broader OS target.

## Project and installer configuration

`TargetFramework=net10.0-windows10.0.19041.0` and
`SupportedOSPlatformVersion=10.0.19041.0` select a real Windows 10 API/SDK baseline.
19041 is an SDK contract version, not a claim that older Windows releases are a
supported product target. Startup checks `IsWindowsVersionAtLeast(10, 0, 19045)`
and Setup sets **MinVersion=10.0.19045**. This explicitly enforces 22H2 for the app
and installer. No Windows 11-specific target API baseline is selected.

Unused implicit Windows SDK/WinRT framework references are disabled because this
WPF app calls Win32 APIs and does not consume Windows Runtime projections. This
avoids adding unrelated libraries merely to express a Windows 10 target. App builds
remain x64; Setup permits only native x64 OS installations. The manifest declares
`processorArchitecture=amd64`, the Windows 10/11 compatibility GUID, `asInvoker`,
PerMonitorV2 and long-path awareness. The manifest identity version is a stable
side-by-side identity, not the user-facing product version; PE/About version fields
are generated from release metadata.

## Verification boundaries

Local host: **Windows 11, build 22621**, x64. Release x64 and prerelease builds,
installer compilation, metadata and Portable smoke checks are described in the
[current report](cicd-validation.md). **No Windows 10 machine/VM was available for
runtime testing.** Static API review and a Windows 10 TFM do not substitute for it.

Installer installation/update/uninstall and dependency failure paths require isolated
Windows machines; no existing primary-machine installation or runtime was modified.
Do not treat compiling Setup on Windows 11 as installation testing on either OS.

Sources: [Microsoft DPI contexts](https://learn.microsoft.com/en-us/windows/win32/hidpi/dpi-awareness-context),
[application manifests](https://learn.microsoft.com/en-us/windows/win32/sbscs/application-manifests),
[.NET on Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows),
[Inno MinVersion](https://jrsoftware.org/ishelp/topic_setup_minversion.htm).
