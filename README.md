# DiskTree

Zeigt den Speicherplatz eines Laufwerks oder Ordners als Baum – ähnlich wie TreeSize.

![Symbol](src/DiskTree/Assets/DiskTree.png)

## Funktionen

- Baum mit Größe, **belegt auf Platte** (`GetCompressedFileSize`, auf ganze Cluster aufgerundet) und Anteil als Balken
- Balken umschaltbar: Anteil nach Größe oder nach belegtem Platz
- Größte Dateien und Platz je Dateityp für den gewählten Ordner
- Paralleler Scan über alle Ebenen (C:\ mit rund 1 Mio. Dateien in etwa 10–12 s)
- Fluent-Design mit Hell, Dunkel oder wie Windows; Symbole aus dem Explorer
- Kontextmenü: im Explorer zeigen, Pfad kopieren, Ordner neu scannen

Junctions und symbolische Links werden angezeigt, aber nicht verfolgt – sonst zählte ihr Inhalt doppelt.

## Installieren

`DiskTree-<Version>-x64.msi` installiert je Benutzer nach `%LOCALAPPDATA%\Programs\DiskTree`
und legt einen Eintrag im Startmenü an. Adminrechte sind nicht nötig.

Voraussetzung: [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64).

## Bauen

Benötigt das .NET 10 SDK. WiX 5 kommt beim Bauen als NuGet-Paket.

```powershell
.\build-msi.ps1                  # Version aus src\DiskTree\DiskTree.csproj
.\build-msi.ps1 -Version 1.1.0
```

Ergebnis: `artifacts\DiskTree-<Version>-x64.msi`. Zum Entwickeln genügt
`dotnet run --project src\DiskTree`.

## Symbol

Das Symbol wird gezeichnet, nicht gemalt. Nach einer Änderung in `tools\IconGen\Program.cs`:

```powershell
dotnet run --project tools\IconGen -- src\DiskTree\Assets
```

## Aufbau

| Pfad | Inhalt |
|---|---|
| `src/DiskTree` | WPF-App (.NET 10) |
| `installer` | WiX-Projekt für das MSI |
| `tools/IconGen` | erzeugt `DiskTree.ico` und `DiskTree.png` |
| `build-msi.ps1` | veröffentlicht die App und baut das MSI |
