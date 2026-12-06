using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DiskTree;

/// <summary>Neuere Version aus dem neuesten GitHub-Release.</summary>
public sealed record UpdateInfo(Version Version, string Tag, string SetupUrl, string SumsUrl, string PageUrl);

/// <summary>
/// Sucht im neuesten GitHub-Release nach einer neueren Version, laedt deren Setup, prueft es gegen
/// SHA256SUMS.txt und installiert es. Gefragt wird nur GitHub; gesendet wird nichts ausser der Anfrage selbst.
/// </summary>
public static class Updater
{
    private const string Api = "https://api.github.com/repos/UliD785/DiskTree/releases/latest";
    private const string SetupAsset = "DiskTree-Setup.exe";
    private const string SumsAsset = "SHA256SUMS.txt";

    private static readonly string SettingsDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DiskTree");
    private static string AutoFile => Path.Combine(SettingsDir, "update-check.txt");
    private static string SkipFile => Path.Combine(SettingsDir, "update-skip.txt");

    /// <summary>Installierte Version (ohne Build-Kennung).</summary>
    public static Version Current { get; } = ReadCurrent();

    private static Version ReadCurrent()
    {
        var asm = Assembly.GetExecutingAssembly();
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
        return Version.TryParse(info.Split('+')[0], out var v) ? v : asm.GetName().Version ?? new Version(0, 0);
    }

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd($"DiskTree/{Current}");
        return c;
    }

    // ---------- Einstellungen ----------

    /// <summary>Beim Start nach Updates suchen. Standard: an.</summary>
    public static bool AutoCheck
    {
        get => ReadSetting(AutoFile) != "off";
        set => WriteSetting(AutoFile, value ? "on" : "off");
    }

    /// <summary>Version, die der Nutzer ueberspringen will - nur fuer die automatische Suche.</summary>
    public static string? Skipped
    {
        get => ReadSetting(SkipFile);
        set => WriteSetting(SkipFile, value ?? "");
    }

    private static string? ReadSetting(string file)
    {
        try { return File.Exists(file) ? File.ReadAllText(file).Trim() : null; }
        catch (Exception) { return null; }
    }

    private static void WriteSetting(string file, string value)
    {
        try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(file, value); }
        catch (Exception) { /* Einstellung ist Bequemlichkeit */ }
    }

    // ---------- Suchen ----------

    /// <summary>Neuere Version oder null. Wirft bei Netz- oder Antwortfehlern.</summary>
    public static async Task<UpdateInfo?> CheckAsync(CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, Api);
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var resp = await Http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        var root = doc.RootElement;
        if (root.TryGetProperty("draft", out var d) && d.GetBoolean()) return null;
        if (root.TryGetProperty("prerelease", out var p) && p.GetBoolean()) return null;

        var tag = root.GetProperty("tag_name").GetString() ?? "";
        if (!Version.TryParse(tag.TrimStart('v', 'V'), out var version) || version <= Current) return null;

        string? setup = null, sums = null;
        foreach (var a in root.GetProperty("assets").EnumerateArray())
        {
            var name = a.GetProperty("name").GetString();
            var url = a.GetProperty("browser_download_url").GetString();
            if (name == SetupAsset) setup = url;
            else if (name == SumsAsset) sums = url;
        }
        // Ohne Setup oder Pruefsummen bieten wir nichts an - ungeprueft wird nie installiert
        if (setup is null || sums is null) return null;
        var page = root.TryGetProperty("html_url", out var h) ? h.GetString() : null;
        return new UpdateInfo(version, tag, setup, sums, page ?? "https://github.com/UliD785/DiskTree/releases/latest");
    }

    // ---------- Laden und installieren ----------

    /// <summary>Laedt das Setup in einen eigenen Temp-Ordner und prueft es. Liefert den Pfad.</summary>
    public static string Download(UpdateInfo info)
    {
        var dir = Path.Combine(Path.GetTempPath(), $"DiskTree-Update-{info.Version}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, SetupAsset);

        var sums = Http.GetStringAsync(info.SumsUrl).GetAwaiter().GetResult();
        var expected = sums.Split('\n')
            .Select(l => l.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries))
            .Where(parts => parts.Length == 2 && parts[1].TrimStart('*').Trim() == SetupAsset)
            .Select(parts => parts[0].ToLowerInvariant())
            .FirstOrDefault();
        if (expected is null) throw new InvalidOperationException(Loc.T("Update.ChecksumMissing"));

        using (var s = Http.GetStreamAsync(info.SetupUrl).GetAwaiter().GetResult())
        using (var f = File.Create(file))
            s.CopyTo(f);

        string actual;
        using (var f = File.OpenRead(file))
            actual = Convert.ToHexStringLower(SHA256.HashData(f));
        if (actual != expected)
        {
            try { Directory.Delete(dir, recursive: true); } catch (Exception) { }
            throw new InvalidOperationException(Loc.T("Update.ChecksumFailed"));
        }
        return file;
    }

    /// <summary>
    /// Startet das Setup (ohne Rueckfragen, mit Fortschritt) aus einem eigenen Prozess, der nach der
    /// Installation DiskTree neu startet. Der Aufrufer beendet danach die App, damit das Setup die
    /// Programmdatei ersetzen kann.
    /// </summary>
    public static void InstallAndRestart(string setup)
    {
        var exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "DiskTree.exe");
        static string Q(string s) => "'" + s.Replace("'", "''") + "'";
        var script =
            "$ErrorActionPreference = 'SilentlyContinue'; " +
            $"Wait-Process -Id {Environment.ProcessId} -Timeout 60; " +
            $"$p = Start-Process -FilePath {Q(setup)} -ArgumentList '/passive','/norestart' -Wait -PassThru; " +
            $"Remove-Item -LiteralPath {Q(Path.GetDirectoryName(setup)!)} -Recurse -Force; " +
            $"if (Test-Path -LiteralPath {Q(exe)}) {{ Start-Process -FilePath {Q(exe)} }}";
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        Process.Start(new ProcessStartInfo("powershell.exe",
            ["-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden", "-ExecutionPolicy", "Bypass", "-EncodedCommand", encoded])
        {
            UseShellExecute = false,
            CreateNoWindow = true,
        });
    }
}
