using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace DiskTree;

/// <summary>Warum ein Prozess in der Liste steht.</summary>
public enum OrphanReason
{
    /// <summary>Elternprozess laeuft nicht mehr.</summary>
    ParentGone,
    /// <summary>Unter der Eltern-PID laeuft ein spaeter gestarteter Prozess - die PID wurde neu vergeben.</summary>
    ParentReused,
    /// <summary>Kein Waise: Kind von claude.exe, alt und ohne CPU-Last. Nur ein Hinweis.</summary>
    IdleClaudeChild,
}

/// <summary>Eine Zeile der Liste: ein verwaister Prozess samt seinem Unterbaum.</summary>
public sealed class OrphanCandidate : INotifyPropertyChanged
{
    public required ProcInfo Proc { get; init; }
    public required OrphanReason Reason { get; init; }
    public required ProcInfo? Parent { get; init; }
    public required int SubtreeCount { get; init; }
    public required long SubtreeWorkingSet { get; init; }
    public required long SubtreePrivateBytes { get; init; }
    public required string CommandLine { get; init; }
    /// <summary>null = darf beendet werden; sonst der Grund, warum nicht.</summary>
    public required string? Blocked { get; init; }

    public bool IsHint => Reason == OrphanReason.IdleClaudeChild;
    public bool CanKill => Blocked is null;

    private bool _isChecked;
    public bool IsChecked
    {
        get => _isChecked;
        set { if (_isChecked != value && (CanKill || !value)) { _isChecked = value; PropertyChanged?.Invoke(this, new(nameof(IsChecked))); } }
    }

    // Anzeige
    public string Name => Proc.Name;
    public int Pid => Proc.Pid;
    public string ReasonText => Reason switch
    {
        OrphanReason.ParentGone => Loc.T("Ram.ReasonGone"),
        OrphanReason.ParentReused => Loc.T("Ram.ReasonReused"),
        _ => Loc.T("Ram.ReasonIdle"),
    };
    public string ParentText => Reason switch
    {
        OrphanReason.ParentGone => Loc.F("Ram.ParentDead", Proc.ParentPid),
        OrphanReason.ParentReused => Loc.F("Ram.ParentNewer", Proc.ParentPid, Parent?.Name ?? "?"),
        _ => Loc.F("Ram.ParentAlive", Proc.ParentPid, Parent?.Name ?? "?"),
    };
    public string StartedText => Proc.Started.ToString("g", Loc.Instance.Culture);
    public string AgeText => Orphans.Age(DateTime.Now - Proc.Started);
    public string SubtreeText => SubtreeCount > 1 ? Loc.F("Ram.Subtree", SubtreeCount - 1) : "";
    public string WorkingSetText => Fmt.Size(SubtreeWorkingSet);
    public string PrivateText => Fmt.Size(SubtreePrivateBytes);
    public string StatusText => Blocked ?? (IsHint ? Loc.T("Ram.StillInUse") : "");

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// Findet verwaiste Prozesse (Elternprozess beendet oder PID neu vergeben) unter den Kandidaten-Namen
/// und beendet sie auf Wunsch - nie Session 0, Systemprozesse, fremde Konten oder den eigenen Baum.
/// </summary>
public static class Orphans
{
    public static readonly string[] DefaultFilter = ["node", "powershell", "pwsh", "conhost", "cmd", "python", "uv", "npx"];

    /// <summary>Nie beenden - unabhaengig von allem anderen.</summary>
    private static readonly HashSet<string> Protected = new(StringComparer.OrdinalIgnoreCase)
    {
        "System", "Idle", "Registry", "Secure System", "Memory Compression", "smss", "csrss", "wininit",
        "services", "lsass", "lsaiso", "winlogon", "svchost", "dwm", "explorer", "fontdrvhost", "sihost",
        "ctfmon", "vmmem", "vmmemWSL", "vmcompute", "wsl", "wslservice", "wslhost", "DiskTree",
    };

    private static string SettingsDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DiskTree");
    private static string FilterFile => Path.Combine(SettingsDir, "orphan-filter.txt");
    public static string LogFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DiskTree", "process-actions.log");

    /// <summary>Kandidaten-Namen ohne .exe, kleingeschrieben; gespeichert in %APPDATA%\DiskTree.</summary>
    public static string[] Filter
    {
        get
        {
            try
            {
                if (File.Exists(FilterFile))
                {
                    var names = Parse(File.ReadAllText(FilterFile));
                    if (names.Length > 0) return names;
                }
            }
            catch (Exception) { }
            return DefaultFilter;
        }
        set
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(FilterFile, string.Join(", ", value)); }
            catch (Exception) { }
        }
    }

    public static string[] Parse(string text) =>
        text.Split([',', ';', ' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(Base).Where(n => n.Length > 0).Distinct().ToArray();

    /// <summary>Name ohne .exe, kleingeschrieben.</summary>
    public static string Base(string name)
    {
        var n = name.Trim().ToLowerInvariant();
        return n.EndsWith(".exe", StringComparison.Ordinal) ? n[..^4] : n;
    }

    public static string Age(TimeSpan t) =>
        t.TotalDays >= 1 ? Loc.F("Ram.AgeDays", (int)t.TotalDays, t.Hours)
        : t.TotalHours >= 1 ? Loc.F("Ram.AgeHours", (int)t.TotalHours, t.Minutes)
        : Loc.F("Ram.AgeMinutes", Math.Max(0, (int)t.TotalMinutes));

    /// <summary>Echter Elternprozess: gleiche PID und nicht spaeter gestartet als das Kind.</summary>
    private static ProcInfo? RealParent(ProcInfo p, Dictionary<int, ProcInfo> byPid) =>
        byPid.TryGetValue(p.ParentPid, out var parent) && parent.Pid != p.Pid && parent.Started <= p.Started ? parent : null;

    /// <summary>
    /// Sucht Waisen unter den Kandidaten-Namen und - als Hinweis - alte, ruhige Kinder von claude.exe.
    /// <paramref name="later"/> ist ein zweiter Schnappschuss einige Sekunden spaeter fuer die CPU-Last.
    /// </summary>
    public static List<OrphanCandidate> Find(List<ProcInfo> procs, List<ProcInfo> later, IReadOnlyCollection<string> filter, double claudeHours)
    {
        var byPid = procs.ToDictionary(p => p.Pid);
        var laterByPid = later.ToDictionary(p => p.Pid);
        var children = new Dictionary<int, List<ProcInfo>>();
        foreach (var p in procs)
            if (RealParent(p, byPid) is { } parent)
                (children.TryGetValue(parent.Pid, out var l) ? l : children[parent.Pid] = []).Add(p);

        IEnumerable<ProcInfo> Subtree(ProcInfo root)
        {
            var stack = new Stack<ProcInfo>([root]);
            while (stack.Count > 0)
            {
                var x = stack.Pop();
                yield return x;
                if (children.TryGetValue(x.Pid, out var kids)) foreach (var k in kids) stack.Push(k);
            }
        }

        // Eigener Baum: DiskTree, seine Vorfahren (z. B. das npx-Terminal) und seine Nachfahren
        var own = new HashSet<int>();
        if (byPid.TryGetValue(Environment.ProcessId, out var self))
        {
            foreach (var d in Subtree(self)) own.Add(d.Pid);
            for (var a = RealParent(self, byPid); a is not null; a = RealParent(a, byPid)) own.Add(a.Pid);
        }

        var names = new HashSet<string>(filter.Select(Base));
        var now = DateTime.Now;
        var result = new List<OrphanCandidate>();
        foreach (var p in procs)
        {
            if (p.SessionId == 0 || p.Pid <= 4) continue;
            OrphanReason? reason = null;
            var parentEntry = byPid.GetValueOrDefault(p.ParentPid);
            if (names.Contains(Base(p.Name)))
            {
                if (parentEntry is null) reason = OrphanReason.ParentGone;
                else if (parentEntry.Started > p.Started) reason = OrphanReason.ParentReused;
            }
            // Ein claude.exe unter claude.exe ist eine Sitzung, kein Hilfsprozess - nie als Hinweis
            if (reason is null && parentEntry is not null && parentEntry.Started <= p.Started
                && Base(parentEntry.Name) == "claude" && Base(p.Name) != "claude" && (now - p.Started).TotalHours >= claudeHours
                && laterByPid.TryGetValue(p.Pid, out var l2) && l2.Started == p.Started
                && Subtree(p).Sum(x => (laterByPid.TryGetValue(x.Pid, out var y) && y.Started == x.Started ? y.CpuTicks : x.CpuTicks) - x.CpuTicks) < 100_000)
                reason = OrphanReason.IdleClaudeChild;
            if (reason is not { } r) continue;

            var tree = Subtree(p).ToList();
            result.Add(new OrphanCandidate
            {
                Proc = p,
                Reason = r,
                Parent = parentEntry,
                SubtreeCount = tree.Count,
                SubtreeWorkingSet = tree.Sum(x => x.WorkingSet),
                SubtreePrivateBytes = tree.Sum(x => x.PrivateBytes),
                CommandLine = ProcessSnapshot.CommandLine(p.Pid) ?? "",
                Blocked = WhyNot(tree, own),
            });
        }
        return result.OrderBy(c => c.IsHint).ThenByDescending(c => c.SubtreePrivateBytes).ToList();
    }

    /// <summary>Grund, warum dieser Baum nicht beendet werden darf, oder null.</summary>
    private static string? WhyNot(List<ProcInfo> tree, HashSet<int> own)
    {
        foreach (var x in tree)
        {
            if (own.Contains(x.Pid)) return Loc.T("Ram.BlockOwn");
            if (x.SessionId == 0) return Loc.T("Ram.BlockSession0");
            if (Protected.Contains(Base(x.Name)) || Protected.Contains(x.Name)) return Loc.F("Ram.BlockSystem", x.Name);
            var mine = ProcessSnapshot.IsMine(x.Pid);
            if (mine == false) return Loc.F("Ram.BlockOtherUser", x.Name);
            if (mine is null) return Loc.F("Ram.BlockNoAccess", x.Name);
        }
        return null;
    }

    // ---------- Beenden ----------

    /// <summary>
    /// Beendet den Baum eines Kandidaten: erst PID und Startzeit gegen einen frischen Schnappschuss pruefen,
    /// dann taskkill /T, und nur wenn der Prozess danach noch lebt, taskkill /T /F. Alles ins Protokoll.
    /// </summary>
    public static (bool Ok, string Message) Kill(OrphanCandidate c)
    {
        var p = c.Proc;
        var now = ProcessSnapshot.Take();
        var current = now.FirstOrDefault(x => x.Pid == p.Pid);
        if (current is null)
        {
            Log("skip", c, "bereits beendet");
            return (true, Loc.T("Ram.AlreadyGone"));
        }
        if (current.Started != p.Started)
        {
            Log("skip", c, $"PID neu vergeben an {current.Name}, gestartet {current.Started:O}");
            return (false, Loc.F("Ram.PidReused", p.Pid, current.Name));
        }
        // Sicherheitsregeln auf dem frischen Stand erneut anwenden
        string? block;
        if (c.IsHint) block = RecheckHint(now, current);
        else
        {
            var fresh = Find(now, now, [Base(p.Name)], double.MaxValue).FirstOrDefault(x => x.Pid == p.Pid && x.Proc.Started == p.Started && !x.IsHint);
            block = fresh is null ? Loc.T("Ram.NoLongerOrphan") : fresh.Blocked;
        }
        if (block is not null)
        {
            Log("skip", c, "Sicherheitspruefung: " + block);
            return (false, block);
        }

        var first = TaskKill(p.Pid, force: false);
        if (WaitGone(p, TimeSpan.FromSeconds(3)))
        {
            Log("taskkill /T", c, "beendet");
            return (true, Loc.T("Ram.Killed"));
        }
        // Nochmals pruefen, bevor mit /F nachgefasst wird
        var still = ProcessSnapshot.Take().FirstOrDefault(x => x.Pid == p.Pid);
        if (still is null || still.Started != p.Started)
        {
            Log("taskkill /T", c, "beendet");
            return (true, Loc.T("Ram.Killed"));
        }
        var forced = TaskKill(p.Pid, force: true);
        var ok = WaitGone(p, TimeSpan.FromSeconds(5));
        Log("taskkill /T /F", c, ok ? "beendet (erzwungen)" : "laeuft noch: " + forced.Trim());
        return ok ? (true, Loc.T("Ram.KilledForced")) : (false, first.Trim() + "\n" + forced.Trim());
    }

    /// <summary>Hinweis-Kandidaten (Kinder von Claude) haben einen lebenden Elternprozess - nur Besitz und Schutz pruefen.</summary>
    private static string? RecheckHint(List<ProcInfo> now, ProcInfo p)
    {
        var byPid = now.ToDictionary(x => x.Pid);
        if (byPid.TryGetValue(Environment.ProcessId, out var self))
            for (var a = RealParent(self, byPid); a is not null; a = RealParent(a, byPid))
                if (a.Pid == p.Pid) return Loc.T("Ram.BlockOwn");
        if (p.SessionId == 0) return Loc.T("Ram.BlockSession0");
        if (Protected.Contains(Base(p.Name))) return Loc.F("Ram.BlockSystem", p.Name);
        return ProcessSnapshot.IsMine(p.Pid) == true ? null : Loc.F("Ram.BlockOtherUser", p.Name);
    }

    private static bool WaitGone(ProcInfo p, TimeSpan timeout)
    {
        var until = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < until)
        {
            var x = ProcessSnapshot.Take().FirstOrDefault(y => y.Pid == p.Pid);
            if (x is null || x.Started != p.Started) return true;
            Thread.Sleep(250);
        }
        return false;
    }

    private static string TaskKill(int pid, bool force)
    {
        var exe = Path.Combine(Environment.SystemDirectory, "taskkill.exe");
        List<string> args = ["/PID", pid.ToString(), "/T"];
        if (force) args.Add("/F");
        try
        {
            using var proc = Process.Start(new ProcessStartInfo(exe, args)
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true,
            })!;
            var o = proc.StandardOutput.ReadToEndAsync();
            var e = proc.StandardError.ReadToEndAsync();
            proc.WaitForExit(15000);
            return o.Result + e.Result;
        }
        catch (Exception ex) { return ex.Message; }
    }

    /// <summary>
    /// Eine Zeile je Aktion. Bewusst ohne Befehlszeile - darin stehen bei MCP-Servern oft Schluessel.
    /// </summary>
    private static void Log(string action, OrphanCandidate c, string result)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFile)!);
            var p = c.Proc;
            var line = string.Join('\t',
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), action, $"PID {p.Pid}", p.Name,
                $"gestartet {p.Started:yyyy-MM-dd HH:mm:ss}", $"Eltern-PID {p.ParentPid} ({c.Reason})",
                $"Prozesse {c.SubtreeCount}", $"WS {c.SubtreeWorkingSet >> 20} MB", $"Privat {c.SubtreePrivateBytes >> 20} MB", result);
            File.AppendAllText(LogFile, line + Environment.NewLine, new UTF8Encoding(false));
        }
        catch (Exception) { /* Protokoll darf das Beenden nicht verhindern */ }
    }
}
