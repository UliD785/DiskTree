using System.IO;
using System.IO.Enumeration;

namespace DiskTree;

/// <summary>Ein Eintrag im Baum: Ordner oder Datei.</summary>
public sealed class Node
{
    public required string Name { get; init; }
    public Node? Parent { get; init; }
    public bool IsDirectory { get; init; }
    public long Size { get; set; }
    /// <summary>Belegt auf Platte: GetCompressedFileSize, aufgerundet auf ganze Cluster.</summary>
    public long Allocated { get; set; }
    public long FileCount { get; set; }
    public long FolderCount { get; set; }
    public DateTime Modified { get; set; }
    public bool AccessDenied { get; set; }
    /// <summary>Junction oder symbolischer Link – wird nicht verfolgt, sonst zaehlte er doppelt.</summary>
    public bool IsLink { get; set; }
    public List<Node>? Children { get; set; }

    public string FullPath => Parent is null ? Name : Path.Combine(Parent.FullPath, Name);
}

/// <summary>Durchlaeuft einen Ordner parallel und zaehlt Groessen auf.</summary>
public sealed class Scanner
{
    private long _files;
    private long _folders;
    private long _bytes;
    private long _denied;
    private volatile string _current = "";

    public long Files => Interlocked.Read(ref _files);
    public long Folders => Interlocked.Read(ref _folders);
    public long Bytes => Interlocked.Read(ref _bytes);
    public long Denied => Interlocked.Read(ref _denied);
    public string Current => _current;

    private static readonly EnumerationOptions Options = new()
    {
        IgnoreInaccessible = true,
        RecurseSubdirectories = false,
        ReturnSpecialDirectories = false,
        // Standard waere Hidden|System - dann fehlten z. B. pagefile und AppData.
        AttributesToSkip = 0,
        // 64 KB statt 4 KB je Abfrage: weniger Aufrufe ins Dateisystem bei grossen Ordnern.
        BufferSize = 64 * 1024,
    };

    private readonly record struct Entry(string Name, bool IsDir, long Length, long Physical, DateTime Modified, bool IsLink);

    private long _allocated;
    private long _clusterSize = 4096;
    public long AllocatedBytes => Interlocked.Read(ref _allocated);

    // Nur bei diesen Attributen weicht der Platzbedarf von der logischen Groesse ab:
    // NTFS-/WOF-Komprimierung (CompactOS traegt ReparsePoint), Sparse-Dateien und
    // Cloud-Platzhalter (OneDrive: Offline/RecallOnDataAccess). Fuer alle anderen Dateien
    // liefert GetCompressedFileSize die logische Groesse - der Aufruf spart sich dort.
    private const FileAttributes PhysicalDiffers =
        FileAttributes.Compressed | FileAttributes.SparseFile | FileAttributes.Offline |
        FileAttributes.ReparsePoint | (FileAttributes)0x00040000 /* RecallOnOpen */ |
        (FileAttributes)0x00400000 /* RecallOnDataAccess */;

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern uint GetCompressedFileSizeW(string lpFileName, out uint lpFileSizeHigh);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern bool GetDiskFreeSpaceW(string root, out uint sectorsPerCluster, out uint bytesPerSector, out uint freeClusters, out uint totalClusters);

    private static long CompressedSize(string fullPath, long fallback)
    {
        // \\?\ hebt die 260-Zeichen-Grenze auf.
        var p = fullPath.StartsWith(@"\\", StringComparison.Ordinal) ? @"\\?\UNC\" + fullPath[2..] : @"\\?\" + fullPath;
        var low = GetCompressedFileSizeW(p, out var high);
        if (low == 0xFFFFFFFF && System.Runtime.InteropServices.Marshal.GetLastWin32Error() != 0)
            return fallback;
        return ((long)high << 32) | low;
    }

    private long RoundToCluster(long bytes) =>
        bytes <= 0 ? 0 : (bytes + _clusterSize - 1) / _clusterSize * _clusterSize;

    /// <summary>Scannt einen Ordner. Mit <paramref name="parent"/> entsteht ein Knoten, der in einen bestehenden Baum passt.</summary>
    public Node Scan(string path, CancellationToken ct, Node? parent = null)
    {
        path = Path.GetFullPath(path);
        var volume = Path.GetPathRoot(path);
        if (volume is not null && GetDiskFreeSpaceW(volume, out var spc, out var bps, out _, out _) && spc * bps > 0)
            _clusterSize = (long)spc * bps;
        var name = parent is null ? path : Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar));
        var root = new Node { Name = name, Parent = parent, IsDirectory = true };
        ReadAll(root, path, ct);
        Aggregate(root);
        return root;
    }

    /// <summary>Wie viele Ordner gleichzeitig gelesen werden. Das Lesen wartet zum Teil auf
    /// Platte und Dateisystem, deshalb mehr Threads als Kerne.</summary>
    public static int Workers { get; set; } = Math.Clamp(Environment.ProcessorCount * 2, 4, 64);

    /// <summary>
    /// Liest alle Ordner ueber eine gemeinsame Arbeitsliste: Jeder Thread nimmt sich den
    /// naechsten Ordner, legt dessen Unterordner zurueck und nimmt sich den naechsten.
    /// So bleibt kein Thread mit einem tiefen Ast allein, waehrend die anderen warten.
    /// </summary>
    private void ReadAll(Node root, string path, CancellationToken outer)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(outer);
        var ct = cts.Token;
        var work = new System.Collections.Concurrent.ConcurrentStack<(Node node, string path)>();
        // Zaehlt genau die Eintraege auf dem Stapel: Wer warten durfte, findet auch einen.
        using var available = new SemaphoreSlim(0);
        long pending = 1;
        var workers = Workers;
        Exception? failure = null;

        work.Push((root, path));
        available.Release();

        void Run()
        {
            try
            {
                while (true)
                {
                    available.Wait(ct);
                    if (!work.TryPop(out var item)) return;   // Weckruf zum Schluss
                    var subdirs = ReadDirectory(item.node, item.path, ct);
                    if (subdirs.Length > 0)
                    {
                        Interlocked.Add(ref pending, subdirs.Length);
                        work.PushRange(subdirs);
                        available.Release(subdirs.Length);
                    }
                    if (Interlocked.Decrement(ref pending) == 0)
                        available.Release(workers);           // alles gelesen - alle wecken
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Interlocked.CompareExchange(ref failure, ex, null);
                cts.Cancel();
            }
        }

        var threads = new Thread[workers];
        for (var i = 0; i < workers; i++)
        {
            threads[i] = new Thread(Run, 1024 * 1024) { IsBackground = true, Name = "DiskTree-Scan" };
            threads[i].Start();
        }
        foreach (var t in threads) t.Join();

        if (failure is not null) throw new AggregateException(failure);
        outer.ThrowIfCancellationRequested();
    }

    /// <summary>Summen, Zaehler und Sortierung von unten nach oben - nach dem Lesen, ohne Sperren.</summary>
    private static void Aggregate(Node dir)
    {
        var children = dir.Children!;
        long size = 0, allocatedSum = 0, files = 0, folders = 0;
        var newest = dir.Modified;
        foreach (var c in children)
        {
            if (c.IsDirectory)
            {
                if (c.Children is not null) Aggregate(c);
                files += c.FileCount;
                folders += c.FolderCount + 1;
            }
            else files++;
            size += c.Size;
            allocatedSum += c.Allocated;
            if (c.Modified > newest) newest = c.Modified;
        }
        children.Sort((a, b) => b.Size.CompareTo(a.Size));
        dir.Size = size;
        dir.Allocated = allocatedSum;
        dir.FileCount = files;
        dir.FolderCount = folders;
        dir.Modified = newest;
    }

    /// <summary>Liest einen Ordner und gibt seine Unterordner zum Weiterlesen zurueck.</summary>
    private (Node node, string path)[] ReadDirectory(Node dir, string path, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        _current = path;
        Interlocked.Increment(ref _folders);

        var children = new List<Node>();
        var subdirs = new List<(Node node, string path)>();
        try
        {
            var enumerable = new FileSystemEnumerable<Entry>(path,
                (ref FileSystemEntry e) => new Entry(
                    e.FileName.ToString(),
                    e.IsDirectory,
                    e.Length,
                    !e.IsDirectory && (e.Attributes & PhysicalDiffers) != 0 ? CompressedSize(e.ToFullPath(), e.Length) : e.Length,
                    e.LastWriteTimeUtc.LocalDateTime,
                    (e.Attributes & FileAttributes.ReparsePoint) != 0),
                Options);

            // Zaehler je Ordner sammeln und einmal addieren - Interlocked je Datei
            // wird bei vielen Threads selbst zum Engpass.
            long files = 0, bytes = 0, allocatedSum = 0;
            foreach (var e in enumerable)
            {
                if (e.IsDir)
                {
                    var sub = new Node { Name = e.Name, Parent = dir, IsDirectory = true, Modified = e.Modified, IsLink = e.IsLink };
                    children.Add(sub);
                    if (!e.IsLink)
                        subdirs.Add((sub, Path.Combine(path, e.Name)));
                }
                else
                {
                    var allocated = RoundToCluster(e.Physical);
                    children.Add(new Node { Name = e.Name, Parent = dir, Size = e.Length, Allocated = allocated, Modified = e.Modified, FileCount = 1 });
                    files++;
                    bytes += e.Length;
                    allocatedSum += allocated;
                }
            }
            Interlocked.Add(ref _files, files);
            Interlocked.Add(ref _bytes, bytes);
            Interlocked.Add(ref _allocated, allocatedSum);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            dir.AccessDenied = true;
            Interlocked.Increment(ref _denied);
        }

        dir.Children = children;
        return subdirs.ToArray();
    }

    /// <summary>Die groessten Dateien unterhalb eines Knotens.</summary>
    public static List<Node> LargestFiles(Node root, int count, Func<Node, long> metric)
    {
        var heap = new PriorityQueue<Node, long>();
        var stack = new Stack<Node>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var n = stack.Pop();
            if (!n.IsDirectory)
            {
                var v = metric(n);
                if (heap.Count < count) heap.Enqueue(n, v);
                else if (v > metric(heap.Peek())) heap.EnqueueDequeue(n, v);
                continue;
            }
            if (n.Children is null) continue;
            foreach (var c in n.Children) stack.Push(c);
        }
        var list = new List<Node>(heap.Count);
        while (heap.Count > 0) list.Add(heap.Dequeue());
        list.Reverse();
        return list;
    }

    public sealed record ExtensionStat(string Extension, long Size, long Allocated, long Count, double Share);

    /// <summary>Platzverbrauch je Dateiendung unterhalb eines Knotens.</summary>
    public static List<ExtensionStat> ByExtension(Node root, bool byAllocated)
    {
        var map = new Dictionary<string, (long size, long allocated, long count)>(StringComparer.OrdinalIgnoreCase);
        var stack = new Stack<Node>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var n = stack.Pop();
            if (!n.IsDirectory)
            {
                var ext = Path.GetExtension(n.Name);
                if (string.IsNullOrEmpty(ext)) ext = "(ohne)";
                map.TryGetValue(ext, out var v);
                map[ext] = (v.size + n.Size, v.allocated + n.Allocated, v.count + 1);
                continue;
            }
            if (n.Children is null) continue;
            foreach (var c in n.Children) stack.Push(c);
        }
        var total = Math.Max(1, byAllocated ? root.Allocated : root.Size);
        return map.Select(kv => new ExtensionStat(kv.Key.ToLowerInvariant(), kv.Value.size, kv.Value.allocated, kv.Value.count,
                      (double)(byAllocated ? kv.Value.allocated : kv.Value.size) / total))
                  .OrderByDescending(s => s.Share)
                  .ToList();
    }
}
