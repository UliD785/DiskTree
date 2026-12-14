using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;

namespace DiskTree;

/// <summary>Ein laufender Prozess zum Zeitpunkt des Schnappschusses.</summary>
public sealed record ProcInfo(
    int Pid, int ParentPid, string Name, DateTime Started, int SessionId,
    long WorkingSet, long PrivateWorkingSet, long PrivateBytes, long CpuTicks, int HandleCount);

/// <summary>
/// Alle Prozesse in einem Aufruf von NtQuerySystemInformation(SystemProcessInformation): Elternprozess,
/// Startzeit, Session, Speicher und CPU-Zeit. Das ist dieselbe Quelle wie Win32_Process, nur ohne WMI.
/// Besitzer und Befehlszeile werden einzeln und nur bei Bedarf gelesen.
/// </summary>
public static class ProcessSnapshot
{
    // Feldversatz in SYSTEM_PROCESS_INFORMATION (x64)
    private const int OffNext = 0, OffWsPrivate = 8, OffCreate = 32, OffUser = 40, OffKernel = 48,
        OffNameLen = 56, OffNameBuf = 64, OffPid = 80, OffParent = 88, OffHandles = 96, OffSession = 100,
        OffWorkingSet = 144, OffPagefile = 184;

    public static List<ProcInfo> Take()
    {
        if (IntPtr.Size != 8) throw new PlatformNotSupportedException("x64");
        int size = 1 << 20;
        while (true)
        {
            var buf = Marshal.AllocHGlobal(size);
            try
            {
                var status = NtQuerySystemInformation(5, buf, size, out var needed);
                if (status == unchecked((int)0xC0000004)) { size = Math.Max(size * 2, needed + (1 << 16)); continue; }
                if (status != 0) throw new Win32Exception($"NtQuerySystemInformation 0x{status:X8}");
                return Parse(buf);
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
    }

    private static List<ProcInfo> Parse(IntPtr buf)
    {
        var list = new List<ProcInfo>(700);
        var p = buf;
        while (true)
        {
            var pid = (int)Marshal.ReadInt64(p, OffPid);
            var nameLen = (ushort)Marshal.ReadInt16(p, OffNameLen);
            var namePtr = Marshal.ReadIntPtr(p, OffNameBuf);
            var name = pid == 0 ? "Idle" : nameLen > 0 && namePtr != IntPtr.Zero ? Marshal.PtrToStringUni(namePtr, nameLen / 2) : "System";
            var create = Marshal.ReadInt64(p, OffCreate);
            list.Add(new ProcInfo(
                pid,
                (int)Marshal.ReadInt64(p, OffParent),
                name,
                create > 0 ? DateTime.FromFileTime(create) : DateTime.MinValue,
                Marshal.ReadInt32(p, OffSession),
                Marshal.ReadInt64(p, OffWorkingSet),
                Marshal.ReadInt64(p, OffWsPrivate),
                Marshal.ReadInt64(p, OffPagefile),
                Marshal.ReadInt64(p, OffUser) + Marshal.ReadInt64(p, OffKernel),
                Marshal.ReadInt32(p, OffHandles)));
            var next = Marshal.ReadInt32(p, OffNext);
            if (next == 0) break;
            p += next;
        }
        return list;
    }

    // ---------- Besitzer und Befehlszeile ----------

    private const uint ProcessQueryLimitedInformation = 0x1000;
    private static readonly string? MySid = WindowsIdentity.GetCurrent().User?.Value;

    /// <summary>true = gehoert dem angemeldeten Benutzer; false = anderem Konto; null = nicht lesbar (z. B. erhoeht).</summary>
    public static bool? IsMine(int pid)
    {
        var h = OpenProcess(ProcessQueryLimitedInformation, false, pid);
        if (h == IntPtr.Zero) return null;
        try
        {
            if (!OpenProcessToken(h, 0x0008 /* TOKEN_QUERY */, out var token)) return null;
            try
            {
                GetTokenInformation(token, 1 /* TokenUser */, IntPtr.Zero, 0, out var len);
                if (len <= 0) return null;
                var mem = Marshal.AllocHGlobal(len);
                try
                {
                    if (!GetTokenInformation(token, 1, mem, len, out _)) return null;
                    var sid = new SecurityIdentifier(Marshal.ReadIntPtr(mem));
                    return sid.Value == MySid;
                }
                finally { Marshal.FreeHGlobal(mem); }
            }
            finally { CloseHandle(token); }
        }
        catch (Exception) { return null; }
        finally { CloseHandle(h); }
    }

    /// <summary>Befehlszeile ueber ProcessCommandLineInformation; null, wenn nicht lesbar.</summary>
    public static string? CommandLine(int pid)
    {
        var h = OpenProcess(ProcessQueryLimitedInformation, false, pid);
        if (h == IntPtr.Zero) return null;
        try
        {
            int size = 4096;
            while (true)
            {
                var buf = Marshal.AllocHGlobal(size);
                try
                {
                    var status = NtQueryInformationProcess(h, 60, buf, size, out var needed);
                    if (status == unchecked((int)0xC0000004) && needed > size && size < (1 << 20)) { size = needed; continue; }
                    if (status != 0) return null;
                    var len = (ushort)Marshal.ReadInt16(buf, 0);
                    var ptr = Marshal.ReadIntPtr(buf, 8);
                    return ptr == IntPtr.Zero ? "" : Marshal.PtrToStringUni(ptr, len / 2);
                }
                finally { Marshal.FreeHGlobal(buf); }
            }
        }
        finally { CloseHandle(h); }
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQuerySystemInformation(int infoClass, IntPtr info, int length, out int returnLength);
    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(IntPtr process, int infoClass, IntPtr info, int length, out int returnLength);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr h);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool GetTokenInformation(IntPtr token, int infoClass, IntPtr info, int length, out int returnLength);
}

/// <summary>Speicher des ganzen Rechners, so aufgeteilt, dass die Teile die physische Groesse ergeben.</summary>
public sealed record MemoryOverview(
    long Total, long Available, long Free, long Standby, long Modified,
    long PoolPaged, long PoolNonPaged, long ProcessPrivate,
    long CommitTotal, long CommitLimit, int ProcessCount)
{
    public long InUse => Total - Available;
    public long Pools => PoolPaged + PoolNonPaged;
    /// <summary>Rest: gemeinsam genutzte Seiten, Treiber, Systemcache - was sich keinem Prozess allein zuordnen laesst.</summary>
    public long Other => Math.Max(0, Total - Free - Standby - Modified - Pools - ProcessPrivate);

    public static MemoryOverview Read(IReadOnlyCollection<ProcInfo> procs)
    {
        var ms = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        GlobalMemoryStatusEx(ref ms);
        var pi = new PERFORMANCE_INFORMATION { cb = (uint)Marshal.SizeOf<PERFORMANCE_INFORMATION>() };
        GetPerformanceInfo(ref pi, pi.cb);
        var page = (long)pi.PageSize;

        var c = Pdh.Read(
            @"\Memory\Free & Zero Page List Bytes",
            @"\Memory\Standby Cache Core Bytes",
            @"\Memory\Standby Cache Normal Priority Bytes",
            @"\Memory\Standby Cache Reserve Bytes",
            @"\Memory\Modified Page List Bytes",
            @"\Memory\Pool Paged Resident Bytes",
            @"\Memory\Pool Nonpaged Bytes");

        // Verfuegbar = Frei + Null + Standby. "Frei" daraus ableiten - der Indikator dafuer liefert
        // auf manchen Rechnern 0, und so bleibt die Summe aller Teile in jedem Fall stimmig.
        var standby = Math.Min(c[1] + c[2] + c[3], (long)ms.ullAvailPhys);
        var free = (long)ms.ullAvailPhys - standby;
        return new MemoryOverview(
            (long)ms.ullTotalPhys, (long)ms.ullAvailPhys, free, standby, c[4],
            c[5] > 0 ? c[5] : (long)pi.KernelPaged * page, c[6] > 0 ? c[6] : (long)pi.KernelNonpaged * page,
            procs.Where(p => p.Pid > 4).Sum(p => p.PrivateWorkingSet),
            (long)pi.CommitTotal * page, (long)pi.CommitLimit * page, procs.Count);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength, dwMemoryLoad;
        public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PERFORMANCE_INFORMATION
    {
        public uint cb;
        public nuint CommitTotal, CommitLimit, CommitPeak, PhysicalTotal, PhysicalAvailable, SystemCache,
            KernelTotal, KernelPaged, KernelNonpaged, PageSize;
        public uint HandleCount, ProcessCount, ThreadCount;
    }

    [DllImport("kernel32.dll")] private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);
    [DllImport("psapi.dll")] private static extern bool GetPerformanceInfo(ref PERFORMANCE_INFORMATION info, uint size);
}

/// <summary>Liest Leistungsindikatoren mit englischen Namen (unabhaengig von der Windows-Sprache).</summary>
internal static class Pdh
{
    public static long[] Read(params string[] paths)
    {
        var result = new long[paths.Length];
        if (PdhOpenQueryW(null, IntPtr.Zero, out var query) != 0) return result;
        try
        {
            var handles = new IntPtr[paths.Length];
            for (int i = 0; i < paths.Length; i++)
                if (PdhAddEnglishCounterW(query, paths[i], IntPtr.Zero, out handles[i]) != 0) handles[i] = IntPtr.Zero;
            if (PdhCollectQueryData(query) != 0) return result;
            for (int i = 0; i < paths.Length; i++)
                if (handles[i] != IntPtr.Zero && PdhGetFormattedCounterValue(handles[i], 0x00000400 /* PDH_FMT_LARGE */, IntPtr.Zero, out var v) == 0 && v.CStatus == 0)
                    result[i] = v.largeValue;
        }
        finally { PdhCloseQuery(query); }
        return result;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct PDH_FMT_COUNTERVALUE
    {
        [FieldOffset(0)] public uint CStatus;
        [FieldOffset(8)] public long largeValue;
    }

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)] private static extern int PdhOpenQueryW(string? source, IntPtr userData, out IntPtr query);
    [DllImport("pdh.dll", CharSet = CharSet.Unicode)] private static extern int PdhAddEnglishCounterW(IntPtr query, string path, IntPtr userData, out IntPtr counter);
    [DllImport("pdh.dll")] private static extern int PdhCollectQueryData(IntPtr query);
    [DllImport("pdh.dll")] private static extern int PdhGetFormattedCounterValue(IntPtr counter, uint format, IntPtr type, out PDH_FMT_COUNTERVALUE value);
    [DllImport("pdh.dll")] private static extern int PdhCloseQuery(IntPtr query);
}
