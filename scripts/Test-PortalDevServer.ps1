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
foreach ($argument in @('run', '--project', 'src/World.GOV.Web', '--configuration', 'Release', '--no-build', '--launch-profile', 'http', '--urls', $portalUrl)) {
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
            if ($timer.Elapsed.TotalSeconds -ge 30) { throw "The development server did not respond within 30 seconds. $_" }
            Start-Sleep -Milliseconds 250
        }
    } while ($true)

    if ($shellResponse.StatusCode -ne 200 -or $shellResponse.Content -cnotmatch '<base href="/"\s*/>' -or
        $shellResponse.Content -cnotmatch '<script\b[^>]*\bsrc="(?<script>_framework/blazor\.webassembly(?:\.[^"/]+)?\.js)"') {
        throw 'The home page did not return the Blazor application shell and boot script reference.'
    }
    $boot = Get-PortalResponse "/$($Matches.script)"
    $css = Get-PortalResponse '/css/app.css?v=2'
    $data = Get-PortalResponse '/data/manifest.json'
    if ($boot.StatusCode -ne 200 -or $boot.RawContentLength -eq 0 -or $boot.Headers['Content-Type'] -notmatch 'javascript') {
        throw 'The Blazor boot script was missing or had an unexpected media type.'
    }
    if ($css.StatusCode -ne 200 -or $css.RawContentLength -eq 0 -or $css.Headers['Content-Type'] -notmatch '^text/css') {
        throw 'The portal stylesheet was missing or had an unexpected media type.'
    }
    if ($data.StatusCode -ne 200 -or $data.Headers['Content-Type'] -notmatch '^application/json' -or
        'countries.json' -notin (ConvertFrom-Json -InputObject $data.Content).datasets) {
        throw 'The exported portal data manifest was missing or invalid.'
    }
    $deepLink = Get-PortalResponse '/country/DK'
    if ($deepLink.StatusCode -ne 200 -or $deepLink.Content -cne $shellResponse.Content) {
        throw 'The development server did not serve the application shell for a direct country link.'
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
