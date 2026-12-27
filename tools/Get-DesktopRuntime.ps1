param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference = 'Stop'
New-Item $OutputDirectory -ItemType Directory -Force | Out-Null
$source = 'https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json'
$metadata = Invoke-RestMethod $source
$release = $metadata.releases | Where-Object { $_.windowsdesktop.version -eq $metadata.'latest-runtime' -and $_.windowsdesktop.version -match '^10\.0\.[0-9]+$' } | Select-Object -First 1
if (!$release) { throw 'No stable .NET 10 Desktop Runtime in official metadata' }
$file = @($release.windowsdesktop.files | Where-Object { $_.rid -eq 'win-x64' -and $_.name -eq 'windowsdesktop-runtime-win-x64.exe' })
if ($file.Count -ne 1 -or $file[0].hash -notmatch '^[a-fA-F0-9]{128}$') { throw 'Invalid official Runtime metadata' }
$file = $file[0]
$uri = [Uri]$file.url
if ($uri.Scheme -ne 'https' -or $uri.Host -notin @('builds.dotnet.microsoft.com','download.visualstudio.microsoft.com','download.microsoft.com')) { throw 'Unapproved Runtime source' }
$download = Join-Path $OutputDirectory 'windowsdesktop-runtime-win-x64.exe'
Invoke-WebRequest $uri.AbsoluteUri -OutFile $download
if ((Get-FileHash $download -Algorithm SHA512).Hash -ine $file.hash) { throw 'Runtime SHA-512 does not match official metadata' }
$signature = Get-AuthenticodeSignature $download
if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'O=Microsoft Corporation(?:,|$)') { throw 'Runtime Microsoft Authenticode verification failed' }
$result = [pscustomobject]@{ Version = $release.windowsdesktop.version; Url = $uri.AbsoluteUri; SHA512 = $file.hash.ToLowerInvariant(); SHA256 = (Get-FileHash $download -Algorithm SHA256).Hash.ToLowerInvariant(); Metadata = $source }
$result | ConvertTo-Json | Set-Content (Join-Path $OutputDirectory 'runtime-source.json') -Encoding utf8
$result
