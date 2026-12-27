# Builds, versions and CI/CD

[Documentation](README.md) · [Installer details](../installer/README.md) · [Testing](testing.md)

## Local build

Use Windows 10 22H2 (build 19045) or Windows 11, x64, PowerShell 7 and .NET 10 SDK.
PowerShell 7 is used locally and on the Windows Actions runner. Run:

```powershell
./build.ps1 -Version 0.1.0 -Configuration Release -OutputRoot ./artifacts/local-0.1.0
./build.ps1 -Version 1.2.3-beta.1 -OutputRoot ./artifacts/local-beta
```

Use a new output directory each time. Without `-Version`, local builds use
`0.0.0-dev` from `Directory.Build.props`. The script selects a local `.dotnet` SDK
when present, otherwise `dotnet` from PATH. It restores, builds x64, runs existing
console tests, publishes both payloads, compiles Inno Setup, checks metadata and
contents, creates Portable ZIP and computes the two SHA-256 checksums.
No trimming or Native AOT is enabled. Build/test API calls do not require Voicemeeter.

Inno Setup 6.7.4 is bootstrapped in official portable mode under `artifacts/tools/`.
The official download is pinned by SHA-256 and checked with Authenticode. It is not
installed system-wide and no external action/PAT is needed. Alternatively set
`ISCC_PATH` to an existing Inno Setup 6 compiler (6.4+). .NET release metadata and the
runtime installer are downloaded and verified during packaging; Internet access is
required for that build step, even though the runtime is not embedded in Setup.

`OutputRoot/work/` contains intermediate payloads, downloaded build inputs and
`build-summary.json`. **Only `OutputRoot/release/` is publishable:**

```text
VoicemeeterOSD-{VERSION}-win-x64-setup.exe
VoicemeeterOSD-{VERSION}-win-x64-portable.zip
SHA256SUMS.txt
```

No separate framework-dependent/self-contained ZIP, PDB, logs, personal settings or
VB-Audio binary is published. Portable contains runtime notices copied from the exact
resolved Microsoft runtime packs. Existing historical artifacts are not new releases.

## One release version source

`tools/ReleaseVersion.ps1` validates SemVer 2.0.0, including prerelease and build
metadata. Release tags must start with lowercase `v`; the prefix is removed before
MSBuild receives `Version` and `InformationalVersion`. For `v1.2.3-beta.1`:

| Field | Value |
| --- | --- |
| Version / InformationalVersion / About | `1.2.3-beta.1` |
| AssemblyVersion / FileVersion | `1.2.3.0` |
| Inno AppVersion / AppVerName / text version fields | Full SemVer |
| Inno numeric Windows version fields | `1.2.3.0` |

Commit hashes are not appended. About reads the compiled assembly's informational
version; no source file is rewritten by CI. Local dev versions come from the same
properties. SemVer itself allows unlimited integers, but packaging rejects numeric
components above 65534 because CLR/Windows metadata cannot represent them safely.
A change of the release tag alone supplies the new public version.

## CI

`.github/workflows/ci.yml` runs on pushes/PRs to `main` and `workflow_dispatch`.
Its Windows runner installs .NET 10 and calls the same `build.ps1` with a dev version,
including tests, Inno compilation and package checks. Permissions are `contents: read`.
It neither creates a GitHub Release nor uploads user release files.

## Delivery

`.github/workflows/release.yml` runs for pushed `v*` tags. It also supports manual
`workflow_dispatch` from `main`, with an existing tag supplied in the `tag` input.
The workflow explicitly checks out `refs/tags/<tag>` in both cases: manual recovery
builds the original tagged source, not a newer `main` commit, and never moves the tag.
A restricted tag selector runs before checkout; full SemVer validation uses the
shared version helper before the release build.

Build, tests, packaging, checksum checks and release publication run in a **single
Windows job**. The three release files stay on that runner and are passed directly
to `gh release create`. There are no upload-artifact/download-artifact steps, caches
or other intermediates that depend on GitHub Actions Artifact Storage quota.
Release assets are uploaded directly to GitHub Releases. Ordinary release/account
limits and network availability still apply.

GitHub token permissions are job-scoped, so this release job requires
`contents: write`; `GH_TOKEN` is exposed only to the final publishing step and
checkout does not persist credentials. CI remains `contents: read`. No PAT or
additional service is used. This replaces the earlier two-job design because its
file transfer failed when the account's Actions artifact quota was exhausted.

Publication starts only after successful build/tests and a second check of the
exact three filenames and SHA-256. Existing releases cause an explicit conflict;
files are never silently overwritten. Concurrency is serialized by the target tag,
including manual and tag-triggered runs. Prereleases use `--prerelease --latest=false`;
stable releases are published without Draft. GitHub generates change notes and the
workflow adds the Setup/Portable distinction without inventing change history.
If publication partially fails, inspect the existing release before deciding on a
manual recovery; reruns deliberately refuse to replace it.

To retry an existing tag after a workflow-only correction, select **Release → Run
workflow**, choose `main`, and enter `v0.1.0` (or the intended tag). Re-running the old
failed run would reuse its old workflow, so use this manual entry point instead.
The tag and its source commit are preserved. No force-push or tag deletion is needed.

Actions use official published major versions; Inno Setup is pinned to 6.7.4.

## First release commands (not executed by the agent)

Review and commit the prepared tree, then push main and wait for CI:

```powershell
git status --short --untracked-files=all
git add --all
git diff --cached --check
git diff --cached
git commit -m "Prepare VoicemeeterOSD build and release pipeline"
git push -u origin main
```

After CI and the required manual installer/OS checks:

```powershell
git tag -a v0.1.0 -m "VoicemeeterOSD 0.1.0"
git push origin v0.1.0
```

The tag push automatically publishes a real release. These commands are provided
for the owner to run; no commit, tag, push or release was performed here.
