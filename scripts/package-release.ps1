# Builds the release zip into dist\EmilyIsAwayAccess.zip.
# Usage (from the repo root):
#   powershell -ExecutionPolicy Bypass -File scripts\package-release.ps1
# The zip mirrors the game folder, so extracting it into the game folder installs the mod
# (BepInEx 5 x86 itself is installed separately, by the installer or by hand):
#   BepInEx/plugins/EmilyIsAwayAccess/EmilyIsAwayAccess.dll, prism.dll, Prism/** (licences)
#   BepInEx/config/BepInEx.cfg   (starts BepInEx from the game's loading screen; see DEVELOPING.md)
#   EmilyIsAwayAccess-README.md, EmilyIsAwayAccess-CHANGELOG.md

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

# SkipDeploy: a release build shouldn't touch the local game install.
# DevTools=false: never ship the private test driver, even on a machine that has it.
$out = Join-Path $root "src\EmilyIsAwayAccess\bin\ReleasePackage"
dotnet build src\EmilyIsAwayAccess -c Release -p:SkipDeploy=true -p:DevTools=false -o $out
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$plugin = "BepInEx/plugins/EmilyIsAwayAccess"
# Source path (relative to the repo root) -> path inside the zip.
$files = [ordered]@{
    "src\EmilyIsAwayAccess\bin\ReleasePackage\EmilyIsAwayAccess.dll" = "$plugin/EmilyIsAwayAccess.dll"
    "prism\prism.dll"                                              = "$plugin/prism.dll"
    "prism\LICENSE"                                                = "$plugin/Prism/LICENSE"
    "prism\NOTICE"                                                 = "$plugin/Prism/NOTICE"
    "game\BepInEx.cfg"                                             = "BepInEx/config/BepInEx.cfg"
    "README.md"                                                    = "EmilyIsAwayAccess-README.md"
    "CHANGELOG.md"                                                 = "EmilyIsAwayAccess-CHANGELOG.md"
}
$folders = [ordered]@{
    "prism\LICENSES" = "$plugin/Prism/LICENSES"
}

$dist = Join-Path $root "dist"
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$zip = Join-Path $dist "EmilyIsAwayAccess.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }

# Write entries with forward slashes (Windows PowerShell's ZipFile writes backslashes).
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($source in $files.Keys) {
        $full = Join-Path $root $source
        if (-not (Test-Path $full)) { throw "Missing release file: $full" }
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $full, $files[$source]) | Out-Null
    }
    foreach ($source in $folders.Keys) {
        $full = Join-Path $root $source
        if (-not (Test-Path $full)) { throw "Missing release folder: $full" }
        foreach ($item in Get-ChildItem $full -Recurse -File) {
            $name = $folders[$source] + "/" + $item.FullName.Substring($full.Length + 1).Replace([char]92, [char]47)
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $item.FullName, $name) | Out-Null
        }
    }
} finally {
    $archive.Dispose()
}
Remove-Item $out -Recurse -Force
Write-Host "Built: $zip"
