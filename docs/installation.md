# Installation and updates

[Documentation](README.md) · [English overview](../README.md) · [Обзор на русском](../README.ru.md)

## Requirements

Use **Windows 10 22H2 x64 (build 19045) or Windows 11 x64**. ARM64 and x86 editions
are not targeted. This is an application compatibility requirement, not a statement
that a Windows edition still receives Microsoft support or security updates.
See [Windows compatibility](windows-compatibility.md) for audit and testing limits.

Install and start Voicemeeter Standard, Banana or Potato separately under its own
license. No Voicemeeter DLL or installer is bundled or installed automatically.
The default rules target Potato; select available channels for your edition.

## Choose Setup or Portable

Downloads will appear in [GitHub Releases](https://github.com/gexoty/VoicemeeterOSD/releases)
after publication. Only these two application packages and their checksum file are released:

| Package | Runtime | Settings |
| --- | --- | --- |
| `VoicemeeterOSD-{VERSION}-win-x64-setup.exe` | Requires .NET 10 Desktop Runtime x64; offers a verified Microsoft download when absent | Per-user configuration |
| `VoicemeeterOSD-{VERSION}-win-x64-portable.zip` | Included; no runtime installation | Beside the executable |

### Setup

Run the installer. It installs for the current user under
`%LOCALAPPDATA%\Programs\VoicemeeterOSD` by default without requiring administrator
rights for the app. It creates a Start menu shortcut, offers a desktop shortcut
and offers to launch the app after installation. English and Russian are available.

If a compatible Desktop Runtime is already present, no dependency is downloaded.
Otherwise Setup asks before downloading the exact Microsoft installer fixed at
build time. The separate runtime installation can require UAC administrator consent.
The app itself remains a per-user installation. Declining, canceling, losing the
connection, failing verification, refusing elevation or receiving a runtime-install
error blocks app file replacement and shows a manual-install link. No TLS or
signature check is disabled. See [installer internals](../installer/README.md).

For offline use, install **.NET 10 Desktop Runtime x64** separately from the
[official Microsoft page](https://dotnet.microsoft.com/download/dotnet/10.0), then
rerun Setup. A base .NET Runtime, ASP.NET Runtime, x86 Desktop Runtime or an SDK name
alone does not satisfy the check. The actual x64 Desktop and base framework files
must be available with the application's `LatestPatch` roll-forward policy (10.0.x).
If a reboot is requested, complete it before launching. The post-install launch
option is suppressed when dependency installation requests a restart.

### Portable

Extract the complete ZIP into a writable folder and run `VoicemeeterOSD.exe`.
Keep `portable.flag` and all runtime/resource/license files together. No app or
runtime installation is needed; settings are stored beside the executable.

## First launch

Double-click the system tray icon for settings. Closing settings leaves the app
running; use **Exit** in the tray menu to quit. A second normal instance exits;
return to the existing instance through the tray icon. Choose rules, appearance
and monitors as described in [configuration](configuration.md).

Enable **Start with Windows** only after choosing a permanent executable location.
**Start minimized** keeps the settings window closed at launch.

## Verify downloads

Download `SHA256SUMS.txt` from the same release. For example:

```powershell
Get-FileHash ./VoicemeeterOSD-0.1.0-win-x64-setup.exe -Algorithm SHA256
Get-FileHash ./VoicemeeterOSD-0.1.0-win-x64-portable.zip -Algorithm SHA256
```

Compare the complete hashes with the corresponding filenames; letter case does not
matter. On a mismatch, do not run the files and download again from the intended
repository. Checksums detect corruption but do not independently authenticate the
publisher. Application/Setup binaries are currently unsigned; SmartScreen can show
a reputation warning. Review the source and checksums before deciding to proceed.

## Updates and removal

Before Setup updates or uninstalls, exit VoicemeeterOSD through its tray menu. The
installer checks the application's mutex and refuses to replace/remove files while
a normal instance is running. It never force-terminates OSD, stops Voicemeeter or
restarts the mixer. This preserves normal Remote API Logout.

Run a newer Setup over the existing installation. A stable AppId preserves the
installation identity and directory, and per-user settings are retained. The
uninstaller removes installed files and installer-created shortcuts. It removes
the app's HKCU startup entry only if that entry points to this installation's EXE;
it preserves settings, .NET Runtime and Voicemeeter.

For a portable update, exit OSD, back up `config.json`, extract the new package into
a clean folder and copy the configuration there. Do not mix old and new runtime
files. If the executable moves, disable startup through the old copy before retiring
it and enable startup through the new copy. Normal and portable modes use different
settings paths and do not automatically migrate configuration between them.
See [configuration](configuration.md) before switching modes.

## Silent installation

With Desktop Runtime already installed and OSD closed:

```powershell
./VoicemeeterOSD-0.1.0-win-x64-setup.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /RESTARTEXITCODE=3010
```

Missing Runtime causes a clear failure unless `/INSTALLRUNTIME=1` is explicitly
provided. That option permits the verified download and separate elevation request;
fully unattended deployment should preinstall Desktop Runtime using its administrator
management tools. Check the process exit code and installer log. Standard Inno
`/LOG`, `/DIR`, `/LANG` and uninstall silent parameters remain available. No app
launch is performed in silent mode.

[Build the installer](build-and-release.md) · [Troubleshooting](troubleshooting.md)
