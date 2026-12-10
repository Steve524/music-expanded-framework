param(
    [string]$Destination,
    [string]$Dotnet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
if (!$Destination) {
    $Destination = Join-Path $repo ('dist/Workshop-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
}
$Destination = [System.IO.Path]::GetFullPath($Destination)
if (Test-Path -LiteralPath $Destination) {
    throw "Destination already exists; choose a new directory: $Destination"
}

Push-Location $repo
try {
    & $Dotnet build --configuration Release
    if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }

    $preview = Join-Path $repo 'Branding/workshop-thumbnail.png'
    if ((Get-Item -LiteralPath $preview).Length -ge 1000000) {
        throw 'Workshop preview must be under 1 MB.'
    }

    New-Item -ItemType Directory -Path (Join-Path $Destination 'About') -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $repo 'About/About.xml') -Destination (Join-Path $Destination 'About/About.xml')
    Copy-Item -LiteralPath $preview -Destination (Join-Path $Destination 'About/Preview.png')
    foreach ($folder in @('1.3', '1.4', '1.5', '1.7', 'Patches', 'Languages')) {
        $source = Join-Path $repo $folder
        if (Test-Path -LiteralPath $source) {
            Copy-Item -LiteralPath $source -Destination $Destination -Recurse
        }
    }
    New-Item -ItemType Directory -Path (Join-Path $Destination 'Branding') | Out-Null
    Get-ChildItem -LiteralPath (Join-Path $repo 'Branding') -Filter '*.png' -File |
        Copy-Item -Destination (Join-Path $Destination 'Branding')
    foreach ($file in @('loadFolders.xml', 'README.md')) {
        Copy-Item -LiteralPath (Join-Path $repo $file) -Destination $Destination
    }

    $sourceIdPath = Join-Path $repo 'About/PublishedFileId.txt'
    if (Test-Path -LiteralPath $sourceIdPath) {
        $publishedId = (Get-Content -LiteralPath $sourceIdPath -Raw).Trim()
        if ($publishedId -eq '2891663812') { throw 'Refusing to stage the upstream Workshop ID.' }
        if ($publishedId -notmatch '^\d+$') { throw 'Invalid Workshop item ID.' }
        Copy-Item -LiteralPath $sourceIdPath -Destination (Join-Path $Destination 'About/PublishedFileId.txt')
    }
    foreach ($version in @('1.5', '1.7')) {
        $assemblies = Join-Path $Destination "$version/Assemblies"
        $dlls = @(Get-ChildItem -LiteralPath $assemblies -Filter '*.dll' -File)
        if ($dlls.Count -ne 1 -or $dlls[0].Name -ne 'MusicExpanded.dll') {
            throw "Unexpected DLLs in $assemblies"
        }
    }
    Write-Output "Prepared local package: $Destination"
    Write-Output 'No upload performed. Publishing is a separate, explicitly authorized action.'
} finally {
    Pop-Location
}
