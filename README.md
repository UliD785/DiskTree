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
- **WSL-Monitor**: Live-Auslastung der WSL-2-VM, jede Sekunde aktualisiert – Gesamt-CPU und jeder virtuelle
  Prozessor mit Typ und Takt, zugeordneter und belegter Arbeitsspeicher samt Swap, Festplatte der gewählten
  Distribution mit Lese- und Schreibrate, jeweils als Verlauf der letzten Minute. Gemessen wird mit einem
  kleinen Prozess in einer bereits laufenden Distribution (liest `/proc`); gestartet wird nur auf Knopfdruck.
  Prozessoren, Arbeitsspeicher und Swap lassen sich einstellen (`.wslconfig`, mit Sicherung; wirksam nach
  „WSL neu starten“), die maximale Größe der virtuellen Festplatte über `wsl --manage --resize`.
- **Arbeitsspeicher**: Aufteilung des physischen Speichers in Prozesse, Kernel-Pools, geänderte Seiten,
  gemeinsam genutzten Speicher, Standby und frei – die Teile ergeben zusammen den eingebauten Speicher.
  Darunter die Prozessgruppen mit privatem Arbeitssatz, Arbeitssatz und Private Bytes. **Verwaiste Prozesse**:
  Programme aus einer einstellbaren Liste (node, powershell, pwsh, conhost, cmd, python, uv, npx), deren
  Elternprozess beendet ist oder deren Eltern-PID inzwischen einem jüngeren Prozess gehört; als Hinweis
  außerdem lange ruhige Kinder von Claude. Zunächst nur Anzeige; beendet wird nur Ausgewähltes nach
  Bestätigung, als ganzer Baum (`taskkill /T`, `/F` erst wenn nötig), nach erneuter Prüfung von PID und
  Startzeit. Nie: Dienste (Session 0), Systemprozesse, Prozesse anderer Konten und DiskTree selbst samt seinen
  Vorfahren. Jede Aktion steht in `%LOCALAPPDATA%\DiskTree\process-actions.log` (ohne Befehlszeilen). Dazu
  Hinweise: große WSL-VM (mit „WSL herunterfahren“), fehlendes `memory=`-Limit in `.wslconfig`, Auslagerung.
  **Kernel-Pools**: Belegung je Pool-Tag (ohne Administratorrechte), mit Bedeutung bekannter Kernel-Tags und
  „Treiber zuordnen“ – sucht in `ntoskrnl.exe` und `System32\drivers` nach dem Code, der das Tag belegt.
  Die Prozessgruppen zeigen die offenen Handles; auffällig große Tags und Handle-Zahlen erscheinen als Hinweis.
- (i) mit Erklärung bei NuGet-, npm- und pip-Cache und bei WSL: was ist das, was passiert beim Löschen, Risiken.
- Fenster im Stil von Outlook (neu): eigene Titelleiste mit Laufwerkswahl in der Mitte, Befehlsleiste,
  abgesetzte Inhaltsfläche, eigene Dialoge statt der Windows-Standardfenster.
- **Info**-Fenster mit Version, Hersteller, Lizenz und allen Komponenten Dritter.
- **Updates**: Beim Start fragt DiskTree im Hintergrund bei GitHub nach dem neuesten Release
  (`api.github.com`, sonst wird nichts gesendet). Ist es neuer, erscheint eine Leiste mit „Installieren“,
  „Neuerungen“ und „Diese Version überspringen“. Installiert wird `DiskTree-Setup.exe` aus dem Release,
  nur wenn seine SHA-256-Prüfsumme zu `SHA256SUMS.txt` passt; danach startet DiskTree neu.
  Abschalten und von Hand suchen im Zahnrad-Menü.

## Lizenz

DiskTree steht unter der [MIT-Lizenz](LICENSE). Komponenten Dritter und ihre Lizenzen (WiX Toolset: MS-RL,
.NET/WPF: MIT) stehen in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt); beide Dateien liegen auch im
Installationsordner und sind im Programm unter „Info“ lesbar.

Junctions und symbolische Links werden angezeigt, aber nicht verfolgt – sonst zählte ihr Inhalt doppelt.

## Installieren

Drei Wege, alle installieren dasselbe Setup aus dem [neuesten Release](https://github.com/UliD785/DiskTree/releases/latest).
Windows 10/11, x64.

**PowerShell** – lädt das Setup, prüft die SHA-256-Prüfsumme und installiert ohne Rückfragen:

```powershell
irm https://raw.githubusercontent.com/UliD785/DiskTree/main/install.ps1 | iex
```

**curl** (Eingabeaufforderung `cmd`; `curl.exe` gehört zu Windows 10/11):

```bat
curl -fsSLo "%TEMP%\DiskTree-Setup.exe" https://github.com/UliD785/DiskTree/releases/latest/download/DiskTree-Setup.exe && "%TEMP%\DiskTree-Setup.exe" /passive
```

Prüfsummen aller Dateien stehen im Release in `SHA256SUMS.txt`.

**npm** – Paket [`disktree-win`](https://www.npmjs.com/package/disktree-win), bringt das Setup der
gleichen Version mit, prüft es und startet DiskTree danach:

```powershell
npx disktree-win
```

Oder als Befehl dauerhaft: `npm install -g disktree-win`, dann `disktree` (`--install` nur installieren,
`--force` Setup erneut ausführen). Das Paket führt bei `npm install` nichts aus.

Das Setup ist nicht signiert; Windows SmartScreen kann deshalb beim ersten Start warnen
(„Weitere Informationen“ › „Trotzdem ausführen“). Deinstallieren über Einstellungen › Apps.

### Setup von Hand

Am einfachsten mit **`DiskTree-Setup-<Version>.exe`**: Fehlt die .NET 10 Desktop Runtime (x64),
lädt das Setup sie bei Microsoft und installiert sie mit (dafür fragt Windows nach Adminrechten).
Danach installiert es DiskTree.

`DiskTree-<Version>-x64.msi` allein installiert je Benutzer nach `%LOCALAPPDATA%\Programs\DiskTree`
und legt einen Eintrag im Startmenü an, ohne Adminrechte. Ohne .NET 10 bricht es mit einem Hinweis ab.

## Bauen

Benötigt das .NET 10 SDK. WiX 5 kommt beim Bauen als NuGet-Paket.

```powershell
.\build-msi.ps1                  # Version aus src\DiskTree\DiskTree.csproj
.\build-msi.ps1 -Version 1.8.0
```

Ergebnis in `artifacts\`: `DiskTree-Setup-<Version>.exe`, `DiskTree-<Version>-x64.msi`, dazu für das Release
`DiskTree-Setup.exe` (fester Name für „latest“), `disktree-win-<Version>.tgz` (npm-Paket aus `npm\`) und
`SHA256SUMS.txt`. Veröffentlichen auf npm: `npm publish artifacts\disktree-win-<Version>.tgz`.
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
| `build-msi.ps1` | veröffentlicht die App und baut MSI, Setup und npm-Paket |
| `install.ps1` | Installation per `irm … \| iex` aus dem neuesten Release |
| `npm` | npm-Paket `disktree-win` (Setup und Version setzt `build-msi.ps1`) |
