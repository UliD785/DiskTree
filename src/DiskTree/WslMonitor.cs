using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace DiskTree;

/// <summary>Ein virtueller Prozessor der WSL-VM.</summary>
public sealed record WslCpu(int Index, string Model, double Mhz, double Load);

/// <summary>Eine Messung, etwa jede Sekunde. Gilt fuer die ganze WSL-VM, ausser Disk (Abbild der Distribution).</summary>
public sealed record WslSample(
    double TotalLoad,
    IReadOnlyList<WslCpu> Cpus,
    long MemTotal, long MemUsed, long MemCache,
    long SwapTotal, long SwapUsed,
    string DiskDevice, long DiskSize, long DiskUsed, long DiskFree,
    double ReadBytesPerSec, double WriteBytesPerSec);

/// <summary>
/// Misst in einer laufenden Distribution: ein einziger wsl.exe-Prozess liest jede Sekunde /proc und df
/// und schreibt es auf die Standardausgabe. Startet die Distribution, falls sie nicht laeuft - deshalb
/// startet das Fenster ihn nur, wenn sie ohnehin laeuft oder der Nutzer es ausdruecklich will.
/// </summary>
public sealed class WslSampler : IDisposable
{
    // Nur POSIX-sh, grep, df und cat - laeuft auch in Alpine (busybox)
    private const string Script =
        "while :; do " +
        "echo @@begin; cat /proc/uptime; " +
        "echo @@stat; grep '^cpu' /proc/stat; " +
        "echo @@mem; cat /proc/meminfo; " +
        "echo @@cpuinfo; grep -E '^(processor|model name|cpu MHz|Hardware)' /proc/cpuinfo; " +
        "echo @@df; df -P -k / | tail -n 1; " +
        "echo @@disk; cat /proc/diskstats; " +
        "echo @@end; sleep 1; done";

    private readonly string _distro;
    private Process? _process;
    private volatile bool _disposed;

    // Vorheriger Stand fuer Raten und Auslastung
    private double _lastUptime;
    private Dictionary<string, (long Busy, long Total)> _lastCpu = [];
    private (long Read, long Write)? _lastDisk;

    /// <summary>Neue Messung (Hintergrund-Thread).</summary>
    public event Action<WslSample>? Sampled;
    /// <summary>Der Messprozess endete von selbst; Text ist seine Fehlerausgabe (Hintergrund-Thread).</summary>
    public event Action<string>? Stopped;

    public WslSampler(string distro) => _distro = distro;

    public void Start()
    {
        var psi = new ProcessStartInfo("wsl.exe", ["-d", _distro, "--exec", "sh", "-c", Script])
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
        };
        psi.Environment["WSL_UTF8"] = "1";
        var p = _process = Process.Start(psi)!;
        var err = new StringBuilder();
        p.ErrorDataReceived += (_, e) => { if (e.Data is not null) lock (err) err.AppendLine(e.Data); };
        p.BeginErrorReadLine();
        _ = Task.Run(() =>
        {
            try { ReadLoop(p.StandardOutput); }
            catch (Exception ex) { lock (err) err.AppendLine(ex.Message); }
            if (!_disposed)
            {
                try { p.WaitForExit(2000); } catch (Exception) { }
                string text;
                lock (err) text = err.ToString().Replace("\0", "").Trim();
                Stopped?.Invoke(text);
            }
        });
    }

    private void ReadLoop(StreamReader reader)
    {
        var block = new List<string>(256);
        string? line;
        while (!_disposed && (line = reader.ReadLine()) is not null)
        {
            if (line == "@@begin") { block.Clear(); continue; }
            if (line == "@@end")
            {
                var s = Parse(block);
                if (s is not null && !_disposed) Sampled?.Invoke(s);
                continue;
            }
            block.Add(line);
        }
    }

    /// <summary>Wertet einen Block aus; die erste Messung liefert noch keine Raten und gibt null zurueck.</summary>
    internal WslSample? Parse(List<string> lines)
    {
        string section = "uptime";
        double uptime = 0;
        var cpuNow = new Dictionary<string, (long Busy, long Total)>();
        var mem = new Dictionary<string, long>();
        var cpuModels = new List<(int Index, string Model, double Mhz)>();
        int curIdx = -1; string curModel = ""; double curMhz = 0; string hardware = "";
        string dfDevice = ""; long dfSize = 0, dfUsed = 0, dfFree = 0;
        var diskLines = new List<string>();

        void FlushCpu() { if (curIdx >= 0) cpuModels.Add((curIdx, curModel, curMhz)); curIdx = -1; curModel = ""; curMhz = 0; }

        foreach (var l in lines)
        {
            if (l.StartsWith("@@", StringComparison.Ordinal)) { if (section == "cpuinfo") FlushCpu(); section = l[2..]; continue; }
            switch (section)
            {
                case "uptime":
                    double.TryParse(l.Split(' ', 2)[0], NumberStyles.Float, CultureInfo.InvariantCulture, out uptime);
                    break;
                case "stat":
                {
                    var f = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (f.Length < 5) break;
                    long sum = 0;
                    for (int i = 1; i < f.Length && i <= 8; i++) sum += long.Parse(f[i], CultureInfo.InvariantCulture);
                    long idle = long.Parse(f[4], CultureInfo.InvariantCulture) + (f.Length > 5 ? long.Parse(f[5], CultureInfo.InvariantCulture) : 0);
                    cpuNow[f[0]] = (sum - idle, sum);
                    break;
                }
                case "mem":
                {
                    var m = Regex.Match(l, @"^(\w+(?:\(\w+\))?):\s+(\d+)");
                    if (m.Success) mem[m.Groups[1].Value] = long.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) * 1024;
                    break;
                }
                case "cpuinfo":
                {
                    var kv = l.Split(':', 2);
                    if (kv.Length < 2) break;
                    var key = kv[0].Trim(); var val = kv[1].Trim();
                    if (key == "processor") { FlushCpu(); int.TryParse(val, out curIdx); }
                    else if (key == "model name") curModel = val;
                    else if (key == "cpu MHz") double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out curMhz);
                    else if (key == "Hardware") hardware = val;
                    break;
                }
                case "df":
                {
                    var f = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (f.Length >= 4 && long.TryParse(f[1], out var size) && long.TryParse(f[2], out var used) && long.TryParse(f[3], out var avail))
                    {
                        dfDevice = f[0]; dfSize = size * 1024; dfUsed = used * 1024; dfFree = avail * 1024;
                    }
                    break;
                }
                case "disk":
                    diskLines.Add(l);
                    break;
            }
        }
        if (section == "cpuinfo") FlushCpu();

        // Lese-/Schreibrate des Geraets, auf dem / liegt (Sektoren zu 512 Byte)
        (long Read, long Write)? diskNow = null;
        var devName = Path.GetFileName(dfDevice);
        foreach (var d in diskLines)
        {
            var f = d.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (f.Length > 9 && f[2] == devName)
            {
                diskNow = (long.Parse(f[5], CultureInfo.InvariantCulture) * 512, long.Parse(f[9], CultureInfo.InvariantCulture) * 512);
                break;
            }
        }

        var dt = uptime - _lastUptime;
        var first = _lastCpu.Count == 0 || dt <= 0;
        double Load(string key) =>
            cpuNow.TryGetValue(key, out var now) && _lastCpu.TryGetValue(key, out var before) && now.Total > before.Total
                ? Math.Clamp((double)(now.Busy - before.Busy) / (now.Total - before.Total), 0, 1)
                : 0;

        var total = Load("cpu");
        var cpus = cpuNow.Keys.Where(k => k.Length > 3)
            .Select(k => int.TryParse(k[3..], out var n) ? n : -1).Where(n => n >= 0).OrderBy(n => n)
            .Select(n =>
            {
                var info = cpuModels.FirstOrDefault(c => c.Index == n);
                var model = info.Model is { Length: > 0 } m ? m : hardware;
                return new WslCpu(n, model, info.Mhz, Load("cpu" + n));
            }).ToList();

        double readRate = 0, writeRate = 0;
        if (diskNow is { } dn && _lastDisk is { } ld && dt > 0)
        {
            readRate = Math.Max(0, (dn.Read - ld.Read) / dt);
            writeRate = Math.Max(0, (dn.Write - ld.Write) / dt);
        }

        _lastUptime = uptime;
        _lastCpu = cpuNow;
        _lastDisk = diskNow;
        if (first) return null;

        long Get(string k) => mem.TryGetValue(k, out var v) ? v : 0;
        var memTotal = Get("MemTotal");
        var memAvail = mem.ContainsKey("MemAvailable") ? Get("MemAvailable") : Get("MemFree") + Get("Cached") + Get("Buffers");
        var swapTotal = Get("SwapTotal");
        return new WslSample(total, cpus,
            memTotal, Math.Max(0, memTotal - memAvail), Get("Cached") + Get("Buffers"),
            swapTotal, Math.Max(0, swapTotal - Get("SwapFree")),
            dfDevice, dfSize, dfUsed, dfFree, readRate, writeRate);
    }

    public void Dispose()
    {
        _disposed = true;
        try { if (_process is { HasExited: false } p) p.Kill(entireProcessTree: true); } catch (Exception) { }
        _process?.Dispose();
    }
}

/// <summary>Werte des Rechners selbst - Obergrenzen fuer die Einstellungen.</summary>
public static class HostInfo
{
    public static int LogicalProcessors => Environment.ProcessorCount;

    public static long PhysicalMemory => GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;

    public static string CpuName
    {
        get
        {
            try
            {
                using var k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                return (k?.GetValue("ProcessorNameString") as string)?.Trim() ?? "";
            }
            catch (Exception) { return ""; }
        }
    }
}

/// <summary>
/// Liest und schreibt processors, memory und swap im Abschnitt [wsl2] von %USERPROFILE%\.wslconfig.
/// Alle anderen Zeilen, Kommentare und Abschnitte bleiben unveraendert. null heisst: Schluessel entfernen,
/// WSL nimmt dann seinen Standard.
/// </summary>
public sealed class WslConfig
{
    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".wslconfig");

    public int? Processors { get; set; }
    public long? Memory { get; set; }
    public long? Swap { get; set; }

    /// <summary>WSL-Standard ohne Eintrag: alle logischen Prozessoren.</summary>
    public static int DefaultProcessors => HostInfo.LogicalProcessors;
    /// <summary>WSL-Standard ohne Eintrag: die Haelfte des Arbeitsspeichers.</summary>
    public static long DefaultMemory => HostInfo.PhysicalMemory / 2;
    /// <summary>WSL-Standard ohne Eintrag: ein Viertel des WSL-Speichers, aufgerundet auf ganze GB.</summary>
    public static long DefaultSwap(long memory) => (long)Math.Ceiling(memory / 4.0 / (1L << 30)) * (1L << 30);

    public static WslConfig Load(string? path = null)
    {
        var c = new WslConfig();
        path ??= DefaultPath;
        if (!File.Exists(path)) return c;
        foreach (var (key, value) in Wsl2Entries(File.ReadAllLines(path)))
        {
            switch (key)
            {
                case "processors": if (int.TryParse(value, out var n) && n > 0) c.Processors = n; break;
                case "memory": c.Memory = ParseSize(value); break;
                case "swap": c.Swap = ParseSize(value); break;
            }
        }
        return c;
    }

    private static IEnumerable<(string Key, string Value)> Wsl2Entries(string[] lines)
    {
        var inWsl2 = false;
        foreach (var raw in lines)
        {
            var l = raw.Trim();
            if (l.StartsWith('[')) { inWsl2 = l.Equals("[wsl2]", StringComparison.OrdinalIgnoreCase); continue; }
            if (!inWsl2 || l.StartsWith('#') || l.StartsWith(';')) continue;
            var kv = l.Split('=', 2);
            if (kv.Length == 2) yield return (kv[0].Trim().ToLowerInvariant(), StripComment(kv[1]).Trim());
        }
    }

    private static string StripComment(string v)
    {
        var i = v.IndexOfAny(['#', ';']);
        return i >= 0 ? v[..i] : v;
    }

    /// <summary>"20GB", "512MB", "4G", "1024" (Byte) - null, wenn nicht lesbar.</summary>
    public static long? ParseSize(string s)
    {
        var m = Regex.Match(s.Trim(), @"^(\d+(?:\.\d+)?)\s*([KMGT]?)B?$", RegexOptions.IgnoreCase);
        if (!m.Success) return null;
        var v = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        var shift = m.Groups[2].Value.ToUpperInvariant() switch { "K" => 10, "M" => 20, "G" => 30, "T" => 40, _ => 0 };
        return (long)(v * Math.Pow(2, shift));
    }

    public static string FormatSize(long bytes) =>
        bytes % (1L << 30) == 0 ? $"{bytes >> 30}GB" : $"{Math.Max(1, bytes >> 20)}MB";

    /// <summary>Schreibt die drei Werte; legt vorher eine Sicherung .wslconfig.disktree-backup an.</summary>
    public void Save(string? path = null)
    {
        path ??= DefaultPath;
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : [];
        if (File.Exists(path)) File.Copy(path, path + ".disktree-backup", overwrite: true);

        var wanted = new Dictionary<string, string?>
        {
            ["processors"] = Processors?.ToString(CultureInfo.InvariantCulture),
            ["memory"] = Memory is { } m ? FormatSize(m) : null,
            ["swap"] = Swap is { } s ? FormatSize(s) : null,
        };

        // Abschnitt [wsl2] finden, sonst am Ende anlegen
        var start = lines.FindIndex(l => l.Trim().Equals("[wsl2]", StringComparison.OrdinalIgnoreCase));
        if (start < 0)
        {
            if (wanted.Values.All(v => v is null)) return;
            if (lines.Count > 0 && lines[^1].Trim().Length > 0) lines.Add("");
            lines.Add("[wsl2]");
            start = lines.Count - 1;
        }
        var end = lines.FindIndex(start + 1, l => l.TrimStart().StartsWith('['));
        if (end < 0) end = lines.Count;

        var done = new HashSet<string>();
        for (int i = end - 1; i > start; i--)
        {
            var t = lines[i].Trim();
            if (t.StartsWith('#') || t.StartsWith(';')) continue;
            var kv = t.Split('=', 2);
            if (kv.Length != 2) continue;
            var key = kv[0].Trim().ToLowerInvariant();
            if (!wanted.TryGetValue(key, out var val)) continue;
            if (val is null || !done.Add(key)) { lines.RemoveAt(i); end--; }
            else lines[i] = $"{key}={val}";
        }
        // Fehlende Schluessel direkt unter die Abschnittszeile
        var insert = start + 1;
        foreach (var (key, val) in wanted)
            if (val is not null && !done.Contains(key)) lines.Insert(insert++, $"{key}={val}");

        File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n", new UTF8Encoding(false));
    }
}
