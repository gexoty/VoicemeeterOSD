# Testing

## Offline checks

Use Windows 10 22H2 x64 (build 19045) or Windows 11 x64 with .NET 10 SDK:

```powershell
dotnet restore VoicemeeterOSD.sln
dotnet build VoicemeeterOSD.sln -c Release -p:Platform=x64 --no-restore
dotnet run --project tests -c Release --no-build
```

The existing tests are a console program, not a test-framework project. Assertions
throw and return a nonzero process exit code. CI runs this harness directly;
`dotnet test` would not execute these checks. Tests cover snapshots, rule filtering,
configuration, styles, colors, Gain models, edition catalogs and fake native session
ownership/cleanup, including 20 simulated server disconnect/recovery cycles without
another Login. They do not prove actual mixer restart behavior.

## Installer and Portable packaging

`./build.ps1 -Version 0.1.0 -OutputRoot ./artifacts/test-0.1.0` additionally compiles
Inno Setup and packages the two user variants: framework-dependent Setup and
self-contained Portable ZIP, with a SHA256SUMS.txt covering both. Use a fresh output
path for each run. Default local versions are `0.0.0-dev`; release versions come
from validated tags. .NET 10 SDK and Inno Setup 6 are used without trimming or AOT.

The script selects the local `.dotnet` SDK when present and bootstraps the pinned
Inno compiler in portable mode unless ISCC_PATH is provided. Runtime metadata,
SHA-512, Microsoft Authenticode and the end-user download SHA-256 are checked.
Runtime license notices are preserved from the exact resolved packs. Only the
three files under OutputRoot/release are publishable; OutputRoot/work is intermediate.
See [builds and delivery](build-and-release.md) and [installer details](../installer/README.md).

Before shipping, verify on isolated Windows 10/11 x64 machines: existing/missing
Desktop Runtime, rejected x86/base-only runtime, offline and canceled download,
refused UAC, runtime installer errors/reboot, normal and silent app installation,
update and uninstall, configuration retention and conditional startup cleanup.
Do not remove the primary machine's Runtime or change its installed app to simulate
these conditions. Current coverage and untested cases are in [cicd-validation.md](cicd-validation.md).

## Optional live API check

With Voicemeeter installed and running:

```powershell
$env:VMOSD_API_LOG = "$PWD/artifacts/integration-api.jsonl"
dotnet run --project tests -c Release --no-build -- --integration-only
```

This opens a real Remote API session, reads edition/version, Dirty and Bus[0].Gain,
then disposes it. It does not write mixer state. The `--integration` option instead
runs the full harness and then a Potato-specific parameter check; do not assume it
works on Standard/Banana. Reset the environment variable after testing.

## UI smoke and lifecycle checks

The existing `--smoke` mode uses synthetic notifications without connecting to the
mixer. It still loads configuration and creates real windows, and writes
`smoke-result.txt` beside its executable. Inspect that file for PASS expiry as well
as the exit code. A portable build in a temporary build directory avoids loading
normal per-user settings. Set `VMOSD_API_LOG` to an ignored workspace artifact path.
`--visual-test` runs additional existing WPF checks and produces preview images.

`test-lifecycle.ps1` starts separate application processes using `--lifecycle-test`
and verifies Login/Logout counts and DLL unload order. It does not restart the
mixer and requires the normal OSD instance to be closed by its user first.
Its logs are local, ignored test output. Do not terminate an existing user's OSD
instance to run it without their agreement.

For a real restart check, deliberately stop and restart Voicemeeter while one OSD
process stays alive; verify exactly one Login, no Logout during unavailability,
a silent recovery baseline and one Logout on OSD exit. This interrupts audio and
must be coordinated with the user. No automated test here restarts Voicemeeter.

## Evidence

Current build and installer verification is in [cicd-validation.md](cicd-validation.md).
The [earlier release preparation](release-preparation.md) remains historical evidence.
Other dated reports and existing screenshots in this directory are historical
engineering evidence, not fresh verification of the public release. Raw JSONL,
local test summaries and lifecycle CSVs remain on disk but are excluded from Git.
