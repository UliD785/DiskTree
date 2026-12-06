# DiskTree

Zeigt den Speicherplatz eines Laufwerks oder Ordners als Baum – ähnlich wie TreeSize.

![Symbol](src/DiskTree/Assets/DiskTree.png)

## Funktionen

- Baum mit Größe, **belegt auf Platte** (`GetCompressedFileSize`, auf ganze Cluster aufgerundet) und Anteil als Balken
- Balken umschaltbar: Anteil nach Größe oder nach belegtem Platz
- Größte Dateien und Platz je Dateityp für den gewählten Ordner
- Paralleler Scan über alle Ebenen (C:\ mit rund 1 Mio. Dateien in etwa 10–12 s)
- Fluent-Design mit Hell, Dunkel oder wie Windows; Symbole aus dem Explorer
- **Sprachen**: Deutsch, Englisch, Spanisch, Französisch, Italienisch – standardmäßig wie die
  Windows-Anzeigesprache (sonst Englisch), umschaltbar im Zahnrad-Menü der Titelleiste
  (dort auch Darstellung und Info). Zahlen, Datum und Einheiten folgen der gewählten Sprache.
- Kontextmenü: im Explorer zeigen, Pfad kopieren, Ordner neu scannen
- **Löschen** im Kontextmenü von Baum und Dateiliste: in den Papierkorb (`Entf`) oder endgültig
  (`Umschalt+Entf`), Ordner samt Inhalt, immer mit Rückfrage. Laufwerkswurzeln, Windows,
  Programme, Benutzer und das eigene Profil lassen sich nicht löschen; Verknüpfungen (Junctions)
  werden nur als Link entfernt, nie ihr Ziel.
- **Aufräumen**: Empfehlungen mit Größe – Temp-Dateien (älter als ein Tag), Papierkorb,
  Fehlerberichte, Absturzabbilder, Miniaturansichten, Shader-Caches, Windows-Update-Downloads,
  Browser-Caches, Entwickler-Caches (NuGet, npm, Yarn, pip, Gradle) und Hinweise zu Downloads,
  hiberfil.sys und Windows.old. Gelöscht wird nur, was angehakt ist; Dateien in Verwendung bleiben stehen.
  Die Größen erscheinen live, während gezählt wird; die Liste bleibt dabei bedienbar. Das Bereinigen
  zeigt einen Fortschrittsdialog und lässt sich abbrechen.
- **Erkannte Browser** (am Datenordner, je Kanal und Profil; ein laufender Browser wird übersprungen):
  Chromium-Familie – Chrome (Stable, Beta, Dev, Canary), Chromium, Edge (Stable, Beta, Dev, Canary),
  Brave (Stable, Beta, Nightly), Vivaldi, Opera, Opera GX, Opera Air, Arc, Yandex, Thorium, Avast,
  AVG, Epic, Comodo Dragon, Cốc Cốc, Cent; Gecko-Familie – Firefox, Waterfox, LibreWolf, Floorp,
  Zen, Mullvad, Pale Moon, SeaMonkey.
- **WSL**: zeigt je Distribution die virtuelle Festplatte (ext4.vhdx), ob Sparse an ist und – wenn die
  Distribution läuft – wie viel Komprimieren geschätzt freigibt (belegt unter Windows minus belegt in Linux).
  Sparse ein- und ausschalten und Komprimieren über `wsl --manage`; die Distribution wird dafür angehalten.
  Ältere WSL-Versionen ohne `--compact` komprimieren als Administrator über diskpart.
- (i) mit Erklärung bei NuGet-, npm- und pip-Cache und bei WSL: was ist das, was passiert beim Löschen, Risiken.
- Fenster im Stil von Outlook (neu): eigene Titelleiste mit Laufwerkswahl in der Mitte, Befehlsleiste,
  abgesetzte Inhaltsfläche, eigene Dialoge statt der Windows-Standardfenster.
- **Info**-Fenster mit Version, Hersteller, Lizenz und allen Komponenten Dritter.

## Lizenz

DiskTree steht unter der [MIT-Lizenz](LICENSE). Komponenten Dritter und ihre Lizenzen (WiX Toolset: MS-RL,
.NET/WPF: MIT) stehen in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt); beide Dateien liegen auch im
Installationsordner und sind im Programm unter „Info“ lesbar.

Junctions und symbolische Links werden angezeigt, aber nicht verfolgt – sonst zählte ihr Inhalt doppelt.

## Installieren

Am einfachsten mit **`DiskTree-Setup-<Version>.exe`**: Fehlt die .NET 10 Desktop Runtime (x64),
lädt das Setup sie bei Microsoft und installiert sie mit (dafür fragt Windows nach Adminrechten).
Danach installiert es DiskTree.

`DiskTree-<Version>-x64.msi` allein installiert je Benutzer nach `%LOCALAPPDATA%\Programs\DiskTree`
und legt einen Eintrag im Startmenü an, ohne Adminrechte. Ohne .NET 10 bricht es mit einem Hinweis ab.

## Bauen

Benötigt das .NET 10 SDK. WiX 5 kommt beim Bauen als NuGet-Paket.

```powershell
.\build-msi.ps1                  # Version aus src\DiskTree\DiskTree.csproj
.\build-msi.ps1 -Version 1.4.0
```

Ergebnis: `artifacts\DiskTree-Setup-<Version>.exe` und `artifacts\DiskTree-<Version>-x64.msi`.
Die Runtime-Version für das Setup steht in `bundle\Bundle.wxs`. Zum Entwickeln genügt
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
| `src/DiskTree/Strings*.cs` | Texte je Sprache; Quelle ist `StringsDe.cs`, neue Schlüssel dort zuerst |
| `installer` | WiX-Projekt für das MSI |
| `bundle` | WiX-Bundle für das Setup mit .NET-Runtime |
| `tools/IconGen` | erzeugt `DiskTree.ico` und `DiskTree.png` |
| `build-msi.ps1` | veröffentlicht die App und baut das MSI |
