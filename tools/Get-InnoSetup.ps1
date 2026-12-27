param([string]$Destination = "$PSScriptRoot/../artifacts/tools/inno-6.7.4")
$ErrorActionPreference = 'Stop'
$Destination = [IO.Path]::GetFullPath($Destination)
$compiler = Join-Path $Destination 'ISCC.exe'
if (Test-Path $compiler) { return $compiler }
New-Item $Destination -ItemType Directory -Force | Out-Null
$download = Join-Path $Destination 'innosetup-6.7.4.exe'
Invoke-WebRequest 'https://github.com/jrsoftware/issrc/releases/download/is-6_7_4/innosetup-6.7.4.exe' -OutFile $download
if ((Get-FileHash $download -Algorithm SHA256).Hash -ine 'a549929319f9120716677c685535ca4671e4b937b5fdc87e2585f32d8eb30e8c') { throw 'Inno Setup download hash mismatch' }
$signature = Get-AuthenticodeSignature $download
if ($signature.Status -ne 'Valid') { throw 'Inno Setup signature verification failed' }
# Official portable mode: no system installation, uninstall entry or file associations.
$process = Start-Process $download -ArgumentList @('/PORTABLE=1','/CURRENTUSER','/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/NOICONS',('/DIR="' + $Destination + '"')) -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0 -or !(Test-Path $compiler)) { throw 'Portable Inno Setup extraction failed' }
$compiler
