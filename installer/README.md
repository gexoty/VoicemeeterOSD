# Inno Setup installer

The single source is `VoicemeeterOSD.iss`, compiled by the root [build.ps1](../build.ps1).
Use [build-and-release.md](../docs/build-and-release.md) for local and CI commands.
Do not compile it with guessed runtime URLs or omit verification defines.

## Contract

- Inno Setup 6.4+ in the 6.x series; the automatic bootstrap pins **6.7.4**.
- Native x64 only, `MinVersion=10.0.19045`: Windows 10 22H2 or Windows 11.
- Per-user app installation, stable AppId, English/Russian, existing application icon.
- Start menu shortcut, optional desktop shortcut and optional launch after install.
- Installer payload is framework-dependent, with **no portable.flag and no .NET runtime**.
- Settings remain outside the installed file set and survive updates/removal.

The build passes `AppVersion`, `NumericVersion`, `PublishDir`, `OutputDir`,
`DesktopRuntimeUrl`, `DesktopRuntimeSHA256` and `MinimumRuntimePatch` as ISCC defines.
Full SemVer is used for text fields and filenames; four numeric components are used
for PE version fields. Inno pads its version string fields; verification trims only
trailing padding while also checking the actual numeric fields.

## Desktop Runtime detection and download

The published runtimeconfig is checked for **LatestPatch** and two 10.0.x framework
requirements (Microsoft.NETCore.App and Microsoft.WindowsDesktop.App). Setup checks
real shared framework directories and component files under the x64 registered .NET
installation or standard 64-bit Program Files location, respecting DOTNET_ROOT_X64 /
DOTNET_ROOT overrides. It verifies a 64-bit dotnet host, rejects x86-only installations
and checks stable 10.0.x patch directories at or above the application's minimum.
It does not accept a generic SDK entry as proof of Desktop Runtime presence.

`tools/Get-DesktopRuntime.ps1` resolves the latest stable Desktop Runtime x64 from
[Microsoft release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json).
It downloads the exact HTTPS URL, checks the official **SHA-512**, verifies a valid
**Microsoft Authenticode** signature and derives **SHA-256**. The build fixes that URL
and SHA-256 inside Setup. End-user downloading uses Inno's native download page with
required SHA-256 verification before execution. Thus the executed bytes must match
the Microsoft-signed binary verified at build time. TLS verification remains enabled;
no third-party downloader or embedded runtime is used. A hash mismatch fails closed.

Interactive missing-runtime installation asks permission; download progress supports
cancellation. Only the downloaded Microsoft installer is elevated, with
`/install /quiet /norestart`. Exit 0 succeeds; 3010/1641 request a reboot. Runtime
presence is checked again before application files are installed, and post-install
launch is suppressed when a reboot is needed. Network, hash, cancellation, UAC and
installer errors block replacement of the application files and provide a manual
Microsoft download URL. A runtime installer that has already started can have changed
the shared runtime even if the later application installation is canceled.

Silent mode never downloads a missing dependency without explicit
`/INSTALLRUNTIME=1`. For unattended deployments, preinstall Desktop Runtime using
administrator-managed deployment, then run Setup silently. UAC cannot be bypassed.
Use standard `/NORESTART /RESTARTEXITCODE=3010` when the caller must handle reboots.

## Application lifetime, updates and removal

`AppMutex=Local\VoicemeeterOSD.Singleton` checks the same mutex used by the app.
The installer/uninstaller asks users to exit through the tray before proceeding;
silent installation fails if the instance remains active. A second check before
file replacement covers a new instance started during setup. `CloseApplications=no`
and `RestartApplications=no` prevent forced/automatic closing and restarting.
This deliberately favors a user-triggered clean Logout over sending an ambiguous
window-close message to a tray app. Voicemeeter itself is never stopped or restarted.

The stable AppId enables updates into the same per-user location. Ignoreversion
allows prerelease builds with the same numeric core to replace application files.
The uninstaller removes installed files and its shortcuts, conditionally removes
only the HKCU startup value targeting that installed EXE, and leaves configuration,
Voicemeeter, .NET and startup entries targeting other copies untouched.

An application deliberately launched during the small final replacement window is
not a fully atomic scenario; do not start OSD while Setup runs. Cross-session
installation/management of another user's app instance is not supported.

## Validation limits

See [the current verification report](../docs/cicd-validation.md). Compilation and
metadata checks do not replace clean-VM installation/update/uninstall tests. Never
remove the primary machine's runtime or modify its existing app setup to simulate
missing-dependency scenarios.
