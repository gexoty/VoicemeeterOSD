# Architecture

This describes the supplied implementation, not a proposed redesign. The application
is a Windows x64 WPF executable with Windows Forms used for the tray and screen list.
No external NuGet libraries are required.

## Lifetime and Remote API

`App` owns a named session-local mutex, tray, one dispatcher timer (40 ms by default),
settings window, `OsdManager` and one `Remote`. All polling is synchronous on the UI
dispatcher. `RemoteNative` dynamically loads `VoicemeeterRemote64.dll` from the
installed Voicemeeter directory, discovered through both registry views with a
Program Files fallback. Only Login, Logout, IsParametersDirty, GetParameterFloat,
GetParameterStringA and edition/version getters are bound; no setters or restart
commands are loaded. Windows 32-bit long is marshalled as C# int; calls use StdCall.
Labels use an ANSI byte buffer, so representation depends on the system code page.

One Login succeeds for the lifetime of the normal app process. Return 0 and 1 both
establish ownership; 1 means the server is absent. A negative Dirty result marks
the server unavailable and schedules a poll after three seconds. It never disposes
the client or logs in again. Reconnect in the tray and resume from sleep reset the
baseline and availability state, retaining the session. On server recovery,
metadata is refreshed and the first snapshot is silent. DLL/initial Login failures
stop initialization retries until the OSD process is restarted.

A lock serializes native operations and disposal. Shutdown stops the timer and
releases the owned session once, then unloads the DLL. Session-ending and normal
exit cleanup are idempotent. Cleanup waits for active calls; constructor failures
also release resources. A native lease prevents concurrent native clients in one
process. Forced termination or an OS crash cannot guarantee cleanup. The lifecycle
matches the [official API documentation](https://download.vb-audio.com/Download_CABLE/VoicemeeterRemoteAPI.pdf),
page 7. Restarting Voicemeeter must retain this same Login session.

## Change detection and OSD

`StateTracker` reads enabled rules after Dirty indicates an update or a fresh
baseline is required. Numeric changes use a 0.01 tolerance; label differences also
produce notifications. Initial baselines produce no notifications. Failed numeric
reads are skipped; a failed label getter currently produces an empty label. Reads
are sequential, not an atomic mixer snapshot. Standard/Banana/Potato channel
catalogs select edition-appropriate parameters; default rules target Potato.

`OsdManager` selects monitors, groups by parameter and screen, updates existing
windows, and schedules expiration and fades. Display topology changes clear old
windows; later notifications use the current screen list. Positions use monitor
work areas and physical pixel margins, including negative screen coordinates.
Windows use NOACTIVATE, TOOLWINDOW and TRANSPARENT styles to avoid taking focus or
mouse input. WPF templates and `OsdView` render Gain, Mute and Label with configurable
styles, device geometry, Windows glyphs, colors and Gain models.

## Settings, UI and resources

`ConfigurationManager` loads JSON from per-user LocalApplicationData or the EXE
folder when `portable.flag` exists. It validates ranges and migrates legacy visual
settings. Saving writes a temporary file then replaces the target. Invalid input is
backed up and defaults are loaded. UI controls use the existing autosave handlers
and explicit save paths; appearance previews can update live presentation.
`App.Apply` saves, resets the baseline, clears OSD and updates the current-user
startup registry entry according to the user's choice. No application settings are
changed by build or packaging scripts.

`OnExit` unsubscribes system events, clears windows, disposes tray and icon resources,
and releases the mutex and Remote API client. There are no background API workers,
network calls, telemetry or audio-processing paths.

## Errors and diagnostics

Initialization errors are shown in connection status. Polling exceptions are logged
and lead to an availability reset. API lifecycle diagnostics use JSONL under
LocalApplicationData unless `VMOSD_API_LOG` overrides the path. Logging failures are
suppressed to preserve cleanup; general dispatcher exceptions are appended to
`error.log` next to the executable. That file can fail to be written in a read-only
installation. Logs may contain DLL paths and exception details; sanitize before
sharing. There is no log rotation. Existing tests cover session balance and fake
server disconnect/recovery; see [testing](testing.md) for runtime limitations.


## Platform and build metadata

Supported application systems are Windows 10 22H2 x64 (build 19045) and Windows 11
x64. The TFM and SupportedOSPlatformVersion use the Windows 10 SDK API baseline
10.0.19041.0; startup and Setup enforce the product minimum 19045. The project does
not require WinRT projections, so implicit Windows SDK framework references are
disabled, preserving the existing WPF/WinForms dependency set. The compatibility
manifest declares the Windows 10/11 supportedOS GUID, PerMonitorV2 and long paths.
No Windows 11-only UI or native API is introduced; see [the audit](windows-compatibility.md).

`BuildInformation` reads AssemblyInformationalVersion for About. Shared version
properties default to 0.0.0-dev; release builds receive all version fields from the
validated Git tag via MSBuild. `LatestPatch` restricts framework-dependent runtime
resolution to the required 10.0.x line. OSD presentation and Remote API lifetime are
unchanged. See [CI/CD](build-and-release.md).
