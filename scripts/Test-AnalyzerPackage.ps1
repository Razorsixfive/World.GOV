[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$repo = Split-Path -Parent $PSScriptRoot
$work = Join-Path $repo ".artifacts/analyzer-package/$([Guid]::NewGuid().ToString('N'))"
$feed = Join-Path $work 'feed'
$consumer = Join-Path $work 'consumer'
$sample = 'samples/World.GOV.Analyzers.Sample'
$dll = 'World.GOV.Analyzers.dll'
New-Item -ItemType Directory -Path $feed, $consumer -Force | Out-Null

Push-Location $repo
try {
    dotnet pack src/World.GOV.Analyzers -c Release --no-restore -o $feed
    $package = Get-ChildItem -LiteralPath $feed -Filter '*.nupkg'
    if (@($package).Count -ne 1) { throw 'Expected a single local analyzer package.' }

    $zip = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $expected = @(
            '[Content_Types].xml', '_rels/.rels', 'World.GOV.Analyzers.nuspec', 'README.md', 'LICENSE',
            "analyzers/dotnet/cs/$dll", "$sample/.editorconfig", "$sample/Sample.cs",
            "$sample/World.GOV.Analyzers.Sample.csproj"
        )
        $files = $zip.Entries.FullName | Where-Object { $_ -notmatch '^package/services/metadata/core-properties/(nuget|[a-f0-9]+)\.psmdcp$' }
        if (Compare-Object $expected $files) { throw 'Unexpected analyzer package contents.' }

        $reader = [IO.StreamReader]::new($zip.GetEntry('World.GOV.Analyzers.nuspec').Open())
        try { [xml]$nuspec = $reader.ReadToEnd() } finally { $reader.Dispose() }
        $metadata = $nuspec.package.metadata
        if ($metadata.id -ne 'World.GOV.Analyzers' -or
            $metadata.license.type -ne 'file' -or $metadata.license.'#text' -ne 'LICENSE' -or
            $metadata.readme -ne 'README.md' -or $metadata.dependencies -or
            $metadata.developmentDependency -ne 'true' -or
            $metadata.repository.url -ne 'https://github.com/Razorsixfive/World.GOV.git') {
            throw 'Invalid analyzer package metadata.'
        }

        foreach ($entry in $zip.Entries | Where-Object { $_.FullName.StartsWith("$sample/") }) {
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $consumer $entry.Name))
        }
        $reader = [IO.StreamReader]::new($zip.GetEntry('LICENSE').Open())
        try {
            if ($reader.ReadToEnd() -cne [IO.File]::ReadAllText((Join-Path $repo 'LICENSE'))) {
                throw 'The packaged license differs from the repository license.'
            }
        } finally { $reader.Dispose() }
    } finally { $zip.Dispose() }

    Push-Location $consumer
    try {
        $packages = Join-Path $work 'packages'
        dotnet restore --source $feed --packages $packages -p:NuGetAudit=false
        $assets = Get-Content -Raw obj/project.assets.json | ConvertFrom-Json -AsHashtable
        $dependency = "World.GOV.Analyzers/$($metadata.version)"
        if ($assets.libraries.Count -ne 1 -or !$assets.libraries.Contains($dependency)) {
            throw 'The clean consumer resolved unexpected dependencies.'
        }

        function Assert-CompilerResult([string]$Name, [string]$ExpectedLevel, [switch]$AllowWarnings) {
            $sarif = "$Name.sarif"
            $arguments = @('--no-restore', '--no-incremental', "-p:ErrorLog=$sarif%2cversion=2.1")
            if ($AllowWarnings) { $arguments += '-p:TreatWarningsAsErrors=false' }
            dotnet build @arguments
            $log = Get-Content -LiteralPath $sarif -Raw | ConvertFrom-Json
            if ($log.version -ne '2.1.0') { throw 'Expected a SARIF 2.1 compiler log.' }
            $results = @($log.runs.results | Where-Object { $_.ruleId -eq 'GOV9001' })
            $rules = @($results | Where-Object { !$_.suppressions })
            if (!$ExpectedLevel) {
                if ($rules.Count) { throw "$Name produced an unexpected GOV9001." }
                return
            }
            if ($rules.Count -ne 1 -or $rules[0].level -ne $ExpectedLevel) {
                throw "$Name expected one $ExpectedLevel GOV9001. Found $($rules.Count)."
            }
            $location = $rules[0].locations[0].physicalLocation
            $expression = (Get-Content -LiteralPath Sample.cs)[$location.region.startLine - 1]
            if ($location.artifactLocation.uri -notmatch '(^|/)Sample\.cs$' -or
                !$expression.Contains('ResolveApplication()') -or
                $expression.Substring($location.region.startColumn - 1, 4) -cne 'true') {
                throw "$Name expected the diagnostic on the opt-in method's true token."
            }
            $suppressed = @($results | Where-Object { $_.suppressions.kind -contains 'inSource' })
            if ($suppressed.Count -ne 1 -or
                !(Get-Content -LiteralPath Sample.cs)[$suppressed[0].locations[0].physicalLocation.region.startLine - 1].Contains('ResolveExemptApplication()')) {
                throw "$Name expected the pragma to suppress the exempt method."
            }
        }

        Assert-CompilerResult 'default' 'note'
        if (Get-ChildItem bin -Recurse -File | Where-Object { $_.Name -match '^(World\.GOV\.Analyzers\.dll|Microsoft\.CodeAnalysis.*\.dll)$' }) {
            throw 'Analyzer assemblies leaked into the consumer runtime output.'
        }

        Add-Content -LiteralPath .editorconfig 'dotnet_diagnostic.GOV9001.severity = warning'
        Assert-CompilerResult 'configured-warning' 'warning' -AllowWarnings
        Set-Content -LiteralPath .editorconfig "root = true`n`n[*.cs]`ndotnet_diagnostic.GOV9001.severity = none"
        Assert-CompilerResult 'disabled' ''

        # A consumer that removes the package can still compile its source-defined marker.
        Set-Content -LiteralPath .editorconfig "root = true`n"
        $project = Get-Item World.GOV.Analyzers.Sample.csproj
        [xml]$projectXml = Get-Content -Raw $project.FullName
        $null = $projectXml.Project.RemoveChild($projectXml.Project.ItemGroup)
        $projectXml.Save($project.FullName)
        dotnet restore --source $feed --packages $packages -p:NuGetAudit=false
        Assert-CompilerResult 'without-package' ''
    } finally { Pop-Location }
    Write-Host "Verified the local analyzer package and clean consumer: $work"
} finally { Pop-Location }
