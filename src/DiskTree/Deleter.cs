using System.IO;
using System.Runtime.InteropServices;

namespace DiskTree;

/// <summary>Zwischenstand beim Loeschen, von einem Fortschrittsdialog abgelesen.</summary>
public sealed class DeleteProgress
{
    private long _bytes, _files, _skipped;
    private volatile string _current = "";
    public long Bytes => Interlocked.Read(ref _bytes);
    public long Files => Interlocked.Read(ref _files);
    public long SkippedFiles => Interlocked.Read(ref _skipped);
    public string Current { get => _current; set => _current = value; }
    /// <summary>Was gerade bearbeitet wird (z. B. der Bereich beim Aufraeumen).</summary>
    public volatile string Stage = "";
    public void Deleted(string path, long bytes) { Interlocked.Add(ref _bytes, bytes); Interlocked.Increment(ref _files); _current = path; }
    public void Skipped(string path) { Interlocked.Increment(ref _skipped); _current = path; }
    public void Add(long bytes, long files) { Interlocked.Add(ref _bytes, bytes); Interlocked.Add(ref _files, files); }
}

/// <summary>Loeschen: in den Papierkorb, endgueltig, oder den Inhalt eines Ordners leeren.</summary>
public static class Deleter
{
    /// <summary>Interne Markierung fuer einen abgebrochenen Vorgang - nie anzeigen, sondern uebersetzen.</summary>
    public const string CanceledMarker = "abgebrochen";

    public sealed record Result(long FreedBytes, long Deleted, long Skipped, string? FirstError)
    {
        public static readonly Result Empty = new(0, 0, 0, null);
        public Result Add(Result o) => new(FreedBytes + o.FreedBytes, Deleted + o.Deleted, Skipped + o.Skipped, FirstError ?? o.FirstError);
    }

    // ---------- Schutz ----------

    /// <summary>Ordner, die DiskTree nie loescht - weder sie selbst noch als Ganzes.</summary>
    private static readonly string[] Protected = BuildProtected();

    private static string[] BuildProtected()
    {
        var list = new List<string>();
        void Add(Environment.SpecialFolder f) { var p = Environment.GetFolderPath(f); if (!string.IsNullOrEmpty(p)) list.Add(p); }
        Add(Environment.SpecialFolder.Windows);
        Add(Environment.SpecialFolder.System);
        Add(Environment.SpecialFolder.ProgramFiles);
        Add(Environment.SpecialFolder.ProgramFilesX86);
        Add(Environment.SpecialFolder.CommonApplicationData);
        Add(Environment.SpecialFolder.UserProfile);
        Add(Environment.SpecialFolder.ApplicationData);
        Add(Environment.SpecialFolder.LocalApplicationData);
        Add(Environment.SpecialFolder.Desktop);
        Add(Environment.SpecialFolder.MyDocuments);
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (Path.GetDirectoryName(profile) is { } users) list.Add(users);
        return list.Select(Normalize).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static string Normalize(string p) => Path.GetFullPath(p).TrimEnd('\\');

    /// <summary>Grund, warum ein Pfad nicht geloescht werden darf - oder null.</summary>
    public static string? Refusal(string path)
    {
        var full = Normalize(path);
        if (Path.GetPathRoot(full)?.TrimEnd('\\').Equals(full, StringComparison.OrdinalIgnoreCase) == true)
            return Loc.T("Delete.RefuseDrive");
        if (Protected.Contains(full, StringComparer.OrdinalIgnoreCase))
            return Loc.T("Delete.RefuseSystem");
        return null;
    }

    /// <summary>Liegt der Pfad in Windows oder den Programmordnern? Dann eigens warnen.</summary>
    public static bool IsSystemArea(string path)
    {
        var full = Normalize(path) + "\\";
        string[] roots = [Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                          Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                          Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)];
        return roots.Where(r => r.Length > 0).Any(r => full.StartsWith(Normalize(r) + "\\", StringComparison.OrdinalIgnoreCase));
    }

    // ---------- Papierkorb ----------

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEOPSTRUCT
    {
        public IntPtr hwnd;
        public uint wFunc;
        public string pFrom;
        public string? pTo;
        public ushort fFlags;
        [MarshalAs(UnmanagedType.Bool)] public bool fAnyOperationsAborted;
        public IntPtr hNameMappings;
        public string? lpszProgressTitle;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHFileOperationW(ref SHFILEOPSTRUCT op);

    private const uint FO_DELETE = 3;
    private const ushort FOF_NOCONFIRMATION = 0x0010, FOF_ALLOWUNDO = 0x0040, FOF_WANTNUKEWARNING = 0x4000;

    /// <summary>
    /// Verschiebt Datei oder Ordner in den Papierkorb. Windows zeigt bei langen Vorgaengen
    /// seinen Fortschritt und fragt bei gesperrten Dateien selbst nach. Passt etwas nicht
    /// in den Papierkorb, warnt Windows, bevor es endgueltig loescht (WANTNUKEWARNING).
    /// </summary>
    public static (bool ok, bool aborted, string? error) ToRecycleBin(string path, IntPtr owner)
    {
        var op = new SHFILEOPSTRUCT
        {
            hwnd = owner,
            wFunc = FO_DELETE,
            pFrom = path + "\0\0",   // Liste mit doppelter Null am Ende
            fFlags = FOF_ALLOWUNDO | FOF_NOCONFIRMATION | FOF_WANTNUKEWARNING,
        };
        var rc = SHFileOperationW(ref op);
        if (op.fAnyOperationsAborted) return (false, true, null);
        return rc == 0 ? (true, false, null) : (false, false, Loc.F("Delete.WindowsError", $"0x{rc:X}"));
    }

    // ---------- Endgueltig ----------

    /// <summary>Loescht Datei oder Ordner samt Inhalt. Gesperrte Dateien bleiben stehen und werden gezaehlt.</summary>
    public static Result DeletePermanently(string path, CancellationToken ct, DeleteProgress? progress = null)
    {
        if (File.Exists(path)) return DeleteFile(new FileInfo(path), progress);
        if (!Directory.Exists(path)) return Result.Empty;
        var info = new DirectoryInfo(path);
        if (info.Attributes.HasFlag(FileAttributes.ReparsePoint)) return TryDeleteDirectory(info);   // nur den Link
        var r = DeleteContents(path, null, ct, progress);
        return r.Add(TryDeleteDirectory(new DirectoryInfo(path)));
    }

    /// <summary>
    /// Leert einen Ordner, laesst ihn selbst aber stehen. Mit <paramref name="olderThan"/> nur
    /// Dateien, die so lange nicht geaendert wurden - frische Temp-Dateien gehoeren oft
    /// noch einem laufenden Programm. Verknuepfte Ordner (Junctions) werden nur als Link
    /// entfernt, nie durchlaufen.
    /// </summary>
    public static Result DeleteContents(string dir, TimeSpan? olderThan, CancellationToken ct, DeleteProgress? progress = null)
    {
        var cutoff = olderThan is { } t ? DateTime.UtcNow - t : DateTime.MaxValue;
        return Clear(new DirectoryInfo(dir), cutoff, ct, progress);
    }

    private static Result Clear(DirectoryInfo dir, DateTime cutoff, CancellationToken ct, DeleteProgress? progress)
    {
        var result = Result.Empty;
        IEnumerable<FileSystemInfo> entries;
        try { entries = dir.EnumerateFileSystemInfos("*", new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = false }).ToList(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new Result(0, 0, 1, $"{dir.FullName}: {ex.Message}");
        }

        foreach (var e in entries)
        {
            ct.ThrowIfCancellationRequested();
            if (e is FileInfo f)
            {
                if (f.LastWriteTimeUtc < cutoff) result = result.Add(DeleteFile(f, progress));
            }
            else if (e is DirectoryInfo d)
            {
                if (d.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    // Nur den Link entfernen, nie in sein Ziel hinein
                    if (d.LastWriteTimeUtc < cutoff) result = result.Add(TryDeleteDirectory(d));
                    continue;
                }
                result = result.Add(Clear(d, cutoff, ct, progress));
                // Ordner nur entfernen, wenn er danach leer ist
                if (!d.EnumerateFileSystemInfos().Any()) result = result.Add(TryDeleteDirectory(d));
            }
        }
        return result;
    }

    private static Result DeleteFile(FileInfo f, DeleteProgress? progress)
    {
        try
        {
            var size = f.Length;
            if (f.IsReadOnly) f.IsReadOnly = false;
            f.Delete();
            progress?.Deleted(f.FullName, size);
            return new Result(size, 1, 0, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            progress?.Skipped(f.FullName);
            return new Result(0, 0, 1, $"{f.FullName}: {ex.Message}");
        }
    }

    private static Result TryDeleteDirectory(DirectoryInfo d)
    {
        try
        {
            if (d.Attributes.HasFlag(FileAttributes.ReadOnly)) d.Attributes &= ~FileAttributes.ReadOnly;
            d.Delete(false);   // nicht rekursiv: Inhalt ist schon weg, ein Link bleibt ein Link
            return Result.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new Result(0, 0, 0, $"{d.FullName}: {ex.Message}");
        }
    }

    // ---------- Papierkorb leeren ----------

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    private struct SHQUERYRBINFO { public int cbSize; public long i64Size; public long i64NumItems; }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHQueryRecycleBinW(string? rootPath, ref SHQUERYRBINFO info);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHEmptyRecycleBinW(IntPtr hwnd, string? rootPath, uint flags);

    /// <summary>Groesse und Anzahl im Papierkorb aller Laufwerke.</summary>
    public static (long size, long items) RecycleBinSize()
    {
        var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
        return SHQueryRecycleBinW(null, ref info) == 0 ? (info.i64Size, info.i64NumItems) : (0, 0);
    }

    public static Result EmptyRecycleBin()
    {
        var (size, items) = RecycleBinSize();
        const uint NoConfirmation = 1, NoProgressUi = 2, NoSound = 4;
        var rc = SHEmptyRecycleBinW(IntPtr.Zero, null, NoConfirmation | NoProgressUi | NoSound);
        return rc == 0 || items == 0 ? new Result(size, items, 0, null) : new Result(0, 0, items, Loc.F("Delete.RecycleBinError", $"0x{rc:X}"));
    }
}
