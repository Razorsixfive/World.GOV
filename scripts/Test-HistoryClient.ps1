#requires -Version 7.3
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$repo = Split-Path -Parent $PSScriptRoot
$work = Join-Path $repo ".artifacts/history-client/$([Guid]::NewGuid().ToString('N'))"
$client = Join-Path $work 'client'
New-Item -ItemType Directory -Path $client | Out-Null
Copy-Item -LiteralPath "$repo/examples/HistoryClient/HistoryClient.csproj", "$repo/examples/HistoryClient/Program.cs" -Destination $client
Copy-Item -LiteralPath "$repo/schemas" -Destination $work -Recurse

Push-Location $client
try {
    # Use packages already restored for the solution. No external feed or developer credentials.
    '<configuration><packageSources><clear /></packageSources></configuration>' | Set-Content NuGet.Config
    dotnet restore --configfile NuGet.Config "-p:WorldGovRoot=$repo" -p:NuGetAudit=false
    dotnet build -c Release -m:1 --no-restore "-p:WorldGovRoot=$repo"
    $example = 'bin/Release/net10.0/HistoryClient.dll'
    $result = dotnet $example generate $work 516
    if ($result -cnotcontains 'fixture-intelligence operations=3 decisions=3' -or
        $result -cnotcontains 'constitution-fixture operations=1 decisions=1') {
        throw 'Unexpected demonstration results.'
    }

    $data = $result[-1]
    $rows = dotnet $example read $data
    if ($rows[0] -cnotmatch '^[a-f0-9]{64} synthetic=True countries=2 incidents=10$' -or $rows.Count -ne 6) {
        throw 'Expected a synthetic snapshot and five sample incidents.'
    }

    # A legacy consumer needs only the root manifest to determine API availability.
    $legacy = New-Item -ItemType Directory -Path "$work/legacy"
    $manifest = Get-Content -LiteralPath "$data/manifest.json" -Raw | ConvertFrom-Json
    $manifest.PSObject.Properties.Remove('apiV1Sha256')
    $manifest | ConvertTo-Json -Depth 12 | Set-Content "$legacy/manifest.json"
    if ((dotnet $example read $legacy.FullName) -cne 'Legacy export. The history API is unavailable.') {
        throw 'Expected legacy fallback.'
    }
    $result
    $rows
    'Offline client, generated templates and legacy fallback passed.'
}
finally {
    Pop-Location
}
