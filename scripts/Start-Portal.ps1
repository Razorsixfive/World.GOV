param(
    [ValidateRange(1024, 65535)]
    [int]$Port = 5255,
    [switch]$NoBrowser,
    [switch]$EngineeringReceipts,
    [switch]$GovernmentDemo,
    [string]$GovernmentState
)

$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
$portalUrl = "http://localhost:$Port"
if ($GovernmentDemo -and $GovernmentState) { throw 'Choose either -GovernmentDemo or -GovernmentState, not both.' }

$connection = New-Object System.Net.Sockets.TcpClient
try {
    $pendingConnection = $connection.ConnectAsync('localhost', $Port)
    $portInUse = $pendingConnection.Wait(1000) -and $connection.Connected
}
catch {
    $portInUse = $false
}
finally {
    $connection.Dispose()
}

if ($portInUse) {
    $existingManifest = $null
    try {
        $existingManifest = Invoke-RestMethod -Uri "$portalUrl/data/manifest.json" -UseBasicParsing -TimeoutSec 3
    }
    catch {
        # An occupied port may belong to an unrelated program.
    }
    if ($existingManifest.schemaVersion -eq 1 -and
        $existingManifest.datasets -contains 'countries.json' -and
        $existingManifest.datasets -contains 'timelines' -and
        $existingManifest.datasets -contains 'build-report.json') {
        Write-Host "World.GOV is already running at $portalUrl."
        Write-Host 'To rebuild and restart, stop the existing portal with Ctrl+C in its terminal first.'
        if ($GovernmentDemo -or $GovernmentState) { Write-Host 'Government data options apply on the next rebuild; the existing server has been reused.' }
        if (-not $NoBrowser) { Start-Process -FilePath $portalUrl }
        return
    }
    throw "Port $Port is already used by another program. Choose another port: powershell -NoProfile -File scripts/Start-Portal.ps1 -Port 5256"
}

dotnet build World.GOV.sln --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$exportArguments = @('export', '--output', 'src/World.GOV.Web/wwwroot/data', '--build-status', 'succeeded', '--engineering', 'v1')
if ($GovernmentDemo) {
    $GovernmentState = '.artifacts/government/demo-state.json'
    dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- government bootstrap --state $GovernmentState | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Government bootstrap failed.' }
    dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- government scenario run administrative-closure --state $GovernmentState | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Government scenario failed.' }
}
if ($GovernmentState) {
    if (-not (Test-Path -LiteralPath $GovernmentState -PathType Leaf)) { throw 'The selected government state file does not exist.' }
    $exportArguments += @('--government-state', $GovernmentState)
}
dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- @exportArguments
if ($LASTEXITCODE -ne 0) { throw 'Content publication failed.' }
if (Get-Command python -ErrorAction SilentlyContinue) {
    if ($EngineeringReceipts) {
        python -B scripts/engineering.py --receipts
    } else {
        if (Test-Path -LiteralPath '.artifacts/engineering/attempt.json' -PathType Leaf) {
            Write-Host 'Local Engineering results are available. Use -EngineeringReceipts in a trusted workspace to include them.'
        }
        python -B scripts/engineering.py
    }
    if ($LASTEXITCODE -ne 0) { throw 'Engineering projection failed.' }
}
Write-Host "Open $portalUrl in your browser. Press Ctrl+C to stop."
# Rebuild the web project so the static asset manifest includes files created by the export.
dotnet run --project src/World.GOV.Web --configuration Release --no-restore --launch-profile http --urls $portalUrl
if ($LASTEXITCODE -ne 0) { throw 'Portal build or server failed.' }
