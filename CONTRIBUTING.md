# Contributing

Small, focused fixes and improvements are welcome. Explain the problem and expected
behavior in an issue or pull request. Never include personal mixer labels, machine
paths, config files, logs containing private information, or VB-Audio binaries.

Use Windows 10 22H2 x64 (build 19045) or Windows 11 x64 and .NET 10 SDK. Open `VoicemeeterOSD.sln` or run:

```powershell
dotnet restore VoicemeeterOSD.sln
dotnet build VoicemeeterOSD.sln -c Release -p:Platform=x64 --no-restore
dotnet run --project tests -c Release --no-build
./build.ps1 -Version 0.1.0 -OutputRoot ./artifacts/contributor-build
```

Tests are a console harness, not a dotnet test project; an assertion failure must
fail the process. Voicemeeter is not required for these checks. Optional live
checks are described in [docs/testing.md](docs/testing.md); do not change another
person's audio setup to run them.

Follow the surrounding style without mass formatting. Explain behavior changes,
include relevant verification and screenshots for UI changes, and update both
READMEs when user-facing instructions change. Keep API calls read-only, one Login
session per process, and paired Logout on normal exit. Do not add a package or copy
third-party code without documenting its source and license. Never enable trimming
or Native AOT for WPF without separate compatibility work.

Installer compilation, automatic versioning and release policy are documented in [builds and delivery](docs/build-and-release.md). Packaging needs PowerShell 7, Inno Setup 6 and Internet access for verified build inputs.
