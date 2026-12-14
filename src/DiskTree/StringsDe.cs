namespace DiskTree;

/// <summary>Deutsche Texte - Quelle fuer alle anderen Sprachen. Platzhalter {0}, {1} ... wie string.Format.</summary>
internal static class StringsDe
{
    public static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>
    {
        // ---------- Formate ----------
        ["Fmt.Units"] = "B|KB|MB|GB|TB|PB",
        ["Fmt.Percent"] = "{0} %",

        // ---------- Allgemein ----------
        ["Common.Cancel"] = "Abbrechen",
        ["Common.Ok"] = "OK",
        ["Common.Close"] = "Schließen",
        ["Common.Canceled"] = "abgebrochen",
        ["Common.Freed"] = "{0} freigegeben",

        ["Caption.Minimize"] = "Minimieren",
        ["Caption.Maximize"] = "Maximieren",
        ["Caption.Restore"] = "Verkleinern",
        ["Caption.Close"] = "Schließen",

        // ---------- Baum ----------
        ["Tree.LinkNotCounted"] = "Verknüpfung – nicht gezählt",
        ["Tree.FilesFolders"] = "{0} Dateien · {1} Ordner",
        ["Tree.NoAccess"] = "kein Zugriff",
        ["Ext.File"] = "Datei",
        ["Ext.None"] = "(ohne)",

        // ---------- Loeschen (Kern) ----------
        ["Delete.RefuseDrive"] = "Ein ganzes Laufwerk wird nicht gelöscht.",
        ["Delete.RefuseSystem"] = "Das ist ein Systemordner von Windows oder deines Profils. Er wird nicht gelöscht.",
        ["Delete.WindowsError"] = "Windows meldet Fehler {0}",
        ["Delete.RecycleBinError"] = "Papierkorb: Fehler {0}",

        // ---------- Fortschritt ----------
        ["Progress.FreedOf"] = "{0} von {1} freigegeben",
        ["Progress.Freed"] = "{0} freigegeben",
        ["Progress.FilesDeleted"] = "{0} Dateien gelöscht",
        ["Progress.InUse"] = "{0} in Verwendung, bleiben stehen",
        ["Progress.Canceling"] = "wird abgebrochen …",
        ["Progress.CancelingButton"] = "Wird abgebrochen …",

        // ---------- Hauptfenster ----------
        ["Main.DriveBoxTip"] = "Laufwerk oder Ordner zum Scannen",
        ["Main.ShareBy"] = "Anteil nach",
        ["Main.BySizeTip"] = "Balken und Reihenfolge nach logischer Größe",
        ["Main.ByAllocTip"] = "Balken und Reihenfolge nach belegtem Platz auf der Platte",
        ["Main.Scan"] = "Scannen",
        ["Main.BrowseTip"] = "Einen Ordner statt eines Laufwerks scannen",
        ["Main.Browse"] = "Ordner wählen",
        ["Main.ExpandTip"] = "Klappt entlang des jeweils größten Ordners auf",
        ["Main.Expand"] = "Größte aufklappen",
        ["Main.CleanupTip"] = "Empfehlungen: Temp-Dateien, Browser-Caches, Papierkorb, WSL und mehr",
        ["Main.Cleanup"] = "Speicher freigeben",
        ["Main.Scanned"] = "Gescannt",
        ["Main.AllocatedOnDisk"] = "Belegt auf Platte",
        ["Main.EmptyTitle"] = "Wo ist der Platz geblieben?",
        ["Main.EmptyText"] = "Laufwerk oder Ordner wählen und „Scannen“ drücken. Der Baum zeigt danach jeden Ordner nach Größe sortiert.",
        ["Main.Ready"] = "Bereit.",
        ["Main.CleanedUp"] = "Aufgeräumt: {0} freigegeben. Neu scannen zeigt den aktuellen Stand im Baum.",
        ["Main.FreeOf"] = "{0} frei von {1}",
        ["Main.PickFolderTitle"] = "Ordner zum Scannen wählen",
        ["Main.Done"] = "Fertig",
        ["Main.Canceled"] = "Abgebrochen.",
        ["Main.Error"] = "Fehler: {0}",
        ["Main.Rescanned"] = "Neu gescannt:",
        ["Main.Scanning"] = "Scanne … {0} Dateien · {1} Ordner · {2} · {3} · {4}",
        ["Main.Denied"] = "{0} Ordner ohne Zugriff",
        ["Main.Summary"] = "{0}: {1} Dateien, {2} Ordner, {3} (belegt {4}) in {5} s",
        ["Main.DriveUsage"] = "Laufwerk {0}  ·  {1} belegt  ·  {2} frei von {3}",

        ["Drive.Fixed"] = "Lokaler Datenträger",
        ["Drive.Removable"] = "Wechseldatenträger",
        ["Drive.Network"] = "Netzlaufwerk",
        ["Drive.CdRom"] = "Optisches Laufwerk",
        ["Drive.Other"] = "Laufwerk",

        ["Col.Size"] = "Größe",
        ["Col.Allocated"] = "Belegt",
        ["Col.AllocatedTip"] = "Belegt auf Platte (GetCompressedFileSize, auf Cluster gerundet)",
        ["Col.Share"] = "Anteil",
        ["Col.Name"] = "Name",
        ["Col.Modified"] = "Geändert",
        ["Col.Folder"] = "Ordner",
        ["Col.Type"] = "Typ",
        ["Col.Files"] = "Dateien",

        ["Menu.ShowInExplorer"] = "Im Explorer zeigen",
        ["Menu.CopyPath"] = "Pfad kopieren",
        ["Menu.Rescan"] = "Diesen Ordner neu scannen",
        ["Menu.Recycle"] = "In den Papierkorb",
        ["Menu.RecycleKey"] = "Entf",
        ["Menu.DeletePermanently"] = "Endgültig löschen …",
        ["Menu.DeleteKey"] = "Umschalt+Entf",

        ["Tab.LargestFiles"] = "Größte Dateien",
        ["Tab.FileTypes"] = "Dateitypen",

        ["Sel.None"] = "Keine Auswahl",
        ["Sel.FolderInfo"] = "{0} · belegt {1} · {2} Dateien · {3} Ordner",
        ["Sel.FileInfo"] = "{0} · belegt {1} · geändert {2}",

        ["Del.NotDeletableTitle"] = "Nicht löschbar",
        ["Del.NotDeletableRoot"] = "Den gescannten Ordner selbst löscht DiskTree nicht – bitte einen Eintrag darin wählen.",
        ["Del.ImpossibleTitle"] = "Löschen nicht möglich",
        ["Del.WhatFolder"] = "Ordner mit {0} Dateien und {1} Unterordnern, {2}.",
        ["Del.WhatFile"] = "Datei, {0}.",
        ["Del.WhatLink"] = "Verknüpfung – gelöscht wird nur der Link, nicht sein Ziel.",
        ["Del.NoUndo"] = "Das lässt sich nicht rückgängig machen.",
        ["Del.Restorable"] = "Wiederherstellen geht über den Papierkorb.",
        ["Del.SystemWarning"] = "Achtung: Das liegt in einem System- oder Programmordner. Programme oder Windows können danach Fehler zeigen.",
        ["Del.TitlePermanent"] = "„{0}“ endgültig löschen?",
        ["Del.TitleRecycle"] = "„{0}“ in den Papierkorb?",
        ["Del.ButtonPermanent"] = "Endgültig löschen",
        ["Del.ButtonRecycle"] = "In den Papierkorb",
        ["Del.Deleting"] = "Lösche {0} …",
        ["Del.ProgressTitle"] = "Lösche",
        ["Del.Deleted"] = "Gelöscht: {0} ({1})",
        ["Del.Recycled"] = "In den Papierkorb: {0} ({1})",
        ["Del.PartialRescanned"] = "Nicht alles gelöscht, neu eingelesen:",
        ["Del.Partial"] = "Nicht alles gelöscht ({0} Dateien in Verwendung oder ohne Recht): {1}",
        ["Del.NotDeleted"] = "Nicht gelöscht: {0}",

        // ---------- Einstellungen ----------
        ["Settings.Tip"] = "Einstellungen",
        ["Settings.Theme"] = "Darstellung",
        ["Settings.ThemeSystem"] = "Wie Windows",
        ["Settings.ThemeLight"] = "Hell",
        ["Settings.ThemeDark"] = "Dunkel",
        ["Settings.Language"] = "Sprache",
        ["Settings.LanguageSystem"] = "Wie Windows ({0})",
        ["Settings.About"] = "Info zu DiskTree",

        // ---------- Updates ----------
        ["Settings.AutoUpdate"] = "Automatisch nach Updates suchen",
        ["Settings.CheckNow"] = "Jetzt nach Updates suchen",
        ["Update.Available"] = "DiskTree {0} ist verfügbar – installiert ist {1}.",
        ["Update.Install"] = "Installieren",
        ["Update.Notes"] = "Neuerungen",
        ["Update.Skip"] = "Diese Version überspringen",
        ["Update.Later"] = "Später",
        ["Update.ConfirmTitle"] = "DiskTree {0} installieren?",
        ["Update.ConfirmText"] = "DiskTree lädt das Setup von GitHub, prüft seine Prüfsumme, beendet sich, installiert das Update und startet danach neu. Fehlt die passende .NET-Laufzeit, fragt Windows nach Administratorrechten.",
        ["Update.ConfirmButton"] = "Installieren und neu starten",
        ["Update.Downloading"] = "Update wird geladen",
        ["Update.DownloadingStage"] = "DiskTree {0} wird geladen und geprüft …",
        ["Update.ChecksumMissing"] = "Im Release fehlt die Prüfsumme für das Setup. Das Update wurde nicht installiert.",
        ["Update.ChecksumFailed"] = "Die Prüfsumme des heruntergeladenen Setups stimmt nicht. Das Update wurde nicht installiert.",
        ["Update.Failed"] = "Update fehlgeschlagen",
        ["Update.UpToDate"] = "DiskTree ist aktuell",
        ["Update.UpToDateText"] = "Installiert ist die neueste Version ({0}).",
        ["Update.CheckFailed"] = "Suche nach Updates fehlgeschlagen",
        ["Update.CheckFailedText"] = "GitHub war nicht erreichbar oder hat keine gültige Antwort geliefert.",

        // ---------- WSL-Monitor ----------
        ["Main.Wsl"] = "WSL-Monitor",
        ["Main.WslTip"] = "Auslastung der WSL-VM live ansehen und Prozessoren, Arbeitsspeicher und Festplatte einstellen",
        ["Mon.WindowTitle"] = "WSL-Monitor – DiskTree",
        ["Mon.TitleSuffix"] = "  ·  WSL-Monitor",
        ["Mon.Title"] = "WSL-Monitor",
        ["Mon.Subtitle"] = "Live-Auslastung der WSL-2-VM, jede Sekunde aktualisiert. Prozessor und Arbeitsspeicher gelten für alle Distributionen gemeinsam, die Festplatte für die gewählte.",
        ["Mon.Distro"] = "Distribution",
        ["Mon.Cpu"] = "Prozessor",
        ["Mon.Memory"] = "Arbeitsspeicher",
        ["Mon.Disk"] = "Festplatte",
        ["Mon.PerCpu"] = "Virtuelle Prozessoren",
        ["Mon.Resources"] = "Ressourcen",
        ["Mon.Processors"] = "Prozessoren",
        ["Mon.MemorySetting"] = "Arbeitsspeicher",
        ["Mon.SwapSetting"] = "Auslagerung (Swap)",
        ["Mon.Save"] = "In .wslconfig speichern",
        ["Mon.Undo"] = "Zurücksetzen",
        ["Mon.Restart"] = "WSL neu starten",
        ["Mon.DiskSetting"] = "Max. Festplattengröße",
        ["Mon.Resize"] = "Größe ändern",
        ["Mon.CpuN"] = "vCPU {0}",
        ["Mon.UnknownCpu"] = "Prozessortyp unbekannt",
        ["Mon.Mhz"] = "{0} MHz",
        ["Mon.PerSec"] = "{0}/s",
        ["Mon.NoDistro"] = "Keine WSL-2-Distribution gefunden.",
        ["Mon.NotRunning"] = "{0} läuft nicht",
        ["Mon.NotRunningText"] = "Gemessen wird nur in einer laufenden Distribution. „Starten“ startet sie samt ihrer Dienste und misst, solange dieses Fenster offen ist.",
        ["Mon.Connecting"] = "Verbinde mit {0} …",
        ["Mon.Stopped"] = "Messung in {0} beendet",
        ["Mon.CpuCount"] = "{0} von {1} logischen Prozessoren zugeordnet",
        ["Mon.MemOf"] = "von {0} zugeordnet · {1} · Cache {2}",
        ["Mon.SwapOf"] = "Swap: {0} von {1} belegt",
        ["Mon.NoSwap"] = "Kein Swap",
        ["Mon.DiskOf"] = "{0} virtuell · {1} frei · {2}",
        ["Mon.Read"] = "Lesen {0}",
        ["Mon.Write"] = "Schreiben {0}",
        ["Mon.Live"] = "Live aus {0}, {1}. Solange das Fenster offen ist, läuft dort ein kleiner Messprozess.",
        ["Mon.Gb"] = "{0} GB",
        ["Mon.IsDefault"] = "WSL-Standard",
        ["Mon.OfHost"] = "von {0}",
        ["Mon.ResourcesHint"] = "Gilt für die ganze WSL-VM und steht in .wslconfig. Dieser Rechner: {0}, {1} logische Prozessoren, {2} Arbeitsspeicher. Neue Werte wirken erst nach einem Neustart von WSL.",
        ["Mon.SaveFailed"] = ".wslconfig konnte nicht gespeichert werden",
        ["Mon.PendingRunning"] = "Die laufende VM hat {0} Prozessoren und {1}, eingestellt sind {2} und {3}. Die Einstellung gilt nach einem Neustart von WSL.",
        ["Mon.PendingSaved"] = "Gespeichert. Die neuen Werte gelten nach einem Neustart von WSL.",
        ["Mon.NoneRunning"] = "keine",
        ["Mon.RestartTitle"] = "WSL neu starten",
        ["Mon.RestartText"] = "Alle Distributionen und die WSL-VM werden sofort beendet (laufend: {0}). Programme und Dienste darin – Container, Datenbanken, Cluster – brechen ab.",
        ["Mon.DiskNeedsRunning"] = "Die aktuelle Größe ist nur bei laufender Distribution bekannt.",
        ["Mon.NoResize"] = "Diese WSL-Version kann die Festplattengröße nicht ändern (wsl --manage --resize fehlt). Abhilfe: wsl --update.",
        ["Mon.DiskHint"] = "Virtuelle Festplatte von {0}: aktuell {1}, belegt {2}. Die VHDX-Datei wächst nur mit den Daten, nicht mit dieser Grenze.",
        ["Mon.GrowText"] = "Die virtuelle Festplatte von {0} wird von {1} auf {2} vergrößert. Dafür wird {0} beendet.",
        ["Mon.ShrinkText"] = "Die virtuelle Festplatte von {0} wird von {1} auf {2} verkleinert. Dafür wird {0} beendet. Verkleinern verschiebt Daten im Dateisystem – vorher sichern (wsl --export).",
        ["Mon.ResizeTitle"] = "Festplattengröße ändern",
        ["Mon.ResizeDetail"] = "Laufende Programme und Dienste in dieser Distribution brechen ab.",
        ["Mon.Resizing"] = "Größe von {0} wird geändert …",
        ["Mon.ResizeDone"] = "Die Festplatte von {0} hat jetzt {1}.",
        ["Mon.ResizeFailed"] = "Die Größe konnte nicht geändert werden.",
        ["Mon.StartShort"] = "Starten",
        ["Mon.StartTip"] = "Startet die gewählte Distribution (und damit WSL) und misst",
        ["Mon.RestartShort"] = "Neu starten",
        ["Mon.RestartTip"] = "Beendet WSL und startet die gewählte Distribution wieder – neue Werte aus .wslconfig gelten danach",
        ["Mon.Stop"] = "Stoppen",
        ["Mon.StopTip"] = "Beendet alle Distributionen und die WSL-VM (wsl --shutdown)",
        ["Mon.StopTitle"] = "WSL stoppen",
        ["Mon.StopDetail"] = "Die WSL-VM gibt danach ihren Arbeitsspeicher an Windows zurück.",
        ["Mon.RestartDetail"] = "Danach startet {0} wieder, mit den Werten aus .wslconfig.",
        ["Mon.Stopping"] = "WSL wird beendet …",
        ["Mon.StoppedAll"] = "WSL ist gestoppt",
        ["Mon.StoppedAllText"] = "Alle Distributionen und die WSL-VM sind beendet. „Starten“ startet die gewählte Distribution wieder.",


        // ---------- Info ----------
        ["About.WindowTitle"] = "Info – DiskTree",
        ["About.TitleSuffix"] = "  ·  Info",
        ["About.Tagline"] = "Speicherplatz als Baum – sehen, wo der Platz bleibt, und ihn freigeben.",
        ["About.Version"] = "Version",
        ["About.Manufacturer"] = "Hersteller",
        ["About.License"] = "Lizenz",
        ["About.LicenseName"] = "Open Source unter der MIT-Lizenz",
        ["About.LicenseSummary"] = "Freie Nutzung, Änderung und Weitergabe, auch kommerziell – solange der Copyright- und Lizenzhinweis erhalten bleibt. Ohne Gewähr.",
        ["About.Runtime"] = "Laufzeit",
        ["About.Source"] = "Quellcode",
        ["About.ThirdParty"] = "Komponenten Dritter",
        ["About.Trademarks"] = "Namen von Browsern, Programmen und Diensten sind Marken ihrer Inhaber. DiskTree nennt sie nur, um deren Cache-Ordner zu bezeichnen, und steht mit keinem von ihnen in Verbindung.",
        ["About.LicenseTexts"] = "Lizenztexte",
        ["About.LicenseOwn"] = "MIT-Lizenz von DiskTree",
        ["About.NoticesFull"] = "Hinweise zu Komponenten Dritter (vollständig)",
        ["About.CopyTip"] = "Version und Laufzeit für Fehlermeldungen kopieren",
        ["About.Copy"] = "Versionsinfo kopieren",
        ["About.DotNetUsage"] = "Laufzeit und Oberfläche einschließlich Fluent-Design. Nicht mitgeliefert – das Setup lädt bei Bedarf das Originalpaket von Microsoft. DiskTree.exe enthält den .NET-Programmstarter.",
        ["About.WixUsage"] = "Baut MSI und Setup. Burn-Engine, Standard-Setupoberfläche und .NET-Prüfung stecken im Setup bzw. MSI, unverändert. Quellcode unter der Adresse (Tag v5.0.2).",
        ["About.FontsUsage"] = "Symbole und Schrift. Teil von Windows, werden nur benutzt und nicht weitergegeben.",
        ["About.WslUsage"] = "Werden für Sparse und Komprimieren aufgerufen, nicht ausgeliefert.",
        ["About.VersionBuild"] = "{0} (Build {1})",
        ["About.NotFound"] = "(nicht gefunden)",

        // ---------- Aufraeum-Fenster ----------
        ["Cleanup.WindowTitle"] = "Aufräumen – DiskTree",
        ["Cleanup.TitleSuffix"] = "  ·  Aufräumen",
        ["Cleanup.Subtitle"] = "Gelöscht wird nur, was angehakt ist – endgültig, nicht über den Papierkorb. Dateien in Verwendung bleiben stehen.",
        ["Cleanup.Checking"] = "Prüfe Bereiche …",
        ["Cleanup.CheckingShort"] = "Prüfe …",
        ["Cleanup.Counting"] = "Zähle: {0}",
        ["Cleanup.MeasuredOf"] = "{0} von {1}",
        ["Cleanup.Selected"] = "Ausgewählt",
        ["Cleanup.Refresh"] = "Neu prüfen",
        ["Cleanup.Clean"] = "Bereinigen",
        ["Cleanup.AdminTip"] = "Windows-Temp, Fehlerberichte und Update-Downloads brauchen Adminrechte",
        ["Cleanup.Admin"] = "Als Administrator",
        ["Cleanup.NoAdmin"] = "Ohne Adminrechte weiter.",
        ["Cleanup.Total"] = "Insgesamt {0} in {1} Bereichen bereinigbar.",
        ["Cleanup.OneArea"] = "1 Bereich",
        ["Cleanup.Areas"] = "{0} Bereiche",
        ["Cleanup.ConfirmTitle"] = "{0} freigeben?",
        ["Cleanup.ConfirmText"] = "Die angehakten Bereiche werden endgültig geleert – nicht über den Papierkorb. Dateien, die gerade in Verwendung sind, bleiben stehen.",
        ["Cleanup.ProgressTitle"] = "Räume auf",
        ["Cleanup.SkippedDetail"] = "{0} Dateien waren in Verwendung oder ohne Recht und sind geblieben.",
        ["Cleanup.CanceledFreed"] = "Abgebrochen – {0} freigegeben",
        ["Cleanup.FilesDeleted"] = "{0} Dateien gelöscht.",
        ["Cleanup.StatusFreed"] = "{0} freigegeben ({1} Dateien).",

        ["Group.system"] = "System",
        ["Group.browser"] = "Browser",
        ["Group.dev"] = "Entwicklung",
        ["Group.wsl"] = "WSL",
        ["Group.hints"] = "Selbst prüfen",

        // ---------- Aufraeum-Bereiche ----------
        ["Clean.FilesRunning"] = "{0} Dateien …",
        ["Clean.OneElement"] = "1 Element",
        ["Clean.Elements"] = "{0} Elemente",
        ["Clean.OneFile"] = "1 Datei",
        ["Clean.Files"] = "{0} Dateien",
        ["Clean.NoteRunning"] = "{0} läuft – bitte schließen und „Neu prüfen“.",
        ["Clean.TheProgram"] = "Das Programm",
        ["Clean.NoteAdmin"] = "Teils nur mit Adminrechten – ohne werden nur erreichbare Dateien gezählt und gelöscht.",
        ["Clean.NoteHibernateOff"] = "Ruhezustand ist abgeschaltet – hier gibt es nichts zu holen.",

        ["Clean.Temp"] = "Temporäre Dateien",
        ["Clean.TempDesc"] = "Reste von Installationen und Programmen im eigenen Temp-Ordner. Nur Dateien, die seit mehr als einem Tag unverändert sind.",
        ["Clean.WinTemp"] = "Temporäre Dateien von Windows",
        ["Clean.WinTempDesc"] = "Windows\\Temp, älter als ein Tag.",
        ["Clean.Recycle"] = "Papierkorb",
        ["Clean.RecycleDesc"] = "Gelöschte Dateien aller Laufwerke. Danach nicht mehr wiederherstellbar.",
        ["Clean.Wer"] = "Fehlerberichte",
        ["Clean.WerDesc"] = "Berichte von Programmabstürzen, die Windows sammelt (WER).",
        ["Clean.Dumps"] = "Absturzabbilder",
        ["Clean.DumpsDesc"] = "Speicherabbilder abgestürzter Programme und von Windows (Minidump, MEMORY.DMP). Nur zur Fehlersuche nötig.",
        ["Clean.Thumbs"] = "Miniaturansichten",
        ["Clean.ThumbsDesc"] = "Vorschaubilder des Explorers. Werden bei Bedarf neu erstellt; der Explorer hält einige davon offen.",
        ["Clean.Shaders"] = "Grafik-Shader-Caches",
        ["Clean.ShadersDesc"] = "Vorübersetzte Shader von DirectX und Grafiktreibern. Spiele bauen sie beim nächsten Start neu.",
        ["Clean.WinUpdate"] = "Windows-Update-Downloads",
        ["Clean.WinUpdateDesc"] = "Bereits installierte Update-Pakete. Windows lädt sie bei Bedarf neu.",

        ["Clean.BrowserCache"] = "{0} – Cache",
        ["Clean.ChromiumDesc"] = "Zwischengespeicherte Seiten, Bilder und Skripte aller Profile. Lesezeichen, Verlauf, Passwörter und Anmeldungen bleiben erhalten.",
        ["Clean.GeckoDesc"] = "Zwischengespeicherte Seiten und Bilder aller Profile. Lesezeichen, Verlauf und Anmeldungen bleiben erhalten.",

        ["Clean.NuGet"] = "NuGet-Pakete",
        ["Clean.NuGetDesc"] = "Heruntergeladene .NET-Pakete. Werden beim nächsten Build neu geladen – der erste Build dauert dann länger.",
        ["Clean.NuGetInfo"] =
            "Was ist das?\n" +
            "Der globale Paketordner von NuGet (%USERPROFILE%\\.nuget\\packages) und dessen HTTP-Cache. Jedes .NET-Projekt " +
            "auf diesem Rechner holt seine Pakete von hier, statt sie neu herunterzuladen. Von jedem Paket liegt jede je " +
            "benutzte Version daneben – darum wächst der Ordner über die Jahre stark.\n\n" +
            "Was passiert beim Löschen?\n" +
            "Nichts geht verloren: Beim nächsten Build oder „dotnet restore“ lädt NuGet die benötigten Pakete erneut von " +
            "nuget.org bzw. den eingetragenen Feeds.\n\n" +
            "Risiken\n" +
            "• Der erste Build danach dauert länger und braucht Internet.\n" +
            "• Ohne Netz (unterwegs, VPN aus) bauen Projekte erst wieder, wenn die Feeds erreichbar sind.\n" +
            "• Pakete aus internen Feeds, die es dort nicht mehr gibt, lassen sich nicht wiederherstellen.\n" +
            "• Läuft gerade Visual Studio oder ein Build, bleiben gesperrte Dateien stehen.\n\n" +
            "Gleichwertig: „dotnet nuget locals all --clear“.",
        ["Clean.Npm"] = "npm-Cache",
        ["Clean.NpmDesc"] = "Zwischenspeicher von npm. Projekte selbst bleiben unberührt.",
        ["Clean.NpmInfo"] =
            "Was ist das?\n" +
            "Der Zwischenspeicher von npm (%LOCALAPPDATA%\\npm-cache). npm legt hier jedes heruntergeladene Paketarchiv ab, " +
            "damit „npm install“ es nicht erneut laden muss. Die node_modules-Ordner der Projekte sind davon getrennt und " +
            "bleiben unberührt.\n\n" +
            "Was passiert beim Löschen?\n" +
            "npm lädt Pakete beim nächsten „npm install“ wieder aus der Registry. Schon installierte Projekte laufen weiter.\n\n" +
            "Risiken\n" +
            "• Installationen danach sind langsamer und brauchen Internet.\n" +
            "• „npm install --offline“ geht erst wieder, wenn der Cache neu gefüllt ist.\n" +
            "• Auch Werkzeuge, die über npx laufen, werden neu geladen.\n\n" +
            "Gleichwertig: „npm cache clean --force“.",
        ["Clean.Yarn"] = "Yarn-Cache",
        ["Clean.YarnDesc"] = "Zwischenspeicher von Yarn.",
        ["Clean.Pip"] = "pip-Cache",
        ["Clean.PipDesc"] = "Zwischenspeicher von Python-Paketen.",
        ["Clean.PipInfo"] =
            "Was ist das?\n" +
            "Der Zwischenspeicher von pip (%LOCALAPPDATA%\\pip\\cache): heruntergeladene Python-Pakete und lokal gebaute " +
            "Wheels. Installierte Pakete in Python oder in virtuellen Umgebungen liegen woanders und bleiben unberührt.\n\n" +
            "Was passiert beim Löschen?\n" +
            "pip lädt Pakete beim nächsten „pip install“ wieder von PyPI bzw. dem eingetragenen Index.\n\n" +
            "Risiken\n" +
            "• Pakete ohne fertiges Wheel (C-Erweiterungen) werden neu übersetzt – das kann Minuten dauern und einen " +
            "Compiler verlangen.\n" +
            "• Ohne Internet lassen sich keine neuen Umgebungen aufsetzen.\n\n" +
            "Gleichwertig: „pip cache purge“.",
        ["Clean.Gradle"] = "Gradle-Cache",
        ["Clean.GradleDesc"] = "Heruntergeladene Abhängigkeiten von Gradle-Builds.",
        ["Clean.VisualStudio"] = "Visual-Studio-Cache",
        ["Clean.VisualStudioDesc"] = "Komponentencache von Visual Studio.",

        ["Clean.WslDisk"] = "{0} – virtuelle Festplatte",
        ["Clean.WslSparseOn"] = "Sparse ist an: Was Linux freigibt, gibt das Abbild von selbst an Windows zurück.",
        ["Clean.WslSparseOff"] = "Sparse ist aus: Das Abbild wächst, schrumpft aber nie von selbst – in Linux gelöschte Dateien belegen unter Windows weiter Platz.",
        ["Clean.WslCompact"] = "Komprimieren …",
        ["Clean.WslSparseDisable"] = "Sparse ausschalten …",
        ["Clean.WslSparseEnable"] = "Sparse einschalten …",

        ["Clean.Downloads"] = "Downloads",
        ["Clean.DownloadsDesc"] = "Installer und Archive bleiben hier oft liegen, lange nachdem sie gebraucht wurden.",
        ["Clean.ShowInTree"] = "Im Baum ansehen",
        ["Clean.Hiberfil"] = "Ruhezustandsdatei (hiberfil.sys)",
        ["Clean.HiberfilDesc"] = "So groß wie ein guter Teil des Arbeitsspeichers. Wer Ruhezustand und Schnellstart nicht braucht, schaltet sie als Administrator mit „powercfg /hibernate off“ ab.",
        ["Clean.WindowsOld"] = "Vorherige Windows-Installation",
        ["Clean.WindowsOldDesc"] = "Windows.old erlaubt die Rückkehr zur alten Version. Entfernen über die Windows-Einstellungen unter Speicher › Temporäre Dateien.",
        ["Clean.StorageSense"] = "Speicheroptimierung von Windows",
        ["Clean.StorageSenseDesc"] = "Windows kann temporäre Dateien, Papierkorb und Downloads regelmäßig selbst aufräumen.",
        ["Clean.OpenSettings"] = "Einstellungen öffnen",

        // ---------- WSL ----------
        ["Wsl.Info"] =
            "Was ist das?\n" +
            "WSL 2 speichert jede Linux-Distribution in einer virtuellen Festplatte (ext4.vhdx). Die Datei wächst, wenn Linux " +
            "Daten schreibt. Löscht Linux Dateien, bleibt der Platz unter Windows normalerweise belegt – die Datei schrumpft " +
            "nicht von selbst.\n\n" +
            "Sparse\n" +
            "Ist Sparse an, gibt WSL freigewordene Blöcke laufend an Windows zurück; die Datei belegt dann etwa so viel, wie " +
            "Linux wirklich nutzt. Umschalten geht nur bei angehaltener Distribution. Ältere WSL-Versionen verlangten dafür " +
            "„--allow-unsafe“, weil es Berichte über beschädigte Abbilder gab.\n\n" +
            "Komprimieren\n" +
            "Schrumpft die Datei einmalig auf den belegten Teil („wsl --manage … --compact“). Danach wächst sie wieder.\n\n" +
            "Risiken\n" +
            "• Die Distribution wird dafür angehalten – alles, was darin läuft (Docker, Kubernetes, Datenbanken, offene " +
            "Shells), wird beendet.\n" +
            "• Ein Abbruch mitten im Vorgang (Stromausfall) kann das Abbild beschädigen. Vorher sichern: " +
            "„wsl --export <Distribution> <Datei.tar>“.\n" +
            "• Komprimieren braucht vorübergehend freien Platz und kann bei großen Abbildern Minuten dauern.\n\n" +
            "Schätzung\n" +
            "Belegter Platz der Datei unter Windows minus belegter Platz in Linux („df /“). Nur möglich, wenn die " +
            "Distribution gerade läuft – DiskTree startet sie nicht dafür. Dateisystem-Verwaltung kostet etwas, " +
            "der echte Gewinn liegt meist etwas darunter.",
        ["Wsl.ImageAllocated"] = "Abbild belegt {0}",
        ["Wsl.NotRunning"] = ". Läuft gerade nicht – die Belegung in Linux ist unbekannt, die Schätzung fehlt deshalb.",
        ["Wsl.DfFailed"] = ". Die Belegung in Linux ließ sich nicht lesen.",
        ["Wsl.EstimateSparse"] = ", in Linux belegt {0}. Sparse gibt Platz laufend zurück – Komprimieren bringt geschätzt {1}.",
        ["Wsl.Estimate"] = ", in Linux belegt {0} – Komprimieren gibt geschätzt etwa {1} frei.",
        ["Wsl.EstimateShort"] = "Geschätzt frei: etwa {0}.",
        ["Wsl.NoEstimate"] = "Wie viel frei wird, lässt sich vorher nicht schätzen.",
        ["Wsl.StopWarning"] = "Die Distribution wird dafür angehalten – alles, was darin läuft, wird beendet (z. B. Docker, Kubernetes, Datenbanken, offene Shells). Wer auf Nummer sicher gehen will, sichert vorher mit „wsl --export“.",
        ["Wsl.NoSparse"] = "Diese WSL-Version kennt „--set-sparse“ nicht. Bitte WSL aktualisieren: „wsl --update“.",
        ["Wsl.NoCompact"] = "Diese WSL-Version kennt „--compact“ nicht. Entweder WSL aktualisieren („wsl --update“) oder DiskTree als Administrator starten – dann komprimiert DiskTree über diskpart.",
        ["Wsl.StopFailed"] = "Die Distribution ließ sich nicht anhalten.",
        ["Wsl.ShutdownFailed"] = "WSL ließ sich nicht beenden.",
        ["Wsl.Timeout"] = "Zeitüberschreitung.",
        ["Wsl.ReportedError"] = "WSL hat einen Fehler gemeldet.",
        ["Wsl.NotPossible"] = "Nicht möglich",
        ["Wsl.CompactImpossibleTitle"] = "Komprimieren nicht möglich",
        ["Wsl.DiskpartFallback"] = "Diese WSL-Version kann das nicht selbst; DiskTree beendet deshalb ganz WSL (alle Distributionen) und komprimiert mit diskpart.",
        ["Wsl.CompactTitle"] = "„{0}“ komprimieren?",
        ["Wsl.CompactDuration"] = "Das kann bei großen Abbildern mehrere Minuten dauern.",
        ["Wsl.CompactButton"] = "Anhalten und komprimieren",
        ["Wsl.CompactProgress"] = "Komprimiere WSL-Abbild",
        ["Wsl.CompactStage"] = "{0} wird angehalten und komprimiert …",
        ["Wsl.CompactDone"] = "Das Abbild von „{0}“ ist komprimiert.",
        ["Wsl.CompactFailed"] = "Komprimieren fehlgeschlagen",
        ["Wsl.SparseOnText"] = "Danach gibt WSL Platz, den Linux freigibt, laufend an Windows zurück.",
        ["Wsl.SparseOffText"] = "Danach wächst das Abbild wieder nur noch und schrumpft nicht mehr von selbst.",
        ["Wsl.SparseUnsafe"] = "Diese WSL-Version stuft Sparse als unsicher ein (Berichte über beschädigte Abbilder) und verlangt dafür „--allow-unsafe“. Mit dem Bestätigen wird es mitgegeben.",
        ["Wsl.SparseOnTitle"] = "Sparse für „{0}“ einschalten?",
        ["Wsl.SparseOffTitle"] = "Sparse für „{0}“ ausschalten?",
        ["Wsl.SparseOnButton"] = "Anhalten und einschalten",
        ["Wsl.SparseOffButton"] = "Anhalten und ausschalten",
        ["Wsl.SparseOnProgress"] = "Schalte Sparse ein",
        ["Wsl.SparseOffProgress"] = "Schalte Sparse aus",
        ["Wsl.Stopping"] = "{0} wird angehalten …",
        ["Wsl.SparseIsOn"] = "Sparse ist an",
        ["Wsl.SparseIsOff"] = "Sparse ist aus",
        ["Wsl.SparseOnDone"] = "Freigewordener Platz geht ab jetzt laufend an Windows zurück. Was schon belegt ist, gibt erst „Komprimieren“ frei.",
        ["Wsl.SparseOffDone"] = "Das Abbild schrumpft nicht mehr von selbst. „Komprimieren“ gibt Platz bei Bedarf einmalig frei.",
        ["Wsl.ToggleFailed"] = "Umschalten fehlgeschlagen",
    };
}
