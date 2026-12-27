param([int]$Cycles=20,[string]$Executable="$PSScriptRoot/artifacts/self-contained/VoicemeeterOSD.exe")
$ErrorActionPreference='Stop'
$folder=Join-Path $PSScriptRoot ('docs/lifecycle-'+(Get-Date -Format yyyyMMdd-HHmmss))
New-Item $folder -ItemType Directory -Force | Out-Null
$rows=@()
try {
for($i=1;$i -le $Cycles;$i++){
$env:VMOSD_API_LOG=Join-Path $folder "cycle-$i.jsonl"
$p=Start-Process -FilePath $Executable -ArgumentList '--lifecycle-test' -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(15000)){throw "Cycle $i did not exit; process left intact for diagnosis"}
if($p.ExitCode -ne 0){throw "Cycle $i exit $($p.ExitCode)"}
$events=Get-Content $env:VMOSD_API_LOG | ForEach-Object {$_ | ConvertFrom-Json}
$login=@($events | Where-Object operation -eq Login);$logout=@($events | Where-Object operation -eq Logout)
if($login.Count -ne 1 -or $logout.Count -ne 1 -or $login[0].code -notin 0,1 -or $logout[0].code -ne 0){throw "Unbalanced session in cycle $i"}
$order=@($events.operation)
if($order.IndexOf('PollingStopped') -gt $order.IndexOf('Logout') -or $order.IndexOf('Logout') -gt $order.IndexOf('DllFreed')){throw "Cleanup order failed in cycle $i"}
$rows += [pscustomobject]@{Cycle=$i;Pid=$p.Id;Login=$login[0].code;Logout=$logout[0].code;DllFreed=($order -contains 'DllFreed');Exit=$p.ExitCode}
Write-Output "PASS cycle $i pid=$($p.Id)"
}
$rows | Export-Csv (Join-Path $folder 'results.csv') -NoTypeInformation
Write-Output "Logs: $folder"
} finally {Remove-Item Env:VMOSD_API_LOG -ErrorAction SilentlyContinue}
