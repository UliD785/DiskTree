using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace DiskTree;

/// <summary>Virtuelle Festplatte (ext4.vhdx) einer WSL-Distribution.</summary>
public sealed record WslDisk(string Distro, string VhdPath, long FileSize, long Allocated, bool IsSparse);

/// <summary>Ergebnis der Schaetzung: wie viel Komprimieren etwa bringt.</summary>
public sealed record WslEstimate(long? Reclaimable, string Text);

/// <summary>
/// Findet die virtuellen Festplatten von WSL 2, liest den Sparse-Zustand und ruft wsl.exe fuer
/// Sparse und Komprimieren auf. Liest nie in die Distribution hinein, solange sie nicht ohnehin laeuft -
/// ein Start nur zum Messen wuerde ihre Dienste hochfahren.
/// </summary>
public static class Wsl
{
    public const string Info =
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
        "der echte Gewinn liegt meist etwas darunter.";

    private static string? _help;

    /// <summary>Hilfetext von wsl.exe - daran erkennt man, was diese WSL-Version kann.</summary>
    private static string Help => _help ??= Run(["--help"], TimeSpan.FromSeconds(15)).Output;

    public static bool CanCompact => Help.Contains("--compact", StringComparison.Ordinal);
    public static bool CanSetSparse => Help.Contains("--set-sparse", StringComparison.Ordinal);
    /// <summary>Diese WSL-Version haelt Sparse fuer riskant und verlangt eine ausdrueckliche Bestaetigung.</summary>
    public static bool SparseNeedsUnsafe => Help.Contains("--allow-unsafe", StringComparison.Ordinal);

    /// <summary>Alle registrierten WSL-2-Distributionen mit ihrem Abbild.</summary>
    public static List<WslDisk> FindDisks()
    {
        var list = new List<WslDisk>();
        using var lxss = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Lxss");
        if (lxss is null) return list;
        foreach (var id in lxss.GetSubKeyNames())
        {
            using var k = lxss.OpenSubKey(id);
            if (k?.GetValue("DistributionName") is not string name || k.GetValue("BasePath") is not string basePath) continue;
            if (basePath.StartsWith(@"\\?\", StringComparison.Ordinal)) basePath = basePath[4..];
            var vhd = Path.Combine(basePath, k.GetValue("VhdFileName") as string ?? "ext4.vhdx");
            var fi = new FileInfo(vhd);
            if (!fi.Exists) continue;   // WSL 1 oder verschoben
            list.Add(new WslDisk(name, vhd, fi.Length, AllocatedSize(vhd), (fi.Attributes & FileAttributes.SparseFile) != 0));
        }
        return list.OrderBy(d => d.Distro, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Laufende Distributionen; leer, wenn WSL nicht antwortet.</summary>
    public static HashSet<string> Running()
    {
        var r = Run(["--list", "--running", "--quiet"], TimeSpan.FromSeconds(15));
        return r.ExitCode == 0
            ? r.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : [];
    }

    /// <summary>Schaetzt, was Komprimieren bringt. Fragt Linux nur, wenn die Distribution schon laeuft.</summary>
    public static WslEstimate Estimate(WslDisk d)
    {
        var allocated = AllocatedSize(d.VhdPath);
        var head = $"Abbild belegt {Fmt.Size(allocated)}";
        if (!Running().Contains(d.Distro))
            return new WslEstimate(null, $"{head}. Läuft gerade nicht – die Belegung in Linux ist unbekannt, die Schätzung fehlt deshalb.");

        var df = Run(["-d", d.Distro, "--", "df", "-B1", "--output=used", "/"], TimeSpan.FromSeconds(20));
        var used = df.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(l => long.TryParse(l, out var v) ? v : -1).LastOrDefault(v => v >= 0, -1);
        if (used < 0) return new WslEstimate(null, $"{head}. Die Belegung in Linux ließ sich nicht lesen.");

        var gain = Math.Max(0, allocated - used);
        return d.IsSparse
            ? new WslEstimate(gain, $"{head}, in Linux belegt {Fmt.Size(used)}. Sparse gibt Platz laufend zurück – Komprimieren bringt geschätzt {Fmt.Size(gain)}.")
            : new WslEstimate(gain, $"{head}, in Linux belegt {Fmt.Size(used)} – Komprimieren gibt geschätzt etwa {Fmt.Size(gain)} frei.");
    }

    /// <summary>Haelt die Distribution an und schaltet Sparse um.</summary>
    public static (bool Ok, string Message) SetSparse(WslDisk d, bool on)
    {
        if (!CanSetSparse) return (false, "Diese WSL-Version kennt „--set-sparse“ nicht. Bitte WSL aktualisieren: „wsl --update“.");
        var stop = Run(["--terminate", d.Distro], TimeSpan.FromMinutes(1));
        if (stop.ExitCode != 0) return (false, "Die Distribution ließ sich nicht anhalten.\n\n" + stop.Output);
        string[] args = on && SparseNeedsUnsafe
            ? ["--manage", d.Distro, "--set-sparse", "true", "--allow-unsafe"]
            : ["--manage", d.Distro, "--set-sparse", on ? "true" : "false"];
        var r = Run(args, TimeSpan.FromMinutes(10));
        return (r.ExitCode == 0, r.Output.Trim());
    }

    /// <summary>Haelt die Distribution an und komprimiert ihr Abbild. Liefert die freigegebenen Bytes.</summary>
    public static (bool Ok, long Freed, string Message) Compact(WslDisk d)
    {
        var before = AllocatedSize(d.VhdPath);
        (bool ok, string msg) result;
        if (CanCompact)
        {
            var stop = Run(["--terminate", d.Distro], TimeSpan.FromMinutes(1));
            if (stop.ExitCode != 0) return (false, 0, "Die Distribution ließ sich nicht anhalten.\n\n" + stop.Output);
            var r = Run(["--manage", d.Distro, "--compact"], TimeSpan.FromHours(2));
            result = (r.ExitCode == 0, r.Output.Trim());
        }
        else if (Cleanup.IsAdmin)
        {
            // Aeltere WSL-Versionen: ueber diskpart, dafuer muss die ganze WSL-VM aus sein
            var stop = Run(["--shutdown"], TimeSpan.FromMinutes(2));
            if (stop.ExitCode != 0) return (false, 0, "WSL ließ sich nicht beenden.\n\n" + stop.Output);
            result = DiskpartCompact(d.VhdPath);
        }
        else
        {
            return (false, 0, "Diese WSL-Version kennt „--compact“ nicht. Entweder WSL aktualisieren („wsl --update“) " +
                              "oder DiskTree als Administrator starten – dann komprimiert DiskTree über diskpart.");
        }
        var after = AllocatedSize(d.VhdPath);
        return (result.ok, Math.Max(0, before - after), result.msg);
    }

    private static (bool, string) DiskpartCompact(string vhd)
    {
        var script = Path.Combine(Path.GetTempPath(), $"disktree-compact-{Environment.ProcessId}.txt");
        File.WriteAllText(script, $"select vdisk file=\"{vhd}\"\r\nattach vdisk readonly\r\ncompact vdisk\r\ndetach vdisk\r\n", Encoding.ASCII);
        try
        {
            var r = RunExe("diskpart.exe", ["/s", script], TimeSpan.FromHours(2), utf8: false);
            return (r.ExitCode == 0, r.Output.Trim());
        }
        finally { File.Delete(script); }
    }

    private static (int ExitCode, string Output) Run(string[] args, TimeSpan timeout) => RunExe("wsl.exe", args, timeout, utf8: true);

    private static (int ExitCode, string Output) RunExe(string exe, string[] args, TimeSpan timeout, bool utf8)
    {
        var psi = new ProcessStartInfo(exe, args)
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
        };
        if (utf8)
        {
            // wsl.exe schreibt sonst UTF-16
            psi.Environment["WSL_UTF8"] = "1";
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;
        }
        try
        {
            using var p = Process.Start(psi)!;
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(timeout))
            {
                try { p.Kill(); } catch (Exception) { }
                return (-1, "Zeitüberschreitung.");
            }
            return (p.ExitCode, (stdout.Result + "\n" + stderr.Result).Replace("\0", "").Trim());
        }
        catch (Exception ex) { return (-1, ex.Message); }
    }

    /// <summary>Tatsaechlich belegter Platz (bei Sparse-Dateien kleiner als die Dateigroesse).</summary>
    public static long AllocatedSize(string path)
    {
        var low = GetCompressedFileSizeW(path, out var high);
        if (low == 0xFFFFFFFF && Marshal.GetLastWin32Error() != 0)
            return new FileInfo(path).Length;
        return ((long)high << 32) | low;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetCompressedFileSizeW(string lpFileName, out uint lpFileSizeHigh);
}
