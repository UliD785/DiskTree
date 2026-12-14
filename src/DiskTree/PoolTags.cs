using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace DiskTree;

/// <summary>Ein Pool-Tag: vier Zeichen, mit denen ein Treiber oder der Kernel seinen Pool-Speicher kennzeichnet.</summary>
public sealed class PoolTag : INotifyPropertyChanged
{
    public required string Tag { get; init; }
    public required long Paged { get; init; }
    public required long NonPaged { get; init; }
    /// <summary>Belegungen, die noch nicht freigegeben sind.</summary>
    public required long Outstanding { get; init; }
    public long Total => Paged + NonPaged;

    private string _drivers = "";
    /// <summary>Treiberdateien, die dieses Tag beim Belegen uebergeben; leer, bis die Zuordnung gelaufen ist.</summary>
    public string Drivers
    {
        get => _drivers;
        set { _drivers = value; PropertyChanged?.Invoke(this, new(nameof(Drivers))); }
    }

    // Anzeige
    public string TagText => Tag.Replace(' ', '·');
    public string PagedText => Paged > 0 ? Fmt.Size(Paged) : "";
    public string NonPagedText => NonPaged > 0 ? Fmt.Size(NonPaged) : "";
    public string OutstandingText => Fmt.Count(Outstanding);
    public string Meaning => PoolTags.Meaning(Tag);

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// Pool-Tags ueber NtQuerySystemInformation(SystemPoolTagInformation) - geht ohne Administratorrechte -
/// und die Zuordnung Tag zu Treiber durch Suche nach dem Belegungsaufruf im Maschinencode.
/// </summary>
public static class PoolTags
{
    public static List<PoolTag> Read()
    {
        int size = 1 << 18;
        while (true)
        {
            var buf = Marshal.AllocHGlobal(size);
            try
            {
                var status = NtQuerySystemInformation(22, buf, size, out var needed);
                if (status == unchecked((int)0xC0000004)) { size = Math.Max(size * 2, needed + (1 << 14)); continue; }
                if (status != 0) throw new Win32Exception($"SystemPoolTagInformation 0x{status:X8}");
                var count = Marshal.ReadInt32(buf);
                var list = new List<PoolTag>(count);
                var tag = new byte[4];
                for (int i = 0; i < count; i++)
                {
                    // SYSTEM_POOLTAG (x64, 40 Byte): Tag, PagedAllocs, PagedFrees, PagedUsed, NonPagedAllocs, NonPagedFrees, NonPagedUsed
                    var e = buf + 8 + i * 40;
                    Marshal.Copy(e, tag, 0, 4);
                    var paged = Marshal.ReadInt64(e, 16);
                    var nonPaged = Marshal.ReadInt64(e, 32);
                    if (paged + nonPaged == 0) continue;
                    list.Add(new PoolTag
                    {
                        Tag = new string(tag.Select(b => b is >= 32 and < 127 ? (char)b : '?').ToArray()),
                        Paged = paged,
                        NonPaged = nonPaged,
                        Outstanding = (uint)Marshal.ReadInt32(e, 4) - (long)(uint)Marshal.ReadInt32(e, 8)
                                    + (uint)Marshal.ReadInt32(e, 24) - (long)(uint)Marshal.ReadInt32(e, 28),
                    });
                }
                return list.OrderByDescending(t => t.Total).ToList();
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
    }

    /// <summary>Bekannte Tags des Kernels, gruppiert nach Bedeutung; alles andere stammt meist von einem Treiber.</summary>
    public static string Meaning(string tag)
    {
        string key = tag switch
        {
            "Toke" or "SeAt" or "SeTd" or "SeTl" or "SeLs" or "SeSd" or "SeOw" => "Ram.TagToken",
            _ when tag.StartsWith("Etw", StringComparison.Ordinal) => "Ram.TagEtw",
            _ when tag.StartsWith("CM", StringComparison.Ordinal) => "Ram.TagRegistry",
            _ when tag.StartsWith("Mm", StringComparison.Ordinal) => "Ram.TagMm",
            _ when tag.StartsWith("sm", StringComparison.Ordinal) => "Ram.TagStore",
            _ when tag.StartsWith("FM", StringComparison.Ordinal) => "Ram.TagFilter",
            _ when tag.StartsWith("CI", StringComparison.Ordinal) => "Ram.TagCi",
            _ when tag.StartsWith("Ntf", StringComparison.OrdinalIgnoreCase) || tag.StartsWith("NtF", StringComparison.Ordinal) => "Ram.TagNtfs",
            _ when tag.StartsWith("Ob", StringComparison.Ordinal) => "Ram.TagObject",
            _ when tag.StartsWith("Hal", StringComparison.Ordinal) => "Ram.TagHal",
            "File" => "Ram.TagFile",
            "Thre" or "Proc" or "PsIn" => "Ram.TagProcess",
            "Irp " or "IrpC" => "Ram.TagIrp",
            "Even" or "Muta" or "Sema" or "Time" => "Ram.TagSync",
            "ALPC" or "AlMs" => "Ram.TagAlpc",
            _ => "",
        };
        return key.Length == 0 ? "" : Loc.T(key);
    }

    /// <summary>
    /// Sucht in ntoskrnl.exe und System32\drivers\*.sys nach "mov r8d, Tag" (41 B8 + Tag): so uebergibt x64-Code
    /// das Tag an ExAllocatePool2/ExAllocatePoolWithTag. Das trifft fast nur den echten Eigentuemer; eine reine
    /// Textsuche faende "Toke" in jedem Treiber, der irgendwo "Token" schreibt. Liest rund 150 MB, also im Hintergrund.
    /// </summary>
    public static Dictionary<string, (List<string> Files, bool Probable)> FindDrivers(IEnumerable<string> tags, CancellationToken cancel = default)
    {
        var wanted = tags.Distinct().ToList();
        var patterns = wanted.ToDictionary(t => t, t => new byte[] { 0x41, 0xB8, (byte)t[0], (byte)t[1], (byte)t[2], (byte)t[3] });
        var raw = wanted.ToDictionary(t => t, t => new byte[] { (byte)t[0], (byte)t[1], (byte)t[2], (byte)t[3] });
        var result = wanted.ToDictionary(t => t, _ => new List<string>());
        // Rueckfall fuer Tags, die anders uebergeben werden (aus Tabellen, Registern): das Tag als eigenes
        // "Wort" ohne Buchstaben davor und danach - "Token" zaehlt also nicht fuer "Toke"
        var loose = wanted.ToDictionary(t => t, _ => new List<string>());
        var sys = Environment.SystemDirectory;
        var files = new List<string> { Path.Combine(sys, "ntoskrnl.exe") };
        try { files.AddRange(Directory.EnumerateFiles(Path.Combine(sys, "drivers"), "*.sys")); } catch (Exception) { }

        foreach (var file in files)
        {
            cancel.ThrowIfCancellationRequested();
            byte[] data;
            try { data = File.ReadAllBytes(file); } catch (Exception) { continue; }
            var span = data.AsSpan();
            var name = Path.GetFileName(file);
            foreach (var t in wanted)
            {
                if (span.IndexOf(patterns[t]) >= 0) result[t].Add(name);
                else if (ContainsWord(span, raw[t])) loose[t].Add(name);
            }
        }
        return wanted.ToDictionary(t => t, t =>
            result[t].Count > 0 ? (result[t], false)
            : loose[t].Count is > 0 and <= 3 ? (loose[t], true)
            : (new List<string>(), false));
    }

    private static bool ContainsWord(ReadOnlySpan<byte> data, byte[] word)
    {
        static bool Letter(byte b) => b is >= (byte)'A' and <= (byte)'Z' or >= (byte)'a' and <= (byte)'z';
        int start = 0;
        while (true)
        {
            var i = data[start..].IndexOf(word);
            if (i < 0) return false;
            i += start;
            var before = i > 0 && Letter(data[i - 1]);
            var after = i + 4 < data.Length && Letter(data[i + 4]);
            if (!before && !after) return true;
            start = i + 1;
        }
    }

    /// <summary>Anzeige der Fundstellen: bis zu drei Dateien, sonst die Anzahl; unsichere Funde als "vermutlich".</summary>
    public static string FormatDrivers((List<string> Files, bool Probable) found)
    {
        var files = found.Files;
        var text = files.Count == 0 ? Loc.T("Ram.TagNoDriver")
            : files.Count <= 3 ? string.Join(", ", files)
            : string.Join(", ", files.Take(2)) + " " + Loc.F("Ram.TagMoreDrivers", files.Count - 2);
        return found.Probable ? Loc.F("Ram.TagProbably", text) : text;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQuerySystemInformation(int infoClass, IntPtr info, int length, out int returnLength);
}
