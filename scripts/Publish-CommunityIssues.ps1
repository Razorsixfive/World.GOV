[CmdletBinding()]
param(
    [switch]$ValidateOnly,
    [switch]$Publish,
    [string]$ConfirmRepository,
    [string]$ApprovedDigest
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repository = 'Razorsixfive/World.GOV'
$root = Split-Path $PSScriptRoot -Parent
$batchDirectory = Join-Path $root 'docs/community'
$manifestPath = Join-Path $batchDirectory 'issues.json'
$batchText = [IO.File]::ReadAllText($manifestPath)
$batch = $batchText | ConvertFrom-Json
if ($batch.schemaVersion -ne 1 -or $batch.repository -cne $repository) { throw 'Unexpected batch version or repository.' }
if ($ValidateOnly -and $Publish) { throw 'ValidateOnly cannot publish.' }

# The digest covers exact reviewed metadata and body bytes, in manifest order.
$reviewText = $batchText
$ids = @{}
$titles = @{}
$labelNames = @{}
$bodies = @{}
foreach ($label in $batch.labels) {
    if ($labelNames.ContainsKey($label.name) -or $label.name -notmatch '^[a-z][a-z -]{1,39}$' -or
        $label.color -notmatch '^[a-fA-F0-9]{6}$' -or [string]::IsNullOrWhiteSpace($label.description)) { throw 'Invalid or duplicate label.' }
    $labelNames[$label.name] = $true
}
foreach ($issue in $batch.issues) {
    if ($issue.id -notmatch '^[a-z0-9-]+$' -or $ids.ContainsKey($issue.id) -or
        [string]::IsNullOrWhiteSpace($issue.title) -or $titles.ContainsKey($issue.title)) { throw 'Invalid or duplicate issue identity.' }
    $ids[$issue.id] = $true
    $titles[$issue.title] = $true
    if ($issue.bodyFile -cne "issues/$($issue.id).md") { throw 'Body path must match its issue ID.' }
    $body = [IO.File]::ReadAllText((Join-Path $batchDirectory $issue.bodyFile))
    if (-not $body.Contains("<!-- worldgov-community:$($issue.id) -->") -or $body.Contains('<!-- worldgov-case:')) { throw 'Missing community marker or conflicting fictional-case marker.' }
    foreach ($name in $issue.labels) { if (-not $labelNames.ContainsKey($name)) { throw "Undefined label: $name" } }
    $reviewText += "`n$($issue.id)`n$body"
    $bodies[$issue.id] = $body
}
$sha = [Security.Cryptography.SHA256]::Create()
try { $digest = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($reviewText)))).Replace('-', '').ToLowerInvariant() }
finally { $sha.Dispose() }
Write-Output "Reviewed batch SHA-256: $digest"
foreach ($issue in $batch.issues) { Write-Output "Prepared: $($issue.title) [$($issue.labels -join ', ')]" }
if ($ValidateOnly) { Write-Output 'Local validation only. No GitHub reads or writes.'; return }
if ($Publish -and ($ConfirmRepository -cne $repository -or $ApprovedDigest -cne $digest)) {
    throw 'Publishing requires the exact repository and approved batch digest. Review docs/community/README.md and every body before approval.'
}
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { throw 'GitHub CLI (gh) is required for repository preview or publication. Local validation is available with -ValidateOnly.' }
function Invoke-Gh {
    param([string[]]$Arguments)
    $result = & gh @Arguments
    if ($LASTEXITCODE -ne 0) { throw "GitHub command failed ($LASTEXITCODE). No write is retried; inspect GitHub before rerunning." }
    return ($result -join "`n")
}
function Get-AllPages {
    param([string]$Endpoint)
    $pages = Invoke-Gh -Arguments @('api', '--hostname', 'github.com', '--paginate', '--slurp', $Endpoint) | ConvertFrom-Json
    foreach ($page in $pages) { foreach ($item in $page) { $item } }
}
function Find-Existing {
    param($Candidate, [object[]]$Existing)
    foreach ($item in $Existing) {
        if ($null -ne $item.PSObject.Properties['pull_request']) { continue }
        if ([string]$item.body -like "*<!-- worldgov-community:$($Candidate.id) -->*" -or $item.title -ieq $Candidate.title) { return $item }
        # Conservative country title matching also recognizes ordinary proposals without our marker.
        foreach ($alias in $Candidate.aliases) {
            if ($item.title -match ("(?i)(?<![\p{L}\p{N}])" + [regex]::Escape($alias) + "(?![\p{L}\p{N}])")) { return $item }
        }
    }
    return $null
}
function New-Resource {
    param([string]$Endpoint, $Payload)
    $file = [IO.Path]::GetTempFileName()
    try {
        [IO.File]::WriteAllText($file, ($Payload | ConvertTo-Json -Depth 12), [Text.UTF8Encoding]::new($false))
        return (Invoke-Gh -Arguments @('api', '--hostname', 'github.com', '--method', 'POST', $Endpoint, '--input', $file) | ConvertFrom-Json)
    } finally { Remove-Item -LiteralPath $file -Force }
}

$null = Invoke-Gh -Arguments @('auth', 'status', '--hostname', 'github.com')
$remote = Invoke-Gh -Arguments @('api', '--hostname', 'github.com', "repos/$repository") | ConvertFrom-Json
if ($remote.full_name -cne $repository -or $remote.private -or $remote.archived -or $remote.fork) { throw 'Repository identity or public writable origin check failed.' }
$existingLabels = @(Get-AllPages -Endpoint "repos/$repository/labels?per_page=100")
$existingIssues = @(Get-AllPages -Endpoint "repos/$repository/issues?state=all&per_page=100")
foreach ($label in $batch.labels) {
    if (@($existingLabels | ForEach-Object { $_.name }) -contains $label.name) { Write-Output "Label retained: $($label.name)"; continue }
    if (-not $Publish) { Write-Output "Would create label: $($label.name)"; continue }
    $created = New-Resource -Endpoint "repos/$repository/labels" -Payload @{ name=$label.name; color=$label.color; description=$label.description }
    if ($created.name -cne $label.name) { throw 'Label creation returned an unexpected name.' }
    Write-Output "Created label: $($created.name)"
}
foreach ($issue in $batch.issues) {
    if ($Publish) { $existingIssues = @(Get-AllPages -Endpoint "repos/$repository/issues?state=all&per_page=100") }
    $match = Find-Existing -Candidate $issue -Existing $existingIssues
    if ($null -ne $match) { Write-Output "Skipped $($issue.id): $($match.html_url) [$($match.state)]"; continue }
    if (-not $Publish) { Write-Output "Would create issue: $($issue.title)"; continue }
    $body = $bodies[$issue.id]
    $created = New-Resource -Endpoint "repos/$repository/issues" -Payload @{ title=$issue.title; body=$body; labels=@($issue.labels) }
    if ($created.html_url -notmatch '^https://github\.com/Razorsixfive/World\.GOV/issues/[0-9]+$') { throw 'Unexpected issue URL; inspect the result manually.' }
    $verified = Invoke-Gh -Arguments @('api', '--hostname', 'github.com', "repos/$repository/issues/$($created.number)") | ConvertFrom-Json
    if ($verified.title -cne $issue.title -or -not ([string]$verified.body).Contains("<!-- worldgov-community:$($issue.id) -->")) { throw 'Created issue verification failed.' }
    Write-Output "Created: $($verified.html_url)"
}
if (-not $Publish) { Write-Output 'Read-only preview complete. No labels or issues created.' }
