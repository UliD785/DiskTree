# Baut DiskTree und das MSI. Ergebnis: artifacts\DiskTree-<Version>-x64.msi
# Aufruf: .\build-msi.ps1            (Version aus src\DiskTree\DiskTree.csproj)
#         .\build-msi.ps1 -Version 1.1.0
param([string]$Version)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$dotnet = 'dotnet'
if (-not (Get-Command $dotnet -ErrorAction SilentlyContinue)) { $dotnet = 'C:\Program Files\dotnet\dotnet.exe' }

if (-not $Version) {
    $Version = ([xml](Get-Content "$root\src\DiskTree\DiskTree.csproj")).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
}
$publish = Join-Path $root 'artifacts\publish\'
Remove-Item $publish -Recurse -Force -ErrorAction SilentlyContinue

& $dotnet publish "$root\src\DiskTree\DiskTree.csproj" -c Release -o $publish -p:Version=$Version
if ($LASTEXITCODE) { throw "Veroeffentlichen fehlgeschlagen ($LASTEXITCODE)" }

& $dotnet build "$root\installer\DiskTree.Installer.wixproj" -c Release -p:Version=$Version -p:PublishDir=$publish -o "$root\artifacts"
if ($LASTEXITCODE) { throw "MSI-Bau fehlgeschlagen ($LASTEXITCODE)" }

$msi = Join-Path $root "artifacts\DiskTree-$Version-x64.msi"
if (-not (Test-Path $msi)) { throw "MSI fehlt: $msi" }
Get-Item $msi | Select-Object FullName, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 2) } }
