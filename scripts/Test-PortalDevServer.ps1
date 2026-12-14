#Requires -Version 7.4
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
try {
    $listener.Start()
    $portalUrl = "http://127.0.0.1:$($listener.LocalEndpoint.Port)"
} finally {
    $listener.Stop()
}

function Get-PortalResponse([string]$Path) {
    Invoke-WebRequest -Uri "$portalUrl$Path" -NoProxy -TimeoutSec 3 -MaximumRedirection 0
}

$server = [Diagnostics.Process]::new()
$server.StartInfo.FileName = (Get-Command dotnet -CommandType Application | Select-Object -First 1).Source
$server.StartInfo.WorkingDirectory = $repoRoot
$server.StartInfo.UseShellExecute = $false
$server.StartInfo.CreateNoWindow = $true
$server.StartInfo.RedirectStandardOutput = $true
$server.StartInfo.RedirectStandardError = $true
foreach ($argument in @('run', '--project', 'src/World.GOV.Web', '--configuration', 'Release', '--no-restore', '--launch-profile', 'http', '--urls', $portalUrl)) {
    $server.StartInfo.ArgumentList.Add($argument)
}

$started = $false
$passed = $false
try {
    $started = $server.Start()
    if (-not $started) { throw 'Could not start the Blazor development server.' }
    $stdout = $server.StandardOutput.ReadToEndAsync()
    $stderr = $server.StandardError.ReadToEndAsync()

    $timer = [Diagnostics.Stopwatch]::StartNew()
    do {
        if ($server.HasExited) { throw "The development server exited with code $($server.ExitCode)." }
        try {
            $shellResponse = Get-PortalResponse '/'
            break
        } catch {
            if ($timer.Elapsed.TotalSeconds -ge 60) { throw "The development server did not respond within 60 seconds. $_" }
            Start-Sleep -Milliseconds 250
        }
    } while ($true)

    if ($shellResponse.StatusCode -ne 200 -or $shellResponse.Content -cnotmatch '<base href="/"\s*/>' -or
        $shellResponse.Content -cnotmatch '<script\b[^>]*\bsrc="(?<script>_framework/blazor\.webassembly(?:\.[^"/]+)?\.js)"') {
        throw 'The home page did not return the Blazor application shell and boot script reference.'
    }
    $boot = Get-PortalResponse "/$($Matches.script)"
    if ($shellResponse.Content -cnotmatch '<link\b[^>]*\bhref="(?<style>css/app\.css\?v=[0-9]+(?:\.[0-9]+)*)"') {
        throw 'The home page did not reference the versioned stylesheet.'
    }
    $css = Get-PortalResponse "/$($Matches.style)"
    $data = Get-PortalResponse '/data/manifest.json'
    $datasets = (ConvertFrom-Json -InputObject $data.Content).datasets
    if ($boot.StatusCode -ne 200 -or $boot.RawContentLength -eq 0 -or $boot.Headers['Content-Type'] -notmatch 'javascript') {
        throw 'The Blazor boot script was missing or had an unexpected media type.'
    }
    if ($css.StatusCode -ne 200 -or $css.RawContentLength -eq 0 -or $css.Headers['Content-Type'] -notmatch '^text/css') {
        throw 'The portal stylesheet was missing or had an unexpected media type.'
    }
    if ($data.StatusCode -ne 200 -or $data.Headers['Content-Type'] -notmatch '^application/json' -or
        'countries.json' -notin $datasets) {
        throw 'The exported portal data manifest was missing or invalid.'
    }
    $deepLink = Get-PortalResponse '/country/DK'
    if ($deepLink.StatusCode -ne 200 -or $deepLink.Content -cne $shellResponse.Content) {
        throw 'The development server did not serve the application shell for a direct country link.'
    }
    if ('catalog/territorial-registry.json' -in $datasets) {
        $assetManifest = Join-Path $repoRoot 'src/World.GOV.Web/bin/Release/net10.0/World.GOV.Web.staticwebassets.endpoints.json'
        $assetRoutes = (Get-Content -Raw -LiteralPath $assetManifest | ConvertFrom-Json).Endpoints.Route
        if ('data/catalog/territorial-registry.json' -notin $assetRoutes -or
            'data/catalog/territorial-reference.geojson' -notin $assetRoutes) {
            throw 'The build-time static asset manifest is missing the exported registry files.'
        }
        $registryLink = Get-PortalResponse '/registry?area=DEU'
        $registry = Get-PortalResponse '/data/catalog/territorial-registry.json'
        $geometry = Get-PortalResponse '/data/catalog/territorial-reference.geojson'
        $renderer = Get-PortalResponse '/js/territorial-map.js'
        $reader = [IO.StreamReader]::new($geometry.RawContentStream)
        try { $geometryType = (ConvertFrom-Json -InputObject $reader.ReadToEnd()).type }
        finally { $reader.Dispose() }
        if ($registryLink.Content -cne $shellResponse.Content -or
            (ConvertFrom-Json -InputObject $registry.Content).schemaVersion -ne 1 -or
            $geometryType -ne 'FeatureCollection' -or $renderer.Headers['Content-Type'] -notmatch 'javascript') {
            throw 'The development server did not serve the Territorial Registry route and assets.'
        }
        Write-Host 'Development server served the direct registry link, registry index, geometry and renderer.'
    }
    $graphIndex = $datasets | Where-Object { $_ -cmatch '^history/graph-v1/[0-9a-f]{64}/index\.json$' }
    if ($graphIndex) {
        $graphLink = Get-PortalResponse '/history/graph?node=Incident%3ADE-1990-001'
        $graphResponse = Get-PortalResponse "/data/$graphIndex"
        $graph = ConvertFrom-Json -InputObject $graphResponse.Content
        $bucket = Get-PortalResponse ("/data/" + $graphIndex.Replace('index.json', "nodes/$($graph.buckets[0]).json"))
        if ($graphLink.Content -cne $shellResponse.Content -or $graph.schemaVersion -ne 1 -or
            $bucket.Headers['Content-Type'] -notmatch '^application/json' -or
            -not (ConvertFrom-Json -InputObject $bucket.Content)) {
            throw 'The development server did not serve the historical graph route and assets.'
        }
        Write-Host 'Development server served the direct historical graph link, index and membership bucket.'
    }
    if ('history/compiler-v1' -in $datasets) {
        $compilerLink = Get-PortalResponse '/history/compiler?country=DK&at=1849-06-05'
        $museumLink = Get-PortalResponse '/museum?exhibit=june-constitution'
        $compilerInput = Get-PortalResponse '/data/history/compiler-v1/DK.json'
        $compiler = ConvertFrom-Json -InputObject $compilerInput.Content
        if ($compilerLink.Content -cne $shellResponse.Content -or $museumLink.Content -cne $shellResponse.Content -or
            $compilerInput.Headers['Content-Type'] -notmatch '^application/json' -or
            $compiler.schemaVersion -ne 1 -or $compiler.countryId -cne 'DK') {
            throw 'The development server did not serve the historical compiler route and country data.'
        }
        Write-Host 'Development server served the direct museum and historical compiler links and the shared country input.'
    }
    if ('civilizational-library.json' -in $datasets) {
        $libraryLink = Get-PortalResponse '/history/library?id=ACH-DK-SUFFRAGE'
        $library = Get-PortalResponse '/data/civilizational-library.json'
        if ($libraryLink.Content -cne $shellResponse.Content -or
            $library.Headers['Content-Type'] -notmatch '^application/json' -or
            (ConvertFrom-Json -InputObject $library.Content).schemaVersion -ne 1) {
            throw 'The development server did not serve the library.'
        }
        Write-Host 'Development server served the library and its deep link.'
    }
    if ('fictional-register.json' -in $datasets) {
        $registerLink = Get-PortalResponse '/government/bugs?id=GOV-VULN-0001'
        $register = Get-PortalResponse '/data/fictional-register.json'
        if ($registerLink.Content -cne $shellResponse.Content -or
            $register.Headers['Content-Type'] -notmatch '^application/json' -or
            (ConvertFrom-Json -InputObject $register.Content).classification -cne 'Fictional') {
            throw 'The development server did not serve the fictional register.'
        }
        Write-Host 'Development server served the fictional register and its deep link.'
    }

    if ('postmortems/index.json' -in $datasets) {
        $postmortemLink = Get-PortalResponse '/history/postmortems?report=DE-PM-2020-BER&compare=DK-PM-1915-SUFFRAGE'
        $postmortemIndex = Get-PortalResponse '/data/postmortems/index.json'
        $postmortem = Get-PortalResponse '/data/postmortems/DE-PM-2020-BER.json'
        if ($postmortemLink.Content -cne $shellResponse.Content -or
            $postmortem.Headers['Content-Type'] -notmatch '^application/json' -or
            (ConvertFrom-Json -InputObject $postmortemIndex.Content).schemaVersion -ne 1 -or
            (ConvertFrom-Json -InputObject $postmortem.Content).entry.id -cne 'DE-PM-2020-BER') {
            throw 'The development server did not serve the postmortem route and datasets.'
        }
        Write-Host 'Development server served the postmortem comparison link, directory and one report.'
    }
    if ($server.HasExited) { throw 'The development server stopped during the asset checks.' }

    $passed = $true
} finally {
    try {
        if ($started) {
            if (-not $server.HasExited) { $server.Kill($true) }
            if (-not $server.WaitForExit(5000)) { throw 'The development server did not terminate within five seconds.' }
            if (-not $passed) {
                if ($stdout.Wait(1000)) { Write-Host $stdout.Result }
                if ($stderr.Wait(1000)) { Write-Host $stderr.Result }
            }
        }
    } finally {
        $server.Dispose()
    }
}

Write-Host 'Development server served the application shell, boot script, stylesheet, data manifest and direct country link.'
