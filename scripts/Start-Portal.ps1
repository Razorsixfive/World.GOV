param(
    [ValidateRange(1024, 65535)]
    [int]$Port = 5255,
    [switch]$NoBrowser,
    [switch]$ContentExport,
    [ValidateSet('Prompt', 'TrustedRemote', 'LocalCommit', 'LocalWorkingTree')]
    [string]$ContentSource = 'Prompt',
    [ValidateSet('Prompt', 'TrustedRemote', 'LocalCommit', 'LocalWorkingTree', 'None')]
    [string]$LabSource = 'Prompt',
    [switch]$Offline,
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
    if ($ContentExport) {
        throw "Port $Port is occupied. Stop the existing portal with Ctrl+C before starting a fresh content export."
    }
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

$buildOptions = @()
if ($Offline) { $buildOptions += '--no-restore' }
dotnet build World.GOV.sln --configuration Release @buildOptions
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$webData = 'src/World.GOV.Web/wwwroot/data'
$output = $webData
$localContentCommit = $null
$localContentSnapshotPath = $null
$labInputDirectory = $null
$selectedContentSource = $ContentSource
$selectedLabSource = $LabSource
$labPackPath = $null
$productionInventory = $false
$localInventory = $false
$engineeringOptions = @()
if ($ContentExport) {
    if (-not (Get-Command python -ErrorAction SilentlyContinue)) { throw 'Python 3 is required for Engineering.' }
    $name = 'portal-' + [guid]::NewGuid().ToString('N')
    $output = ".artifacts/$name"
    $engineeringOptions += @('--data', $output)
}
if ($ContentExport -and -not $Offline) {
    if ($selectedContentSource -eq 'Prompt') {
        Write-Host 'Content source:'
        Write-Host '  1. Trusted remote main (production selection)'
        Write-Host '  2. Local committed main (ignores uncommitted changes)'
        Write-Host '  3. Local working tree (includes uncommitted and untracked files)'
        $choice = Read-Host 'Choose 1, 2 or 3'
        switch ($choice) {
            '1' { $selectedContentSource = 'TrustedRemote' }
            '2' { $selectedContentSource = 'LocalCommit' }
            '3' { $selectedContentSource = 'LocalWorkingTree' }
            default { throw 'Choose 1 for trusted remote main, 2 for local committed main or 3 for the local working tree.' }
        }
    }

    if ($selectedLabSource -eq 'Prompt') {
        Write-Host 'Lab source:'
        if ($selectedContentSource -eq 'TrustedRemote') {
            Write-Host '  1. Trusted production research inventory'
        } else {
            Write-Host '  1. Remote council compatibility preview (fixed digest)'
        }
        Write-Host '  2. Local main research inventory (committed studies only)'
        Write-Host '  3. Local working tree research inventory (includes edits to listed studies)'
        Write-Host '  N. Skip Lab research'
        $labChoice = Read-Host 'Choose 1, 2, 3 or N'
        switch ($labChoice.Trim().ToUpperInvariant()) {
            '1' { $selectedLabSource = 'TrustedRemote' }
            '2' { $selectedLabSource = 'LocalCommit' }
            '3' { $selectedLabSource = 'LocalWorkingTree' }
            'N' { $selectedLabSource = 'None' }
            default { throw 'Choose 1, 2 or 3 for the Lab source, or N to skip.' }
        }
    }

    $productionInventory = $selectedContentSource -eq 'TrustedRemote' -and $selectedLabSource -eq 'TrustedRemote'
    $localInventory = $selectedLabSource -in @('LocalCommit', 'LocalWorkingTree')
    if ($selectedLabSource -eq 'TrustedRemote' -and -not $productionInventory) {
        $labInputDirectory = ".artifacts/lab-input-$([guid]::NewGuid().ToString('N'))"
        $labPackPath = Join-Path $labInputDirectory 'council-1.0.0.json'
    }

    if ($selectedContentSource -eq 'TrustedRemote') {
        Write-Host 'Resolving the trusted production selection from release/selection.json.'
        if ($productionInventory) {
            $engineeringOptions += '--check-selection'
            $exportArguments = @('ecosystem', 'export', $name, '--build-status', 'succeeded')
        } else {
            $exportArguments = @('ecosystem', 'preview-editorial', $name)
        }
    } else {
        $localContent = [IO.Path]::GetFullPath((Join-Path (Get-Location).Path '..\World.GOV.Content'))
        if (-not (Test-Path -LiteralPath (Join-Path $localContent '.git'))) {
            throw "Local Content checkout not found at $localContent."
        }
        if ($selectedContentSource -eq 'LocalCommit') {
            $localBranch = (& git -C $localContent branch --show-current).Trim()
            if ($LASTEXITCODE -ne 0 -or $localBranch -ne 'main') {
                throw 'The local committed Content preview requires the World.GOV.Content main branch.'
            }
        }
        $localContentCommit = (& git -C $localContent rev-parse --verify HEAD).Trim()
        if ($LASTEXITCODE -ne 0 -or $localContentCommit -notmatch '^[0-9a-f]{40}$') {
            throw 'Could not resolve the local Content commit.'
        }

        $previewName = 'local-content-' + [guid]::NewGuid().ToString('N')
        $previewRoot = ".artifacts/$previewName"
        if ($selectedContentSource -eq 'LocalWorkingTree') {
            Write-Host "Checking Content working tree (base $localContentCommit)."
            $validateArguments = @('ecosystem', 'validate', $localContent, '--working-tree', '--save', $previewName)
        } else {
            Write-Host "Checking committed Content main ($localContentCommit)."
            $validateArguments = @('ecosystem', 'validate', $localContent, '--save', $previewName)
        }
        dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- @validateArguments
        if ($LASTEXITCODE -ne 0) { throw 'Local Content validation failed.' }
        $sourcePathFile = Join-Path $previewRoot 'source-path.txt'
        if (-not (Test-Path -LiteralPath $sourcePathFile -PathType Leaf)) {
            throw 'Local Content validation did not save its validated source snapshot.'
        }
        $localContentSnapshotPath = (Get-Content -LiteralPath $sourcePathFile -Raw -Encoding UTF8).Trim()
        if (-not (Test-Path -LiteralPath $localContentSnapshotPath -PathType Container)) {
            throw 'The validated local Content source snapshot is unavailable.'
        }

        $exportArguments = @(
            'content', 'profiles', 'export',
            '--profile', 'development',
            '--plan', (Join-Path $previewRoot 'plan.json'),
            '--lock', (Join-Path $previewRoot 'content.lock'),
            '--source', $localContentSnapshotPath,
            '--descriptor', (Join-Path $previewRoot 'pack.json'),
            '--output', $output,
            '--engineering', 'v1'
        )
    }
} else {
    $exportArguments = @('export', '--output', $output, '--build-status', 'succeeded', '--engineering', 'v1')
}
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
try {
    if ($labPackPath -or $localInventory) {
        $localLab = [IO.Path]::GetFullPath((Join-Path (Get-Location).Path '..\World.GOV.Experiments'))
        if ($localInventory) {
            if (-not (Test-Path -LiteralPath (Join-Path $localLab '.git'))) {
                throw "Local Experiments checkout not found at $localLab."
            }
            $mode = if ($selectedLabSource -eq 'LocalCommit') { 'local-commit' } else { 'local-tree' }
        } else {
            $labSelectionOutput = @(python -B scripts/resolve-lab-pack.py $selectedLabSource $localLab $labInputDirectory)
            if ($LASTEXITCODE -ne 0) {
                $labSelectionOutput | ForEach-Object { Write-Host $_ }
                throw 'Could not resolve the selected Lab pack source.'
            }
            try { $labSelection = ($labSelectionOutput -join "`n") | ConvertFrom-Json }
            catch { throw 'The Lab source resolver returned invalid selection details.' }
            if ($labSelection.candidate -cne 'council-1.0.0' -or $labSelection.sha256 -notmatch '^[0-9a-f]{64}$') {
                throw 'The Lab source resolver returned an unexpected candidate or digest.'
            }
        }
        $previewId = [guid]::NewGuid().ToString('N')
        $output = ".artifacts/research-$previewId"
        $engineeringOptions = @('--data', $output)
        if ($localInventory) {
            $researchArguments = @('research', 'preview-inventory', $localLab, $mode, $previewId)
        } else {
            $researchArguments = @('research', 'preview', $labPackPath, $previewId)
        }
        if ($selectedContentSource -eq 'TrustedRemote') {
            $researchArguments += 'trusted'
        } else {
            $researchArguments += @(
                'development',
                (Join-Path $previewRoot 'plan.json'),
                (Join-Path $previewRoot 'content.lock'),
                $localContentSnapshotPath,
                (Join-Path $previewRoot 'pack.json')
            )
        }
        dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- @researchArguments | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Lab pack preview failed.' }
    } else {
        dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- @exportArguments | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Content publication failed.' }
    }
}
finally {
    if ($localContentSnapshotPath -and (Test-Path -LiteralPath $localContentSnapshotPath -PathType Container)) {
        $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
        $snapshotFullPath = [IO.Path]::GetFullPath($localContentSnapshotPath)
        if ($snapshotFullPath.StartsWith($tempRoot, [StringComparison]::OrdinalIgnoreCase) -and
            (Split-Path -Leaf $snapshotFullPath).StartsWith('wg-content-preview-', [StringComparison]::Ordinal)) {
            Remove-Item -LiteralPath $snapshotFullPath -Recurse -Force
        }
    }
    if ($labInputDirectory -and (Test-Path -LiteralPath $labInputDirectory -PathType Container)) {
        Remove-Item -LiteralPath $labInputDirectory -Recurse -Force
    }
}
if (Get-Command python -ErrorAction SilentlyContinue) {
    if ($EngineeringReceipts) {
        $engineeringOptions += '--receipts'
    }
    python -B scripts/engineering.py @engineeringOptions
    if ($LASTEXITCODE -ne 0) { throw 'Engineering projection failed.' }
}
if ($ContentExport) {
    $manifest = Get-Content -Raw -Encoding UTF8 "$output/manifest.json" | ConvertFrom-Json
    $content = (Get-Content -Raw -Encoding UTF8 "$output/engineering-v1.json" | ConvertFrom-Json).content
    if (-not $manifest.publicationId -or $manifest.publicationId -ne $content.publicationId -or
        ($Offline -and ($manifest.editorial -or $content.profile -ne 'reference'))) {
        throw 'Engineering does not match the exported publication.'
    }
    if ($labSelection -and $manifest.datasets -notcontains 'research-v1.json') {
        throw 'The selected Lab pack is missing from the exported publication.'
    }
    if ($localInventory) {
        if ($manifest.research.discovery -cne $mode -or $manifest.datasets -notcontains 'research-index-v1.json' -or
            $manifest.datasets -contains 'research-v1.json') {
            throw 'The local research inventory is missing or inconsistent.'
        }
        $index = Get-Content -Raw -Encoding UTF8 (Join-Path $output 'research-index-v1.json') | ConvertFrom-Json
        $inventory = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($index.manifest)) | ConvertFrom-Json
        $studies = @($inventory.packs | ForEach-Object { "$($_.id)-$($_.version)" })
    }
    if (-not $localInventory -and -not $labSelection -and -not $productionInventory -and
        ($manifest.datasets -contains 'research-v1.json' -or $manifest.datasets -contains 'research-index-v1.json')) {
        throw 'The publication contains an unselected Lab pack.'
    }
    if ($Offline) {
        $contentSourceSummary = 'Bundled reference catalog (offline)'
    } elseif ($selectedContentSource -eq 'TrustedRemote') {
        $contentSourceSummary = 'Trusted remote World.GOV.Content/main'
    } elseif ($selectedContentSource -eq 'LocalCommit') {
        $contentSourceSummary = "Local World.GOV.Content/main @ $localContentCommit"
    } else {
        $contentSourceSummary = "Local World.GOV.Content working tree (base $localContentCommit)"
    }
    $standardIndexPath = Join-Path $output 'standards/index.json'
    if (-not (Test-Path -LiteralPath $standardIndexPath -PathType Leaf)) {
        throw 'The exported catalog is missing the standards index.'
    }
    $standardCount = @((Get-Content -Raw -Encoding UTF8 $standardIndexPath | ConvertFrom-Json)).Count
    if ($localInventory) {
        $origin = if ($mode -eq 'local-tree') { 'working tree based on' } else { 'main @' }
        $labSummary = "$($studies.Count) studies | $($studies -join ', ') | World.GOV.Experiments $origin $($manifest.research.revision) | SHA-256 $($manifest.research.sha256)"
    } elseif ($labSelection) {
        $labSummary = "$($labSelection.candidate) | World.GOV.Experiments/main | SHA-256 $($labSelection.sha256)"
    } else {
        $labSummary = 'Not included'
        if ($productionInventory -and $manifest.research) {
            $labSummary = "$($manifest.research.version) | World.GOV.Experiments @ $($manifest.research.revision) | SHA-256 $($manifest.research.sha256)"
        }
    }
    # Swap complete directories so withdrawal cannot leave stale datasets behind.
    $backup = ".artifacts/$name-previous"
    if (Test-Path -LiteralPath $webData) {
        Move-Item -LiteralPath $webData -Destination $backup
        Write-Host 'Previous local data preserved.'
    }
    try { Move-Item -LiteralPath $output -Destination $webData }
    catch {
        if (Test-Path -LiteralPath $backup) { Move-Item -LiteralPath $backup -Destination $webData }
        throw
    }
    Write-Host ''
    Write-Host 'Local portal preview is ready' -ForegroundColor Cyan
    Write-Host "  Content  $contentSourceSummary"
    Write-Host "  Lab      $labSummary"
    Write-Host "  Catalog  $($content.countries) countries | $($content.incidents) incidents | $($content.sources) sources | $standardCount standards"
    Write-Host "  Portal   $portalUrl | Engineering $portalUrl/engineering"
    Write-Host '  Preview only; production selection unchanged.'
}
Write-Host "Starting World.GOV at $portalUrl. Press Ctrl+C to stop."
# Rebuild the web project so the static asset manifest includes files created by the export.
$launchOptions = @('--launch-profile', 'http')
if ($NoBrowser) {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $launchOptions = @('--no-launch-profile')
}
dotnet run --project src/World.GOV.Web --configuration Release --no-restore --verbosity quiet @launchOptions --urls $portalUrl
if ($LASTEXITCODE -ne 0) { throw 'Portal build or server failed.' }
