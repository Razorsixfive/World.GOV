# Assemble a private, standalone static tree. Never reuse the tracked web root for preview data.
param(
    [Parameter(Mandatory)][string]$Pack,
    [ValidateSet('development','production','reference')][string]$Profile,
    [string]$Plan, [string]$Lock, [string]$Source, [string]$Descriptor,
    [switch]$Launch, [switch]$Offline, [switch]$NoBrowser,
    [ValidateRange(1024, 65535)][int]$Port = 5256
)

$ErrorActionPreference = 'Stop'
$file = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Pack)
if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing local research pack: $file" }
$selection = @()
if ($Profile -or $Plan -or $Lock -or $Source -or $Descriptor) {
    if ($Launch) { throw 'The launcher uses trusted Content or the offline reference catalog.' }
    if (!$Profile -or !$Plan -or !$Lock -or ([bool]$Source -xor [bool]$Descriptor)) {
        throw 'Supply Profile, Plan and Lock together. Supply Source and Descriptor as a pair.'
    }
    $selection += $Profile
    foreach ($path in @($Plan, $Lock, $Source, $Descriptor)) {
        if ($path) { $selection += $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($path) }
    }
}
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $id = [Guid]::NewGuid().ToString('N')
    $work = ".artifacts/research-$id"
    $shell = ".artifacts/shell-$id"
    $buildOptions = @()
    if ($Offline) { $buildOptions += '--no-restore' }
    if ($Launch) {
        if (-not (Get-Command python -ErrorAction SilentlyContinue)) { throw 'Python 3 is required for the local Laboratory.' }
        if (-not $Offline) { $selection += 'trusted' }
    }
    dotnet build src/World.GOV.Cli -c Release @buildOptions
    if ($LASTEXITCODE) { throw 'Release build failed.' }
    dotnet run --project src/World.GOV.Cli -c Release --no-build -- research preview $file $id @selection
    if ($LASTEXITCODE) { throw 'Research selection failed.' }
    if ($Launch) {
        dotnet build src/World.GOV.Mcp -c Release @buildOptions
        if ($LASTEXITCODE) { throw 'MCP build failed.' }
        python -B scripts/engineering.py --data $work
        if ($LASTEXITCODE) { throw 'Local Engineering projection failed.' }
    }
    dotnet publish src/World.GOV.Web -c Release -o $shell @buildOptions
    if ($LASTEXITCODE) { throw 'Static assembly failed.' }

    $site = New-Item -ItemType Directory -Path "$shell/preview"
    foreach ($item in Get-ChildItem -LiteralPath "$shell/wwwroot" -Force) {
        if ($item.Name -ne 'data') {
            Copy-Item -LiteralPath $item.FullName -Destination $site.FullName -Recurse
        }
    }
    Copy-Item -LiteralPath $work -Destination "$($site.FullName)/data" -Recurse
    Copy-Item -LiteralPath "$($site.FullName)/index.html" -Destination "$($site.FullName)/404.html"
    if ($Launch) {
        $options = @()
        if ($NoBrowser) { $options += '--no-browser' }
        python -B scripts/serve-laboratory.py $site.FullName $Port @options
        if ($LASTEXITCODE) { throw 'Laboratory server stopped with an error.' }
    } else {
        Write-Host "Local preview only. Serve this directory on loopback at / and open /laboratory."
        Write-Output $site.FullName
    }
}
finally {
    Pop-Location
}
