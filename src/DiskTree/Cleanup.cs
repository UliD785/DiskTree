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

    private long _size = -1;
    private long _count;
    private bool _isChecked;
    private string _note = "";
    private bool _blocked;

    public long Size { get => _size; set { _size = value; Changed(); Changed(nameof(SizeText)); Changed(nameof(CanSelect)); } }
    public long Count { get => _count; set { _count = value; Changed(); } }
    public string SizeText => _size < 0 ? "…" : Kind == CleanupKind.Hint && _size == 0 ? "" : Fmt.Size(_size);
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
        (string name, string userData, string process)[] chromium =
        [
            ("Google Chrome", Path.Combine(Local, @"Google\Chrome\User Data"), "chrome"),
            ("Microsoft Edge", Path.Combine(Local, @"Microsoft\Edge\User Data"), "msedge"),
            ("Brave", Path.Combine(Local, @"BraveSoftware\Brave-Browser\User Data"), "brave"),
            ("Vivaldi", Path.Combine(Local, @"Vivaldi\User Data"), "vivaldi"),
            ("Opera", Path.Combine(Local, @"Opera Software\Opera Stable"), "opera"),
        ];
        foreach (var (name, userData, process) in chromium)
        {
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

        var firefox = Path.Combine(Local, @"Mozilla\Firefox\Profiles");
        if (Directory.Exists(firefox))
        {
            var paths = new List<string>();
            try
            {
                foreach (var p in Directory.EnumerateDirectories(firefox))
                    paths.AddRange(new[] { "cache2", "startupCache", "thumbnails", "shader-cache" }.Select(c => Path.Combine(p, c)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            yield return new CleanupItem
            {
                Group = "Browser", Name = "Mozilla Firefox – Cache", Glyph = "\uE774", Recommended = true,
                Description = "Zwischengespeicherte Seiten und Bilder aller Profile. Lesezeichen, Verlauf und Anmeldungen bleiben erhalten.",
                Paths = paths, Processes = ["firefox"], ProcessLabel = "Firefox",
            };
        }
    }

    private static IEnumerable<CleanupItem> DeveloperCaches()
    {
        (string name, string desc, string[] paths)[] caches =
        [
            ("NuGet-Pakete", "Heruntergeladene .NET-Pakete. Werden beim nächsten Build neu geladen – der erste Build dauert dann länger.",
                [Path.Combine(Profile, @".nuget\packages"), Path.Combine(Local, @"NuGet\v3-cache"), Path.Combine(Local, @"NuGet\plugins-cache")]),
            ("npm-Cache", "Zwischenspeicher von npm. Projekte selbst bleiben unberührt.", [Path.Combine(Local, "npm-cache")]),
            ("Yarn-Cache", "Zwischenspeicher von Yarn.", [Path.Combine(Local, @"Yarn\Cache")]),
            ("pip-Cache", "Zwischenspeicher von Python-Paketen.", [Path.Combine(Local, @"pip\cache")]),
            ("Gradle-Cache", "Heruntergeladene Abhängigkeiten von Gradle-Builds.", [Path.Combine(Profile, @".gradle\caches")]),
            ("Visual-Studio-Cache", "Komponentencache von Visual Studio.", [Path.Combine(Local, @"Microsoft\VisualStudio\Packages")]),
        ];
        foreach (var (name, desc, paths) in caches)
            yield return new CleanupItem { Group = "Entwicklung", Name = name, Description = desc, Glyph = "\uE943", Paths = [.. paths] };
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
        long size = 0, count = 0;
        switch (item.Kind)
        {
            case CleanupKind.RecycleBin:
                (size, count) = Deleter.RecycleBinSize();
                break;
            case CleanupKind.Hint:
                foreach (var p in item.Paths)
                {
                    if (File.Exists(p)) { size += FileLength(p); count++; }
                    else if (Directory.Exists(p)) { var (s, c) = SumFiles(p, null, "*", ct, recurse: true); size += s; count += c; }
                }
                break;
            default:
                var cutoff = item.OlderThan is { } t ? DateTime.UtcNow - t : (DateTime?)null;
                var winDir = Normalize(WinDir);
                foreach (var p in item.Paths.Where(Directory.Exists))
                {
                    // Im Windows-Ordner selbst nur die oberste Ebene (MEMORY.DMP), nicht das ganze System
                    var recurse = !(item.Kind == CleanupKind.Files && Normalize(p) == winDir);
                    var (s, c) = SumFiles(p, cutoff, item.Pattern ?? "*", ct, recurse);
                    size += s; count += c;
                }
                break;
        }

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

    private static (long size, long count) SumFiles(string dir, DateTime? cutoff, string pattern, CancellationToken ct, bool recurse)
    {
        long size = 0, count = 0;
        try
        {
            var e = new FileSystemEnumerable<(long len, DateTime mod)>(dir, (ref FileSystemEntry x) => (x.Length, x.LastWriteTimeUtc.UtcDateTime),
                new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = true, RecurseSubdirectories = recurse })
            {
                ShouldIncludePredicate = (ref FileSystemEntry x) => !x.IsDirectory && FileSystemName.MatchesSimpleExpression(pattern, x.FileName),
                // Nie in Junctions oder Links hinein
                ShouldRecursePredicate = (ref FileSystemEntry x) => (x.Attributes & FileAttributes.ReparsePoint) == 0,
            };
            foreach (var (len, mod) in e)
            {
                ct.ThrowIfCancellationRequested();
                if (cutoff is { } c && mod >= c) continue;
                size += len;
                count++;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return (size, count);
    }

    // ---------- Bereinigen ----------

    public static Deleter.Result Clean(CleanupItem item, CancellationToken ct)
    {
        if (item.Blocked || item.Kind == CleanupKind.Hint) return Deleter.Result.Empty;
        if (item.Kind == CleanupKind.RecycleBin) return Deleter.EmptyRecycleBin();

        var result = Deleter.Result.Empty;
        var winDir = Normalize(WinDir);
        foreach (var p in item.Paths.Where(Directory.Exists))
        {
            // Sicherheitsnetz: Nie einen geschuetzten Ordner selbst leeren (Windows nur per Muster, nur oberste Ebene)
            if (item.Kind == CleanupKind.Contents && Deleter.Refusal(p) is not null) continue;

            if (item.Kind == CleanupKind.Files)
            {
                var recurse = Normalize(p) != winDir;
                result = result.Add(DeleteMatching(p, item.Pattern ?? "*", recurse, ct));
            }
            else result = result.Add(Deleter.DeleteContents(p, item.OlderThan, ct));
        }
        return result;
    }

    private static Deleter.Result DeleteMatching(string dir, string pattern, bool recurse, CancellationToken ct)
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
            result = result.Add(Deleter.DeletePermanently(f, ct));
        }
        return result;
    }
}
