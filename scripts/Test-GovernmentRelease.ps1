[CmdletBinding()]
param([switch]$SkipTests)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    function Invoke-Dotnet([string[]]$Arguments) {
        & dotnet @Arguments
        if ($LASTEXITCODE -ne 0) { throw "dotnet failed with exit code $LASTEXITCODE" }
    }
    $output = '.artifacts/release-rehearsal'
    $state = "$output/canonical-state.json"
    Invoke-Dotnet -Arguments @('build', 'World.GOV.sln', '--configuration', 'Release')
    if (-not $SkipTests) { Invoke-Dotnet -Arguments @('test', 'World.GOV.sln', '--configuration', 'Release', '--no-build') }
    $cli = @('run', '--project', 'src/World.GOV.Cli', '--configuration', 'Release', '--no-build', '--')
    Invoke-Dotnet -Arguments ($cli + @('validate'))
    Invoke-Dotnet -Arguments ($cli + @('government', 'state', 'initialize-canonical', '--state', $state))
    $before = (Get-FileHash -LiteralPath $state -Algorithm SHA256).Hash
    Invoke-Dotnet -Arguments ($cli + @('government', 'state', 'initialize-canonical', '--state', $state))
    if ((Get-FileHash -LiteralPath $state -Algorithm SHA256).Hash -ne $before) { throw 'Initialization was not idempotent.' }
    Invoke-Dotnet -Arguments ($cli + @('government', 'state', 'backup', '--state', $state, '--output', "$output/archive"))
    $restored = "$output/restored-$([Guid]::NewGuid().ToString('N')).json"
    Invoke-Dotnet -Arguments ($cli + @('government', 'state', 'restore', '--archive', "$output/archive", '--state', $restored))
    Invoke-Dotnet -Arguments ($cli + @('export', '--government-state', $restored, '--output', 'src/World.GOV.Web/wwwroot/data', '--build-status', 'succeeded'))
    Invoke-Dotnet -Arguments @('publish', 'src/World.GOV.Web/World.GOV.Web.csproj', '--configuration', 'Release', '--no-restore', '--output', "$output/web")
    $site = "$output/web/wwwroot"
    $index = Join-Path $site 'index.html'
    $html = [IO.File]::ReadAllText((Join-Path $repoRoot $index)).Replace('<base href="/" />', '<base href="/World.GOV/" />')
    if (-not $html.Contains('<base href="/World.GOV/" />') -or -not (Test-Path "$site/_framework")) { throw 'Published Blazor base path or framework missing.' }
    [IO.File]::WriteAllText((Join-Path $repoRoot $index), $html)
    foreach ($asset in "$index.br", "$index.gz") {
        if (Test-Path -LiteralPath $asset) { Remove-Item -LiteralPath $asset }
    }
    Copy-Item -LiteralPath $index -Destination "$site/404.html"
    Invoke-Dotnet -Arguments ($cli + @('government', 'verify-publication', '--state', $restored, '--data', "$site/data"))
    Write-Host "Verified dormant canonical initialization, idempotence, archive restore and static publication: $site"
} finally { Pop-Location }
