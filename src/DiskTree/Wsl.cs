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
    public static string Info => Loc.T("Wsl.Info");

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
        var head = Loc.F("Wsl.ImageAllocated", Fmt.Size(allocated));
        if (!Running().Contains(d.Distro))
            return new WslEstimate(null, head + Loc.T("Wsl.NotRunning"));

        var df = Run(["-d", d.Distro, "--", "df", "-B1", "--output=used", "/"], TimeSpan.FromSeconds(20));
        var used = df.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(l => long.TryParse(l, out var v) ? v : -1).LastOrDefault(v => v >= 0, -1);
        if (used < 0) return new WslEstimate(null, head + Loc.T("Wsl.DfFailed"));

        var gain = Math.Max(0, allocated - used);
        return d.IsSparse
            ? new WslEstimate(gain, head + Loc.F("Wsl.EstimateSparse", Fmt.Size(used), Fmt.Size(gain)))
            : new WslEstimate(gain, head + Loc.F("Wsl.Estimate", Fmt.Size(used), Fmt.Size(gain)));
    }

    /// <summary>Haelt die Distribution an und schaltet Sparse um.</summary>
    public static (bool Ok, string Message) SetSparse(WslDisk d, bool on)
    {
        if (!CanSetSparse) return (false, Loc.T("Wsl.NoSparse"));
        var stop = Run(["--terminate", d.Distro], TimeSpan.FromMinutes(1));
        if (stop.ExitCode != 0) return (false, Loc.T("Wsl.StopFailed") + "\n\n" + stop.Output);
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
            if (stop.ExitCode != 0) return (false, 0, Loc.T("Wsl.StopFailed") + "\n\n" + stop.Output);
            var r = Run(["--manage", d.Distro, "--compact"], TimeSpan.FromHours(2));
            result = (r.ExitCode == 0, r.Output.Trim());
        }
        else if (Cleanup.IsAdmin)
        {
            // Aeltere WSL-Versionen: ueber diskpart, dafuer muss die ganze WSL-VM aus sein
            var stop = Run(["--shutdown"], TimeSpan.FromMinutes(2));
            if (stop.ExitCode != 0) return (false, 0, Loc.T("Wsl.ShutdownFailed") + "\n\n" + stop.Output);
            result = DiskpartCompact(d.VhdPath);
        }
        else
        {
            return (false, 0, Loc.T("Wsl.NoCompact"));
        }
        var after = AllocatedSize(d.VhdPath);
        return (result.ok, Math.Max(0, before - after), result.msg);
    }

    public static bool CanResize => Help.Contains("--resize", StringComparison.Ordinal);

    /// <summary>Name der Standard-Distribution oder null.</summary>
    public static string? DefaultDistro()
    {
        using var lxss = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Lxss");
        if (lxss?.GetValue("DefaultDistribution") is not string id) return null;
        using var k = lxss.OpenSubKey(id);
        return k?.GetValue("DistributionName") as string;
    }

    /// <summary>Haelt die Distribution an und setzt die maximale Groesse ihrer virtuellen Festplatte.</summary>
    public static (bool Ok, string Message) Resize(string distro, long bytes)
    {
        if (!CanResize) return (false, Loc.T("Mon.NoResize"));
        var stop = Run(["--terminate", distro], TimeSpan.FromMinutes(1));
        if (stop.ExitCode != 0) return (false, Loc.T("Wsl.StopFailed") + "\n\n" + stop.Output);
        var r = Run(["--manage", distro, "--resize", WslConfig.FormatSize(bytes)], TimeSpan.FromMinutes(30));
        return (r.ExitCode == 0, r.Output.Trim());
    }

    /// <summary>Beendet alle Distributionen und die WSL-VM - danach gelten neue .wslconfig-Werte.</summary>
    public static (bool Ok, string Message) Shutdown()
    {
        var r = Run(["--shutdown"], TimeSpan.FromMinutes(2));
        return (r.ExitCode == 0, r.Output.Trim());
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
                return (-1, Loc.T("Wsl.Timeout"));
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
