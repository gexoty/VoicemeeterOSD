param(
    [string]$Version = '0.0.0-dev',
    [ValidateSet('Release','Debug')][string]$Configuration = 'Release',
    [string]$OutputRoot = "$PSScriptRoot/artifacts/public-release"
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/tools/ReleaseVersion.ps1"
$release = Get-ReleaseVersion $Version
if (![OperatingSystem]::IsWindows() -or [Runtime.InteropServices.RuntimeInformation]::OSArchitecture -ne 'X64') { throw 'Build on Windows x64' }
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.cli'
$dotnet = if (Test-Path "$PSScriptRoot/.dotnet/dotnet.exe") { "$PSScriptRoot/.dotnet/dotnet.exe" } else { (Get-Command dotnet -ErrorAction Stop).Source }
$sdk = & $dotnet --version
if ($LASTEXITCODE -or $sdk -notmatch '^10\.') { throw '.NET 10 SDK is required' }
$OutputRoot = [IO.Path]::GetFullPath($OutputRoot)
if (Test-Path $OutputRoot) { throw 'OutputRoot already exists. Choose a fresh path to prevent stale packaging.' }
$work = Join-Path $OutputRoot 'work'
$dist = Join-Path $OutputRoot 'release'
New-Item $work,$dist -ItemType Directory -Force | Out-Null
$iscc = if ($env:ISCC_PATH) { $env:ISCC_PATH } else { & "$PSScriptRoot/tools/Get-InnoSetup.ps1" }
if (!(Test-Path $iscc)) { throw 'ISCC_PATH must point to ISCC.exe' }
$compilerBanner = (& $iscc /? 2>&1 | Out-String)
if ($compilerBanner -notmatch 'Inno Setup 6 Command-Line Compiler') { throw 'Inno Setup 6 is required' }
$runtime = & "$PSScriptRoot/tools/Get-DesktopRuntime.ps1" -OutputDirectory "$work/runtime"
$properties = @("-p:Version=$($release.Version)","-p:AssemblyVersion=$($release.Numeric)","-p:FileVersion=$($release.Numeric)","-p:InformationalVersion=$($release.Version)",'-p:IncludeSourceRevisionInInformationalVersion=false','-p:Platform=x64')
& $dotnet restore "$PSScriptRoot/VoicemeeterOSD.sln" @properties
if ($LASTEXITCODE) { throw 'Restore failed' }
& $dotnet build "$PSScriptRoot/VoicemeeterOSD.sln" -c $Configuration @properties --no-restore
if ($LASTEXITCODE) { throw 'Build failed' }
& $dotnet run --project "$PSScriptRoot/tests" -c $Configuration --no-build
if ($LASTEXITCODE) { throw 'Tests failed' }
$project = "$PSScriptRoot/src/VoicemeeterOSD.csproj"
foreach ($variant in @('installer','portable')) {
    $selfContained = if ($variant -eq 'portable') { 'true' } else { 'false' }
    & $dotnet publish $project -c $Configuration @properties -r win-x64 --self-contained $selfContained -p:PublishTrimmed=false -p:PublishAot=false -p:DebugType=None -p:DebugSymbols=false -o "$work/$variant"
    if ($LASTEXITCODE) { throw "Publish failed: $variant" }
    Copy-Item "$PSScriptRoot/LICENSE","$PSScriptRoot/THIRD-PARTY-NOTICES.md" "$work/$variant"
    $info = [Diagnostics.FileVersionInfo]::GetVersionInfo("$work/$variant/VoicemeeterOSD.exe")
    if ($info.FileVersion -ne $release.Numeric -or $info.ProductVersion -cne $release.Version) { throw "EXE version mismatch: $variant" }
    $assembly = [Reflection.AssemblyName]::GetAssemblyName("$work/$variant/VoicemeeterOSD.dll")
    if ($assembly.Version.ToString() -ne $release.Numeric) { throw 'Assembly version mismatch' }
}
$config = Get-Content "$work/installer/VoicemeeterOSD.runtimeconfig.json" -Raw | ConvertFrom-Json
if ($config.runtimeOptions.rollForward -ne 'LatestPatch') { throw 'Installer detection assumes LatestPatch roll-forward' }
$frameworks = @($config.runtimeOptions.frameworks)
if ($frameworks.Count -ne 2) { throw 'Unexpected shared framework requirements' }
foreach ($name in @('Microsoft.NETCore.App','Microsoft.WindowsDesktop.App')) {
    $framework = @($frameworks | Where-Object name -eq $name)
    if ($framework.Count -ne 1 -or $framework[0].version -notmatch '^10\.0\.[0-9]+$') { throw 'Unexpected shared framework minimum' }
}
$minimumPatch = ($frameworks | ForEach-Object { [version]$_.version } | Measure-Object -Property Build -Maximum).Maximum
# Preserve licenses from the exact self-contained runtime packs.
$assets = Get-Content "$PSScriptRoot/src/obj/project.assets.json" -Raw | ConvertFrom-Json
$framework = $assets.project.frameworks.PSObject.Properties | Select-Object -First 1
foreach ($package in $framework.Value.downloadDependencies | Where-Object name -Match '^Microsoft\.(NETCore|WindowsDesktop)\.App\.Runtime\.win-x64$') {
    $packageVersion = $package.version.Trim('[',']').Split(',')[0].Trim()
    $packagePath = $null
    foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
        $candidate = Join-Path $folder ($package.name.ToLowerInvariant() + '/' + $packageVersion)
        if (Test-Path $candidate) { $packagePath = $candidate; break }
    }
    if (!$packagePath) { throw "Runtime package not found: $($package.name)" }
    $notices = @(Get-ChildItem $packagePath -File | Where-Object Name -Match '^(LICENSE|THIRD-PARTY-NOTICES)(\..*)?$')
    if (!$notices.Count) { throw "Missing runtime license: $($package.name)" }
    $destination = "$work/portable/licenses/$($package.name)"
    New-Item $destination -ItemType Directory -Force | Out-Null
    $notices | Copy-Item -Destination $destination
}
foreach ($name in @('Microsoft.NETCore.App.Runtime.win-x64','Microsoft.WindowsDesktop.App.Runtime.win-x64')) {
    if (!(Test-Path "$work/portable/licenses/$name")) { throw "Missing licenses: $name" }
}
foreach ($variant in @('installer','portable')) {
    $unexpected = @(Get-ChildItem "$work/$variant" -Recurse -File | Where-Object Name -Match '(?i)(voicemeeterremote.*\.dll|voicemeeter.*setup|\.pdb$|^config\.json|\.jsonl$|\.log$|^portable\.flag$)')
    if ($unexpected.Count) { throw "Unexpected publish files: $($unexpected.Name -join ', ')" }
}
New-Item "$work/portable/portable.flag" -ItemType File | Out-Null
$defines = @("/DAppVersion=$($release.Version)","/DNumericVersion=$($release.Numeric)","/DPublishDir=$work/installer","/DOutputDir=$dist","/DDesktopRuntimeUrl=$($runtime.Url)","/DDesktopRuntimeSHA256=$($runtime.SHA256)","/DMinimumRuntimePatch=$minimumPatch")
& $iscc @defines "$PSScriptRoot/installer/VoicemeeterOSD.iss"
if ($LASTEXITCODE) { throw 'Inno Setup compilation failed' }
$setup = "$dist/VoicemeeterOSD-$($release.Version)-win-x64-setup.exe"
if (!(Test-Path $setup)) { throw 'Missing setup executable' }
$setupInfo = [Diagnostics.FileVersionInfo]::GetVersionInfo($setup)
if ($setupInfo.FileVersion.TrimEnd() -cne $release.Version -or $setupInfo.ProductVersion.TrimEnd() -cne $release.Version -or $setupInfo.FileMajorPart -ne ([version]$release.Numeric).Major -or $setupInfo.FileMinorPart -ne ([version]$release.Numeric).Minor -or $setupInfo.FileBuildPart -ne ([version]$release.Numeric).Build -or $setupInfo.FilePrivatePart -ne 0) { throw 'Setup version metadata mismatch' }
$zip = "$dist/VoicemeeterOSD-$($release.Version)-win-x64-portable.zip"
Compress-Archive -Path "$work/portable/*" -DestinationPath $zip
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    $names = @($archive.Entries.FullName)
    foreach ($name in @('VoicemeeterOSD.exe','VoicemeeterOSD.dll','portable.flag','LICENSE','THIRD-PARTY-NOTICES.md')) {
        if ($name -notin $names) { throw "ZIP missing $name" }
    }
    if ($names | Where-Object { $_ -match '(?i)VoicemeeterRemote.*\.dll|\.pdb$|^config\.json|\.jsonl$|\.log$' }) { throw 'Unexpected files in ZIP' }
} finally { $archive.Dispose() }
$checksums = foreach ($file in @($setup,$zip)) { (Get-FileHash $file -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + [IO.Path]::GetFileName($file) }
$checksums | Set-Content "$dist/SHA256SUMS.txt" -Encoding ascii
if (@(Get-ChildItem $dist -File).Count -ne 3) { throw 'Release must contain exactly Setup, Portable and SHA256SUMS.txt' }
[pscustomobject]@{Version=$release.Version;Numeric=$release.Numeric;Prerelease=$release.Prerelease;Runtime=$runtime;MinimumRuntimePatch=$minimumPatch;WindowsMinimum='10.0.19045';Files=@(Get-ChildItem $dist -File | Select-Object Name,Length)} | ConvertTo-Json -Depth 6 | Set-Content "$work/build-summary.json" -Encoding utf8
Write-Output "Release files: $dist"
