function Get-ReleaseVersion {
    param([Parameter(Mandatory)][string]$Value, [switch]$Tag)
    if ($Tag) {
        if (!$Value.StartsWith('v', [StringComparison]::Ordinal)) { throw 'Release tag must start with v' }
        $Value = $Value.Substring(1)
    }
    $pattern = '\A(?<major>0|[1-9][0-9]*)\.(?<minor>0|[1-9][0-9]*)\.(?<patch>0|[1-9][0-9]*)(?:-(?<pre>[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+(?<meta>[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?\z'
    $match = [regex]::Match($Value, $pattern, [Text.RegularExpressions.RegexOptions]::CultureInvariant)
    if (!$match.Success) { throw "Invalid SemVer: $Value" }
    foreach ($part in $match.Groups['pre'].Value.Split('.')) {
        if ($part -match '^0[0-9]+$') { throw 'Numeric prerelease identifiers cannot have leading zeroes' }
    }
    # Windows PE/CLR fields are bounded even though SemVer itself has no such limit.
    foreach ($part in @('major','minor','patch')) {
        if ($match.Groups[$part].Value.Length -gt 5 -or [int]$match.Groups[$part].Value -gt 65534) { throw 'Version exceeds the Windows/CLR numeric field limit (65534)' }
    }
    $numeric = '{0}.{1}.{2}.0' -f $match.Groups['major'].Value,$match.Groups['minor'].Value,$match.Groups['patch'].Value
    [pscustomobject]@{ Version = $Value; Numeric = $numeric; Prerelease = $match.Groups['pre'].Success }
}
