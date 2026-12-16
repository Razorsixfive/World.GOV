# Assemble a private, standalone static tree. Never reuse the tracked web root for preview data.
param([Parameter(Mandatory)][string]$Pack)

$ErrorActionPreference = 'Stop'
$file = [IO.Path]::GetFullPath($Pack, (Get-Location).Path)
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $id = [Guid]::NewGuid().ToString('N')
    $work = ".artifacts/research-$id"
    $shell = ".artifacts/shell-$id"
    dotnet build src/World.GOV.Cli -c Release
    if ($LASTEXITCODE) { throw 'Release build failed.' }
    dotnet run --project src/World.GOV.Cli -c Release --no-build -- research preview $file $id
    if ($LASTEXITCODE) { throw 'Research selection failed.' }
    dotnet publish src/World.GOV.Web -c Release -o $shell
    if ($LASTEXITCODE) { throw 'Static assembly failed.' }

    $site = New-Item -ItemType Directory -Path "$shell/preview"
    foreach ($item in Get-ChildItem -LiteralPath "$shell/wwwroot" -Force) {
        if ($item.Name -ne 'data') {
            Copy-Item -LiteralPath $item.FullName -Destination $site.FullName -Recurse
        }
    }
    Copy-Item -LiteralPath $work -Destination "$($site.FullName)/data" -Recurse
    Copy-Item -LiteralPath "$($site.FullName)/index.html" -Destination "$($site.FullName)/404.html"
    Write-Host "Local preview only. Serve this directory on loopback at / and open /laboratory."
    Write-Output $site.FullName
}
finally {
    Pop-Location
}
