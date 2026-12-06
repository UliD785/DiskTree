# Baut DiskTree, das MSI und das Setup.
# Ergebnis: artifacts\DiskTree-<Version>-x64.msi und artifacts\DiskTree-Setup-<Version>.exe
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

# --no-incremental: WiX merkt geaenderte Version/DefineConstants sonst nicht und liefert das alte MSI
& $dotnet build --no-incremental "$root\installer\DiskTree.Installer.wixproj" -c Release -p:Version=$Version -p:PublishDir=$publish -o "$root\artifacts"
if ($LASTEXITCODE) { throw "MSI-Bau fehlgeschlagen ($LASTEXITCODE)" }

$msi = Join-Path $root "artifacts\DiskTree-$Version-x64.msi"
if (-not (Test-Path $msi)) { throw "MSI fehlt: $msi" }

# Setup.exe: installiert bei Bedarf die .NET 10 Desktop Runtime und dann das MSI
& $dotnet build --no-incremental "$root\bundle\DiskTree.Bundle.wixproj" -c Release -p:Version=$Version -p:MsiPath=$msi -o "$root\artifacts"
if ($LASTEXITCODE) { throw "Setup-Bau fehlgeschlagen ($LASTEXITCODE)" }
$setup = Join-Path $root "artifacts\DiskTree-Setup-$Version.exe"
if (-not (Test-Path $setup)) { throw "Setup fehlt: $setup" }

Get-Item $setup, $msi | Select-Object FullName, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 2) } }

# ---------- Release-Dateien: fester Name fuer "latest", Pruefsummen, npm-Paket ----------
$art = Join-Path $root 'artifacts'
$stable = Join-Path $art 'DiskTree-Setup.exe'
Copy-Item $setup $stable -Force

$npmStage = Join-Path $art 'npm'
Remove-Item $npmStage -Recurse -Force -ErrorAction SilentlyContinue
Copy-Item (Join-Path $root 'npm') $npmStage -Recurse
New-Item -ItemType Directory -Path (Join-Path $npmStage 'setup') -Force | Out-Null
Copy-Item $setup (Join-Path $npmStage 'setup\DiskTree-Setup.exe')
(Get-FileHash $setup -Algorithm SHA256).Hash.ToLowerInvariant() | Set-Content (Join-Path $npmStage 'setup\SHA256') -Encoding ascii -NoNewline
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $npmStage 'LICENSE')
Copy-Item (Join-Path $root 'THIRD-PARTY-NOTICES.txt') $npmStage
Push-Location $npmStage
try {
    & npm pkg set "version=$Version" | Out-Null
    $tgzName = (& npm pack --pack-destination $art --silent | Select-Object -Last 1).Trim()
    if ($LASTEXITCODE) { throw "npm pack fehlgeschlagen ($LASTEXITCODE)" }
}
finally { Pop-Location }
$tgz = Join-Path $art $tgzName

# SHA256SUMS.txt im Format von sha256sum ("<hash> *<datei>") - liest install.ps1
$files = @($stable, $setup, $msi, $tgz)
($files | ForEach-Object { '{0} *{1}' -f (Get-FileHash $_ -Algorithm SHA256).Hash.ToLowerInvariant(), (Split-Path $_ -Leaf) }) -join "`n" |
    Set-Content (Join-Path $art 'SHA256SUMS.txt') -Encoding ascii

Get-Item $files | Select-Object Name, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 2) } }