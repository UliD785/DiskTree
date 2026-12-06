using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Security.Principal;

namespace DiskTree;

public enum CleanupKind
{
    /// <summary>Inhalt von Ordnern leeren (die Ordner selbst bleiben).</summary>
    Contents,
    /// <summary>Einzelne Dateien nach Muster (z. B. thumbcache_*.db) oder feste Dateien.</summary>
    Files,
    /// <summary>Papierkorb aller Laufwerke.</summary>
    RecycleBin,
    /// <summary>Nur Hinweis - DiskTree loescht hier nichts selbst.</summary>
    Hint,
}

/// <summary>Eine Empfehlung im Aufraeum-Fenster.</summary>
public sealed class CleanupItem : INotifyPropertyChanged
{
    public required string Group { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public string Glyph { get; init; } = "\uE74D";
    public CleanupKind Kind { get; init; } = CleanupKind.Contents;
    public List<string> Paths { get; init; } = [];
    /// <summary>Fuer <see cref="CleanupKind.Files"/>: Dateimuster in den Ordnern aus <see cref="Paths"/>.</summary>
    public string? Pattern { get; init; }
    /// <summary>Nur Dateien, die so lange unveraendert sind.</summary>
    public TimeSpan? OlderThan { get; init; }
    /// <summary>Programme, die geschlossen sein muessen (Prozessnamen ohne .exe).</summary>
    public string[] Processes { get; init; } = [];
    public string? ProcessLabel { get; init; }
    public bool NeedsAdmin { get; init; }
    public bool Recommended { get; init; }
    /// <summary>Fuer Hinweise: Beschriftung und Ziel des Knopfs.</summary>
    public string? ActionLabel { get; init; }
    public Action? Action { get; set; }
    public bool HasAction => ActionLabel is not null;
    /// <summary>Zweiter Knopf (z. B. WSL: Sparse umschalten neben Komprimieren).</summary>
    public string? ActionLabel2 { get; init; }
    public Action? Action2 { get; set; }
    public bool HasAction2 => ActionLabel2 is not null;
    /// <summary>Ausfuehrliche Erklaerung fuer das (i): was ist das, was passiert beim Loeschen.</summary>
    public string? Info { get; init; }
    public bool HasInfo => Info is not null;
    /// <summary>WSL-Abbild, wenn die Zeile eines beschreibt.</summary>
    public WslDisk? Wsl { get; init; }

    private string _detail = "";
    /// <summary>Zusatzzeile unter der Beschreibung (z. B. Schaetzung).</summary>
    public string Detail { get => _detail; set { _detail = value; Changed(); Changed(nameof(HasDetail)); } }
    public bool HasDetail => _detail.Length > 0;

    private long _size = -1;
    private long _count;
    private bool _isChecked;
    private string _note = "";
    private bool _blocked;

    private bool _isMeasuring;
    // Waehrend des Messens von mehreren Threads hochgezaehlt, vom UI-Takt abgelesen
    internal long LiveBytes;
    internal long LiveFiles;

    public long Size { get => _size; set { _size = value; Changed(); Changed(nameof(SizeText)); Changed(nameof(CanSelect)); } }
    public long Count { get => _count; set { _count = value; Changed(); Changed(nameof(CountText)); } }
    public string SizeText => _isMeasuring
        ? (Interlocked.Read(ref LiveBytes) is var b and > 0 ? Fmt.Size(b) : "")
        : _size < 0 ? "" : Kind == CleanupKind.Hint && _size == 0 ? "" : Fmt.Size(_size);
    public string CountText => _isMeasuring
        ? $"{Fmt.Count(Interlocked.Read(ref LiveFiles))} Dateien …"
        : _count <= 0 ? ""
        : Kind == CleanupKind.RecycleBin ? (_count == 1 ? "1 Element" : $"{Fmt.Count(_count)} Elemente")
        : _count == 1 ? "1 Datei" : $"{Fmt.Count(_count)} Dateien";
    public bool IsMeasuring { get => _isMeasuring; set { _isMeasuring = value; Changed(); Changed(nameof(SizeText)); Changed(nameof(CountText)); } }
    /// <summary>Zwischenstand anzeigen (vom UI-Takt).</summary>
    public void RefreshLive() { Changed(nameof(SizeText)); Changed(nameof(CountText)); }
    public bool IsChecked { get => _isChecked; set { _isChecked = value; Changed(); } }
    public string Note { get => _note; set { _note = value; Changed(); Changed(nameof(HasNote)); } }
    public bool HasNote => _note.Length > 0;
    /// <summary>Ein Programm laeuft, das die Dateien haelt - dann wird hier nichts geloescht.</summary>
    public bool Blocked { get => _blocked; set { _blocked = value; Changed(); Changed(nameof(CanSelect)); } }
    public bool IsHint => Kind == CleanupKind.Hint;
    public bool CanSelect => Kind != CleanupKind.Hint && !_blocked && _size > 0;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
}

/// <summary>Sammelt Aufraeum-Empfehlungen, misst sie und raeumt auf.</summary>
public static class Cleanup
{
    public static bool IsAdmin { get; } = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static string Roaming => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    private static string Profile => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private static string WinDir => Environment.GetFolderPath(Environment.SpecialFolder.Windows);
    private static string ProgramData => Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

    /// <summary>Alle Empfehlungen, die es auf diesem Rechner gibt. Groessen kommen spaeter.</summary>
    public static List<CleanupItem> Discover()
    {
        var items = new List<CleanupItem>
        {
            new()
            {
                Group = "System", Name = "Temporäre Dateien", Glyph = "\uE7C3", Recommended = true,
                Description = "Reste von Installationen und Programmen im eigenen Temp-Ordner. Nur Dateien, die seit mehr als einem Tag unverändert sind.",
                Paths = [Path.GetTempPath()], OlderThan = TimeSpan.FromDays(1),
            },
            new()
            {
                Group = "System", Name = "Temporäre Dateien von Windows", Glyph = "\uE7C3", NeedsAdmin = true, Recommended = true,
                Description = "Windows\\Temp, älter als ein Tag.",
                Paths = [Path.Combine(WinDir, "Temp")], OlderThan = TimeSpan.FromDays(1),
            },
            new()
            {
                Group = "System", Name = "Papierkorb", Glyph = "\uE74D", Kind = CleanupKind.RecycleBin,
                Description = "Gelöschte Dateien aller Laufwerke. Danach nicht mehr wiederherstellbar.",
            },
            new()
            {
                Group = "System", Name = "Fehlerberichte", Glyph = "\uE7BA", Recommended = true,
                Description = "Berichte von Programmabstürzen, die Windows sammelt (WER).",
                Paths = [Path.Combine(Local, @"Microsoft\Windows\WER"), Path.Combine(ProgramData, @"Microsoft\Windows\WER")],
            },
            new()
            {
                Group = "System", Name = "Absturzabbilder", Glyph = "\uE7BA", Recommended = true,
                Description = "Speicherabbilder abgestürzter Programme und von Windows (Minidump, MEMORY.DMP). Nur zur Fehlersuche nötig.",
                Kind = CleanupKind.Files,
                Paths = [Path.Combine(Local, "CrashDumps"), Path.Combine(WinDir, "Minidump"), Path.Combine(WinDir, "LiveKernelReports"), WinDir],
                Pattern = "*.dmp",
            },
            new()
            {
                Group = "System", Name = "Miniaturansichten", Glyph = "\uE91B",
                Description = "Vorschaubilder des Explorers. Werden bei Bedarf neu erstellt; der Explorer hält einige davon offen.",
                Kind = CleanupKind.Files, Paths = [Path.Combine(Local, @"Microsoft\Windows\Explorer")], Pattern = "thumbcache_*.db",
            },
            new()
            {
                Group = "System", Name = "Grafik-Shader-Caches", Glyph = "\uE7F4", Recommended = true,
                Description = "Vorübersetzte Shader von DirectX und Grafiktreibern. Spiele bauen sie beim nächsten Start neu.",
                Paths = [Path.Combine(Local, "D3DSCache"), Path.Combine(Local, @"NVIDIA\DXCache"), Path.Combine(Local, @"NVIDIA\GLCache"),
                         Path.Combine(Local, @"AMD\DxCache"), Path.Combine(Local, @"AMD\DxcCache"), Path.Combine(Local, @"AMD\GLCache"),
                         Path.Combine(Local, @"Intel\ShaderCache")],
            },
            new()
            {
                Group = "System", Name = "Windows-Update-Downloads", Glyph = "\uE895", NeedsAdmin = true,
                Description = "Bereits installierte Update-Pakete. Windows lädt sie bei Bedarf neu.",
                Paths = [Path.Combine(WinDir, @"SoftwareDistribution\Download")], OlderThan = TimeSpan.FromDays(10),
            },
        };

        items.AddRange(Browsers());
        items.AddRange(DeveloperCaches());
        items.AddRange(WslDisks());
        items.AddRange(Hints());

        // Was es nicht gibt, gar nicht erst zeigen
        return items.Where(i => i.Kind is CleanupKind.RecycleBin or CleanupKind.Hint || i.Paths.Any(Directory.Exists)).ToList();
    }

    // Chromium-Browser legen je Profil dieselben Cache-Ordner an
    private static readonly string[] ChromiumProfileCaches =
        ["Cache", "Code Cache", "GPUCache", "DawnGraphiteCache", "DawnWebGPUCache", @"Service Worker\CacheStorage", @"Service Worker\ScriptCache"];
    private static readonly string[] ChromiumRootCaches = ["ShaderCache", "GrShaderCache", "GraphiteDawnCache", "component_crx_cache"];

    private static IEnumerable<CleanupItem> Browsers()
    {
        // Erkannt wird am Datenordner: Wer den Browser nie gestartet hat, hat auch keinen Cache.
        // Pfade relativ zu %LOCALAPPDATA%. Prozessnamen ohne .exe.
        (string name, string userData, string process)[] chromium =
        [
            ("Google Chrome", @"Google\Chrome\User Data", "chrome"),
            ("Google Chrome Beta", @"Google\Chrome Beta\User Data", "chrome"),
            ("Google Chrome Dev", @"Google\Chrome Dev\User Data", "chrome"),
            ("Google Chrome Canary", @"Google\Chrome SxS\User Data", "chrome"),
            ("Chromium", @"Chromium\User Data", "chrome"),
            ("Microsoft Edge", @"Microsoft\Edge\User Data", "msedge"),
            ("Microsoft Edge Beta", @"Microsoft\Edge Beta\User Data", "msedge"),
            ("Microsoft Edge Dev", @"Microsoft\Edge Dev\User Data", "msedge"),
            ("Microsoft Edge Canary", @"Microsoft\Edge SxS\User Data", "msedge"),
            ("Brave", @"BraveSoftware\Brave-Browser\User Data", "brave"),
            ("Brave Beta", @"BraveSoftware\Brave-Browser-Beta\User Data", "brave"),
            ("Brave Nightly", @"BraveSoftware\Brave-Browser-Nightly\User Data", "brave"),
            ("Vivaldi", @"Vivaldi\User Data", "vivaldi"),
            ("Opera", @"Opera Software\Opera Stable", "opera"),
            ("Opera GX", @"Opera Software\Opera GX Stable", "opera"),
            ("Opera Air", @"Opera Software\Opera Air Stable", "opera"),
            ("Arc", @"Packages\TheBrowserCompany.Arc_ttt1ap7aakyb4\LocalCache\Local\Arc\User Data", "Arc"),
            ("Yandex Browser", @"Yandex\YandexBrowser\User Data", "browser"),
            ("Thorium", @"Thorium\User Data", "thorium"),
            ("Avast Secure Browser", @"AVAST Software\Browser\User Data", "AvastBrowser"),
            ("AVG Secure Browser", @"AVG\Browser\User Data", "AVGBrowser"),
            ("Epic Privacy Browser", @"Epic Privacy Browser\User Data", "epic"),
            ("Comodo Dragon", @"Comodo\Dragon\User Data", "dragon"),
            ("Cốc Cốc", @"CocCoc\Browser\User Data", "browser"),
            ("Cent Browser", @"CentBrowser\User Data", "chrome"),
        ];
        foreach (var (name, relative, process) in chromium)
        {
            var userData = Path.Combine(Local, relative);
            if (!Directory.Exists(userData)) continue;
            var paths = new List<string>();
            paths.AddRange(ChromiumRootCaches.Select(c => Path.Combine(userData, c)));
            // Profile: Default, Profile 1, Profile 2 ... und Opera ohne Unterprofil
            var profiles = new List<string> { userData };
            try
            {
                profiles.AddRange(Directory.EnumerateDirectories(userData)
                    .Where(d => Path.GetFileName(d) is "Default" or "Guest Profile" || Path.GetFileName(d).StartsWith("Profile ", StringComparison.Ordinal)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            foreach (var p in profiles)
                paths.AddRange(ChromiumProfileCaches.Select(c => Path.Combine(p, c)));

            yield return new CleanupItem
            {
                Group = "Browser", Name = name + " – Cache", Glyph = "\uE774", Recommended = true,
                Description = $"Zwischengespeicherte Seiten, Bilder und Skripte aller Profile. Lesezeichen, Verlauf, Passwörter und Anmeldungen bleiben erhalten.",
                Paths = paths, Processes = [process], ProcessLabel = name,
            };
        }

        // Firefox und Ableger: Cache liegt unter %LOCALAPPDATA%\...\Profiles\<Profil>\cache2
        (string name, string profiles, string process)[] gecko =
        [
            ("Mozilla Firefox", @"Mozilla\Firefox\Profiles", "firefox"),
            ("Waterfox", @"Waterfox\Profiles", "waterfox"),
            ("LibreWolf", @"librewolf\Profiles", "librewolf"),
            ("Floorp", @"Floorp\Profiles", "floorp"),
            ("Zen Browser", @"zen\Profiles", "zen"),
            ("Mullvad Browser", @"Mullvad\MullvadBrowser\Profiles", "mullvadbrowser"),
            ("Pale Moon", @"Moonchild Productions\Pale Moon\Profiles", "palemoon"),
            ("SeaMonkey", @"Mozilla\SeaMonkey\Profiles", "seamonkey"),
        ];
        foreach (var (name, relative, process) in gecko)
        {
            var root = Path.Combine(Local, relative);
            if (!Directory.Exists(root)) continue;
            var paths = new List<string>();
            try
            {
                foreach (var p in Directory.EnumerateDirectories(root))
                    paths.AddRange(new[] { "cache2", "startupCache", "thumbnails", "shader-cache", "jumpListCache" }.Select(c => Path.Combine(p, c)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            yield return new CleanupItem
            {
                Group = "Browser", Name = name + " – Cache", Glyph = "\uE774", Recommended = true,
                Description = "Zwischengespeicherte Seiten und Bilder aller Profile. Lesezeichen, Verlauf und Anmeldungen bleiben erhalten.",
                Paths = paths, Processes = [process], ProcessLabel = name,
            };
        }
    }

    private static IEnumerable<CleanupItem> DeveloperCaches()
    {
        (string name, string desc, string? info, string[] paths)[] caches =
        [
            ("NuGet-Pakete", "Heruntergeladene .NET-Pakete. Werden beim nächsten Build neu geladen – der erste Build dauert dann länger.",
                NuGetInfo,
                [Path.Combine(Profile, @".nuget\packages"), Path.Combine(Local, @"NuGet\v3-cache"), Path.Combine(Local, @"NuGet\plugins-cache")]),
            ("npm-Cache", "Zwischenspeicher von npm. Projekte selbst bleiben unberührt.", NpmInfo, [Path.Combine(Local, "npm-cache")]),
            ("Yarn-Cache", "Zwischenspeicher von Yarn.", null, [Path.Combine(Local, @"Yarn\Cache")]),
            ("pip-Cache", "Zwischenspeicher von Python-Paketen.", PipInfo, [Path.Combine(Local, @"pip\cache")]),
            ("Gradle-Cache", "Heruntergeladene Abhängigkeiten von Gradle-Builds.", null, [Path.Combine(Profile, @".gradle\caches")]),
            ("Visual-Studio-Cache", "Komponentencache von Visual Studio.", null, [Path.Combine(Local, @"Microsoft\VisualStudio\Packages")]),
        ];
        foreach (var (name, desc, info, paths) in caches)
            yield return new CleanupItem { Group = "Entwicklung", Name = name, Description = desc, Info = info, Glyph = "\uE943", Paths = [.. paths] };
    }

    private const string NuGetInfo =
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
        "Gleichwertig: „dotnet nuget locals all --clear“.";

    private const string NpmInfo =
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
        "Gleichwertig: „npm cache clean --force“.";

    private const string PipInfo =
        "Was ist das?\n" +
        "Der Zwischenspeicher von pip (%LOCALAPPDATA%\\pip\\cache): heruntergeladene Python-Pakete und lokal gebaute " +
        "Wheels. Installierte Pakete in Python oder in virtuellen Umgebungen liegen woanders und bleiben unberührt.\n\n" +
        "Was passiert beim Löschen?\n" +
        "pip lädt Pakete beim nächsten „pip install“ wieder von PyPI bzw. dem eingetragenen Index.\n\n" +
        "Risiken\n" +
        "• Pakete ohne fertiges Wheel (C-Erweiterungen) werden neu übersetzt – das kann Minuten dauern und einen " +
        "Compiler verlangen.\n" +
        "• Ohne Internet lassen sich keine neuen Umgebungen aufsetzen.\n\n" +
        "Gleichwertig: „pip cache purge“.";

    private static IEnumerable<CleanupItem> WslDisks()
    {
        List<WslDisk> disks;
        try { disks = Wsl.FindDisks(); }
        catch (Exception) { disks = []; }
        foreach (var d in disks)
            yield return new CleanupItem
            {
                Group = "WSL", Name = $"{d.Distro} – virtuelle Festplatte", Glyph = "", Kind = CleanupKind.Hint, Wsl = d,
                Paths = [d.VhdPath],
                Description = d.IsSparse
                    ? "Sparse ist an: Was Linux freigibt, gibt das Abbild von selbst an Windows zurück."
                    : "Sparse ist aus: Das Abbild wächst, schrumpft aber nie von selbst – in Linux gelöschte Dateien belegen unter Windows weiter Platz.",
                Info = Wsl.Info,
                ActionLabel = "Komprimieren …",
                ActionLabel2 = d.IsSparse ? "Sparse ausschalten …" : "Sparse einschalten …",
            };
    }

    private static IEnumerable<CleanupItem> Hints()
    {
        var downloads = Path.Combine(Profile, "Downloads");
        if (Directory.Exists(downloads))
            yield return new CleanupItem
            {
                Group = "Selbst prüfen", Name = "Downloads", Glyph = "\uE896", Kind = CleanupKind.Hint, Paths = [downloads],
                Description = "Installer und Archive bleiben hier oft liegen, lange nachdem sie gebraucht wurden.",
                ActionLabel = "Im Baum ansehen",
            };

        var system = Path.GetPathRoot(WinDir) ?? @"C:\";
        var hiberfil = Path.Combine(system, "hiberfil.sys");
        yield return new CleanupItem
        {
            Group = "Selbst prüfen", Name = "Ruhezustandsdatei (hiberfil.sys)", Glyph = "\uE708", Kind = CleanupKind.Hint, Paths = [hiberfil],
            Description = "So groß wie ein guter Teil des Arbeitsspeichers. Wer Ruhezustand und Schnellstart nicht braucht, schaltet sie als Administrator mit „powercfg /hibernate off“ ab.",
        };

        var windowsOld = Path.Combine(system, "Windows.old");
        if (Directory.Exists(windowsOld))
            yield return new CleanupItem
            {
                Group = "Selbst prüfen", Name = "Vorherige Windows-Installation", Glyph = "\uE7F8", Kind = CleanupKind.Hint, Paths = [windowsOld],
                Description = "Windows.old erlaubt die Rückkehr zur alten Version. Entfernen über die Windows-Einstellungen unter Speicher › Temporäre Dateien.",
                ActionLabel = "Einstellungen öffnen", Action = () => Open("ms-settings:storagesense"),
            };

        yield return new CleanupItem
        {
            Group = "Selbst prüfen", Name = "Speicheroptimierung von Windows", Glyph = "\uE713", Kind = CleanupKind.Hint,
            Description = "Windows kann temporäre Dateien, Papierkorb und Downloads regelmäßig selbst aufräumen.",
            ActionLabel = "Einstellungen öffnen", Action = () => Open("ms-settings:storagesense"),
        };
    }

    private static void Open(string target)
    {
        try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
        catch (Exception) { /* nicht verfuegbar */ }
    }

    // ---------- Messen ----------

    /// <summary>Misst, was beim Bereinigen frei wuerde, und setzt Hinweise (Programm laeuft, Adminrechte).</summary>
    public static void Measure(CleanupItem item, CancellationToken ct)
    {
        Interlocked.Exchange(ref item.LiveBytes, 0);
        Interlocked.Exchange(ref item.LiveFiles, 0);
        item.IsMeasuring = true;
        long size = 0, count = 0;
        try
        {
            switch (item.Kind)
            {
                case CleanupKind.RecycleBin:
                    (size, count) = Deleter.RecycleBinSize();
                    break;
                case CleanupKind.Hint when item.Wsl is { } disk:
                    // Groesse = geschaetzt freizugeben; das Abbild selbst steht in der Zusatzzeile
                    var est = Wsl.Estimate(disk);
                    size = est.Reclaimable ?? 0;
                    item.Detail = est.Text;
                    break;
                case CleanupKind.Hint:
                    foreach (var p in item.Paths)
                    {
                        if (File.Exists(p)) { size += FileLength(p); count++; }
                        else if (Directory.Exists(p)) SumFiles(item, p, null, "*", recurse: true, ct);
                    }
                    break;
                default:
                    var cutoff = item.OlderThan is { } t ? DateTime.UtcNow - t : (DateTime?)null;
                    var winDir = Normalize(WinDir);
                    foreach (var p in item.Paths.Where(Directory.Exists))
                    {
                        // Im Windows-Ordner selbst nur die oberste Ebene (MEMORY.DMP), nicht das ganze System
                        var recurse = !(item.Kind == CleanupKind.Files && Normalize(p) == winDir);
                        SumFiles(item, p, cutoff, item.Pattern ?? "*", recurse, ct);
                    }
                    break;
            }
            size += Interlocked.Read(ref item.LiveBytes);
            count += Interlocked.Read(ref item.LiveFiles);
        }
        finally { item.IsMeasuring = false; }

        var notes = new List<string>();
        var running = item.Processes.Any(n => Process.GetProcessesByName(n).Length > 0);
        item.Blocked = running;
        if (running) notes.Add($"{item.ProcessLabel ?? "Das Programm"} läuft – bitte schließen und „Neu prüfen“.");
        if (item.NeedsAdmin && !IsAdmin) notes.Add("Teils nur mit Adminrechten – ohne werden nur erreichbare Dateien gezählt und gelöscht.");
        if (item.Kind == CleanupKind.Hint && item.Name.StartsWith("Ruhezustand", StringComparison.Ordinal) && size == 0)
            notes.Add("Ruhezustand ist abgeschaltet – hier gibt es nichts zu holen.");
        item.Count = count;
        item.Size = size;
        item.Note = string.Join(" ", notes);
    }

    private static string Normalize(string p) => Path.GetFullPath(p).TrimEnd('\\');

    private static long FileLength(string path)
    {
        // hiberfil.sys laesst sich nicht oeffnen, aber ueber den Ordnereintrag messen
        try
        {
            var dir = Path.GetDirectoryName(path)!;
            var name = Path.GetFileName(path);
            var e = new FileSystemEnumerable<long>(dir, (ref FileSystemEntry x) => x.Length,
                new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = true })
            { ShouldIncludePredicate = (ref FileSystemEntry x) => !x.IsDirectory && x.FileName.Equals(name, StringComparison.OrdinalIgnoreCase) };
            return e.FirstOrDefault();
        }
        catch (Exception) { return 0; }
    }

    /// <summary>Threads je Bereich beim Zaehlen. Mehrere Bereiche laufen zugleich.</summary>
    private const int WalkWorkers = 8;

    private readonly record struct WalkEntry(bool IsDir, bool IsLink, string? DirName, long Length, DateTime ModifiedUtc, bool Matches);

    /// <summary>
    /// Zaehlt Dateien unter <paramref name="root"/> mit mehreren Threads und schreibt den
    /// Zwischenstand laufend in <see cref="CleanupItem.LiveBytes"/>/<see cref="CleanupItem.LiveFiles"/>.
    /// Gleiche Arbeitsliste wie der Scanner: jeder Thread nimmt den naechsten Ordner.
    /// Junctions und Links werden nie betreten.
    /// </summary>
    private static void SumFiles(CleanupItem item, string root, DateTime? cutoff, string pattern, bool recurse, CancellationToken outer)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(outer);
        var ct = cts.Token;
        var work = new System.Collections.Concurrent.ConcurrentStack<string>();
        using var available = new SemaphoreSlim(0);
        long pending = 1;
        var matchAll = pattern == "*";
        var options = new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = true, BufferSize = 64 * 1024 };
        work.Push(root);
        available.Release();

        void Run()
        {
            try
            {
                while (true)
                {
                    available.Wait(ct);
                    if (!work.TryPop(out var dir)) return;
                    var subdirs = new List<string>();
                    long bytes = 0, files = 0;
                    try
                    {
                        var e = new FileSystemEnumerable<WalkEntry>(dir, (ref FileSystemEntry x) => new WalkEntry(
                            x.IsDirectory,
                            (x.Attributes & FileAttributes.ReparsePoint) != 0,
                            x.IsDirectory ? x.FileName.ToString() : null,
                            x.Length,
                            x.LastWriteTimeUtc.UtcDateTime,
                            !x.IsDirectory && (matchAll || FileSystemName.MatchesSimpleExpression(pattern, x.FileName))), options);
                        foreach (var x in e)
                        {
                            if (x.IsDir) { if (recurse && !x.IsLink) subdirs.Add(Path.Combine(dir, x.DirName!)); continue; }
                            if (!x.Matches || (cutoff is { } c && x.ModifiedUtc >= c)) continue;
                            bytes += x.Length;
                            files++;
                        }
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
                    Interlocked.Add(ref item.LiveBytes, bytes);
                    Interlocked.Add(ref item.LiveFiles, files);

                    if (subdirs.Count > 0)
                    {
                        Interlocked.Add(ref pending, subdirs.Count);
                        work.PushRange([.. subdirs]);
                        available.Release(subdirs.Count);
                    }
                    if (Interlocked.Decrement(ref pending) == 0) available.Release(WalkWorkers);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception) { cts.Cancel(); }
        }

        var threads = Enumerable.Range(0, WalkWorkers).Select(_ => new Thread(Run, 512 * 1024) { IsBackground = true }).ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        outer.ThrowIfCancellationRequested();
    }

    // ---------- Bereinigen ----------

    public static Deleter.Result Clean(CleanupItem item, CancellationToken ct, DeleteProgress? progress = null)
    {
        if (item.Blocked || item.Kind == CleanupKind.Hint) return Deleter.Result.Empty;
        if (item.Kind == CleanupKind.RecycleBin)
        {
            var r = Deleter.EmptyRecycleBin();
            progress?.Add(r.FreedBytes, r.Deleted);
            return r;
        }

        var result = Deleter.Result.Empty;
        var winDir = Normalize(WinDir);
        foreach (var p in item.Paths.Where(Directory.Exists))
        {
            // Sicherheitsnetz: Nie einen geschuetzten Ordner selbst leeren (Windows nur per Muster, nur oberste Ebene)
            if (item.Kind == CleanupKind.Contents && Deleter.Refusal(p) is not null) continue;

            if (item.Kind == CleanupKind.Files)
            {
                var recurse = Normalize(p) != winDir;
                result = result.Add(DeleteMatching(p, item.Pattern ?? "*", recurse, ct, progress));
            }
            else result = result.Add(Deleter.DeleteContents(p, item.OlderThan, ct, progress));
        }
        return result;
    }

    private static Deleter.Result DeleteMatching(string dir, string pattern, bool recurse, CancellationToken ct, DeleteProgress? progress)
    {
        var result = Deleter.Result.Empty;
        List<string> files;
        try
        {
            files = new FileSystemEnumerable<string>(dir, (ref FileSystemEntry x) => x.ToFullPath(),
                new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = true, RecurseSubdirectories = recurse })
            {
                ShouldIncludePredicate = (ref FileSystemEntry x) => !x.IsDirectory && FileSystemName.MatchesSimpleExpression(pattern, x.FileName),
                ShouldRecursePredicate = (ref FileSystemEntry x) => (x.Attributes & FileAttributes.ReparsePoint) == 0,
            }.ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return new Deleter.Result(0, 0, 1, ex.Message); }

        foreach (var f in files)
        {
            ct.ThrowIfCancellationRequested();
            result = result.Add(Deleter.DeletePermanently(f, ct, progress));
        }
        return result;
    }
}
