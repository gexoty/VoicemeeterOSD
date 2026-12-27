# Troubleshooting and limitations

[Documentation](README.md) · [Installation](installation.md) · [Configuration](configuration.md)

## Setup cannot continue

Use Windows 10 22H2 x64 (build 19045) or Windows 11 x64. Exit OSD through its tray
menu before updating/removing; Setup will not force-close it. If Desktop Runtime
is missing, consent to its verified Microsoft download or install it manually.
Offline, canceled, hash, elevation and runtime-install failures block app file
replacement. Silent mode needs a preinstalled runtime or explicit `/INSTALLRUNTIME=1`.
Follow [installation](installation.md) for reboot and log handling. Portable already
contains the runtime. These requirements describe application compatibility, not
Microsoft's support/security-update policy for the OS.

## Cannot connect to Voicemeeter

Check that Voicemeeter is installed and running. VoicemeeterOSD looks for the
installed x64 Remote API DLL through both Windows registry views, then the standard
VB/Voicemeeter folder under Program Files (x86). Do not download a standalone DLL
from another source or copy a different version into the app folder.

After fixing a missing DLL or an initial Login failure, restart **VoicemeeterOSD**.
These initialization failures are not retried within the same process. For a
temporary mixer shutdown, OSD retries polling after about three seconds while
retaining its existing Login session. The first snapshot after recovery is silent.

The tray’s **Reconnect** action resets availability and the snapshot baseline;
it does not create another Login session. See [architecture](architecture.md) and
[the session audit](api-lifecycle-audit.md) for the lifetime rules.

## Notifications do not appear

- Enable OSD in settings or the tray menu.
- Check that the rule is enabled and its channel exists in your Voicemeeter edition.
  The supplied default rules target Potato.
- Check the target monitors and placement, especially after changing displays.
- Use **Test OSD** to show a synthetic notification without writing mixer state.
- Make an actual change after connection or applying settings: the initial snapshot
  deliberately produces no notification.

Closing settings leaves the tray utility running. Double-click its tray icon to
reopen settings. A second normal instance does not open a second UI. Monitor
settings refresh when the window is reopened; old OSD windows are cleared after
a display topology change, and later events use the current screen list.

## Settings or startup behave unexpectedly

For portable mode, check write access to the application folder. Normal mode uses
per-user LocalApplicationData. Close the app before manually editing JSON and back
it up first. Invalid configuration is copied to `config.json.invalid-<timestamp>`
and defaults are loaded. See [configuration](configuration.md) for storage,
validation, autosave, theme and language behavior.

If startup points to an old folder, follow the relocation steps in
[installation and updates](installation.md). No administrator access is normally needed.

## Gain percentages do not match Windows volume

The indicator visualizes Voicemeeter Gain, not the Windows master-volume control.
Percent, balanced percent and dB are different presentations of the same mixer
parameter. Values above 100% can represent boost. See [Gain models](volume-models.md).

## Diagnostics

Remote API lifecycle logs normally live under:

```text
%LOCALAPPDATA%\VoicemeeterOSD\logs\api-<UTC>-<PID>.jsonl
```

`VMOSD_API_LOG` overrides this path. General dispatcher exceptions are appended to
`error.log` beside the executable; writing there can fail in a read-only folder.
Logs do not have automatic rotation. They can contain local paths and exception
details; remove private information before attaching them to a bug report.
Do not share personal configuration or channel labels without reviewing them.

For a report, include the app version, Windows version, Voicemeeter edition/version,
steps to reproduce and expected/actual behavior. Use the repository’s
[bug report form](https://github.com/gexoty/VoicemeeterOSD/issues/new/choose).
Report sensitive security details using [SECURITY.md](../SECURITY.md).

## Known limitations

- Exclusive-fullscreen games and VR overlays are not supported.
- The Remote API has no atomic snapshot spanning multiple parameters; reads are sequential.
- Keep the number of simultaneous notifications reasonable for the display’s work area.
- Normal operation uses one application instance per Windows session.
- Forced termination, a crash or power loss cannot guarantee Remote API Logout.
- Support for an edition in the channel catalog does not prove equal live testing
  coverage. Real mixer restart testing must be coordinated because it interrupts audio.

There is no audio-stream processing or mixer-parameter writing. Notifications
reflect changes made through your existing Voicemeeter controls. For verification
commands and the distinction between simulated and live tests, see [testing](testing.md).
