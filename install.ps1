# Installiert oder aktualisiert DiskTree aus dem neuesten GitHub-Release.
# Aufruf:  irm https://raw.githubusercontent.com/UliD785/DiskTree/main/install.ps1 | iex
# Laedt DiskTree-Setup.exe, prueft die SHA-256-Pruefsumme aus SHA256SUMS.txt und
# installiert ohne Rueckfragen (nur Fortschritt). Installiert bei Bedarf die .NET 10 Desktop Runtime.
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$base = 'https://github.com/UliD785/DiskTree/releases/latest/download'
$dir = Join-Path $env:TEMP ('DiskTree-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $dir | Out-Null
try {
    $setup = Join-Path $dir 'DiskTree-Setup.exe'
    Write-Host 'DiskTree: lade Setup ...'
    Invoke-WebRequest "$base/DiskTree-Setup.exe" -OutFile $setup -UseBasicParsing
    # Als Datei laden: GitHub liefert sie als Binaerdatei, PowerShell 5.1 gaebe sonst Bytes statt Text
    $sumsFile = Join-Path $dir 'SHA256SUMS.txt'
    Invoke-WebRequest "$base/SHA256SUMS.txt" -OutFile $sumsFile -UseBasicParsing
    $sums = [IO.File]::ReadAllText($sumsFile)
    $expected = ($sums -split "`n" | Where-Object { $_ -match '\s\*?DiskTree-Setup\.exe\s*$' } | Select-Object -First 1) -replace '\s.*$', ''
    $actual = (Get-FileHash $setup -Algorithm SHA256).Hash
    if (-not $expected -or $actual -ne $expected.Trim().ToUpperInvariant()) {
        throw "Pruefsumme stimmt nicht (erwartet '$expected', erhalten '$actual'). Abbruch."
    }
    Write-Host 'DiskTree: installiere ...'
    $p = Start-Process $setup -ArgumentList '/passive', '/norestart' -Wait -PassThru
    if ($p.ExitCode -notin 0, 3010) { throw "Setup endete mit Code $($p.ExitCode)." }
    $exe = Join-Path $env:LOCALAPPDATA 'Programs\DiskTree\DiskTree.exe'
    Write-Host "DiskTree ist installiert: $exe"
    if (Test-Path $exe) { Start-Process $exe }
}
finally {
    Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue
}
