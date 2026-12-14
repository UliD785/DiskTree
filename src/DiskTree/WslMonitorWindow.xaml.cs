using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace DiskTree;

/// <summary>Kachel eines virtuellen Prozessors.</summary>
public sealed class CpuTile : INotifyPropertyChanged
{
    private readonly List<double> _history = [];
    public string Title { get; private set; } = "";
    public string Model { get; private set; } = "";
    public string Detail { get; private set; } = "";
    public string LoadText { get; private set; } = "";
    public IReadOnlyList<double> History { get; private set; } = [];

    public void Update(WslCpu cpu, int capacity)
    {
        _history.Add(cpu.Load);
        if (_history.Count > capacity) _history.RemoveAt(0);
        Title = Loc.F("Mon.CpuN", cpu.Index);
        Model = cpu.Model.Length > 0 ? cpu.Model : Loc.T("Mon.UnknownCpu");
        Detail = cpu.Mhz > 0 ? Loc.F("Mon.Mhz", cpu.Mhz.ToString("N0", Loc.Instance.Culture)) : "";
        LoadText = WslMonitorWindow.Pct(cpu.Load);
        History = _history.ToArray();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// Live-Ueberwachung der WSL-VM (CPU, Speicher, Disk der gewaehlten Distribution) und Einstellungen
/// fuer Prozessoren, Speicher, Swap (.wslconfig) sowie die Groesse der virtuellen Festplatte.
/// </summary>
public partial class WslMonitorWindow : Window
{
    private const int Capacity = 60;
    private const long GB = 1L << 30;

    private WslSampler? _sampler;
    private WslSample? _last;
    private bool _busy;          // Neustart/Groessenaenderung laeuft - Ende der Messung ist dann erwartet
    private bool _loading;
    private bool _ready;        // InitializeComponent loest ValueChanged aus, bevor alle Elemente stehen
    private WslConfig _config = new();
    private readonly List<double> _cpuHist = [], _memHist = [], _readHist = [], _writeHist = [];
    private readonly ObservableCollection<CpuTile> _tiles = [];

    public WslMonitorWindow()
    {
        InitializeComponent();
        _ready = true;
        CpuTiles.ItemsSource = _tiles;
        ConfigPath.Text = WslConfig.DefaultPath;
        ConfigPath.ToolTip = WslConfig.DefaultPath;

        ProcSlider.Maximum = HostInfo.LogicalProcessors;
        MemSlider.Maximum = Math.Max(1, Math.Floor((double)HostInfo.PhysicalMemory / GB));
        SwapSlider.Maximum = MemSlider.Maximum;
        LoadConfig();

        var distros = Wsl.FindDisks().Select(d => d.Distro).ToList();
        DistroBox.ItemsSource = distros;
        Loaded += async (_, _) =>
        {
            var running = await Task.Run(Wsl.Running);
            var pick = distros.FirstOrDefault(running.Contains) ?? Wsl.DefaultDistro() ?? distros.FirstOrDefault();
            if (pick is null) { ShowNotRunning(Loc.T("Mon.NoDistro"), "", canStart: false); return; }
            _loading = true;
            DistroBox.SelectedItem = pick;
            _loading = false;
            if (running.Contains(pick)) StartSampler(pick);
            else ShowNotRunning(Loc.F("Mon.NotRunning", pick), Loc.T("Mon.NotRunningText"), canStart: true);
        };
        Closed += (_, _) => StopSampler();
    }

    internal static string Pct(double share) => Loc.F("Fmt.Percent", (share * 100).ToString("N0", Loc.Instance.Culture));

    private static string Rate(double bytesPerSec) => Loc.F("Mon.PerSec", Fmt.Size((long)bytesPerSec));

    private string? Distro => DistroBox.SelectedItem as string;

    // ---------- Messen ----------

    private void StartSampler(string distro)
    {
        StopSampler();
        _last = null;
        foreach (var h in new[] { _cpuHist, _memHist, _readHist, _writeHist }) h.Clear();
        _tiles.Clear();
        NotRunningPanel.Visibility = Visibility.Collapsed;
        LivePanel.Visibility = Visibility.Visible;
        SetStatus("", Loc.F("Mon.Connecting", distro));

        var s = _sampler = new WslSampler(distro);
        s.Sampled += sample => Dispatcher.BeginInvoke(() => { if (_sampler == s) Show(sample); });
        s.Stopped += err => Dispatcher.BeginInvoke(() =>
        {
            if (_sampler != s || _busy) return;
            _sampler = null;
            ShowNotRunning(Loc.F("Mon.Stopped", distro), err.Length > 0 ? err : Loc.T("Mon.NotRunningText"), canStart: true);
        });
        try { s.Start(); }
        catch (Exception ex) { _sampler = null; ShowNotRunning(Loc.F("Mon.Stopped", distro), ex.Message, canStart: true); return; }
        UpdateControls(canStart: true);
    }

    /// <summary>Kopf: bei laufender Messung Neu starten und Stoppen, sonst Starten.</summary>
    private void UpdateControls(bool canStart)
    {
        var running = _sampler is not null;
        WslStartButton.Visibility = !running && canStart ? Visibility.Visible : Visibility.Collapsed;
        WslRestartButton.Visibility = WslStopButton.Visibility = running ? Visibility.Visible : Visibility.Collapsed;
    }

    private void StopSampler()
    {
        _sampler?.Dispose();
        _sampler = null;
    }

    private static void Push(List<double> list, double v)
    {
        list.Add(v);
        if (list.Count > Capacity) list.RemoveAt(0);
    }

    private void Show(WslSample s)
    {
        _last = s;
        var c = Loc.Instance.Culture;

        // CPU
        Push(_cpuHist, s.TotalLoad);
        CpuValue.Text = Pct(s.TotalLoad);
        var models = s.Cpus.Select(x => x.Model).Where(m => m.Length > 0).Distinct().ToList();
        CpuLine1.Text = Loc.F("Mon.CpuCount", s.Cpus.Count, HostInfo.LogicalProcessors);
        CpuLine2.Text = models.Count switch { 0 => Loc.T("Mon.UnknownCpu"), 1 => models[0], _ => string.Join(" / ", models) };
        CpuLine2.ToolTip = CpuLine2.Text;
        CpuGraph.Values = _cpuHist.ToArray();

        // Arbeitsspeicher
        var memShare = s.MemTotal > 0 ? (double)s.MemUsed / s.MemTotal : 0;
        Push(_memHist, memShare);
        MemValue.Text = Fmt.Size(s.MemUsed);
        MemLine1.Text = Loc.F("Mon.MemOf", Fmt.Size(s.MemTotal), Pct(memShare), Fmt.Size(s.MemCache));
        MemLine2.Text = s.SwapTotal > 0 ? Loc.F("Mon.SwapOf", Fmt.Size(s.SwapUsed), Fmt.Size(s.SwapTotal)) : Loc.T("Mon.NoSwap");
        MemGraph.Values = _memHist.ToArray();

        // Disk
        Push(_readHist, s.ReadBytesPerSec);
        Push(_writeHist, s.WriteBytesPerSec);
        DiskValue.Text = Fmt.Size(s.DiskUsed);
        DiskLine1.Text = Loc.F("Mon.DiskOf", Fmt.Size(s.DiskSize), Fmt.Size(s.DiskFree), s.DiskDevice);
        DiskReadRun.Text = Loc.F("Mon.Read", Rate(s.ReadBytesPerSec));
        DiskWriteRun.Text = Loc.F("Mon.Write", Rate(s.WriteBytesPerSec));
        DiskGraph.Values = _readHist.ToArray();
        DiskGraph.Values2 = _writeHist.ToArray();

        // Je Prozessor
        while (_tiles.Count < s.Cpus.Count) _tiles.Add(new CpuTile());
        while (_tiles.Count > s.Cpus.Count) _tiles.RemoveAt(_tiles.Count - 1);
        for (int i = 0; i < s.Cpus.Count; i++) _tiles[i].Update(s.Cpus[i], Capacity);

        UpdateDiskSetting();
        UpdatePending();
        SetStatus("", Loc.F("Mon.Live", Distro ?? "", DateTime.Now.ToString("T", c)));
    }

    private void ShowNotRunning(string title, string text, bool canStart)
    {
        StopSampler();
        _last = null;
        NotRunningTitle.Text = title;
        NotRunningText.Text = text;
        NotRunningPanel.Visibility = Visibility.Visible;
        LivePanel.Visibility = Visibility.Collapsed;
        UpdateDiskSetting();
        UpdatePending();
        UpdateControls(canStart);
        SetStatus("", title);
    }

    private void SetStatus(string glyph, string text)
    {
        StatusGlyph.Text = glyph;
        StatusText.Text = text;
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        if (Distro is { } d) StartSampler(d);
    }

    private void DistroBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || Distro is not { } d) return;
        // Eine andere Distribution misst nur, wenn WSL schon laeuft - sonst nicht ungefragt starten
        if (_sampler is not null) StartSampler(d);
        else ShowNotRunning(Loc.F("Mon.NotRunning", d), Loc.T("Mon.NotRunningText"), canStart: true);
    }

    // ---------- .wslconfig ----------

    private void LoadConfig()
    {
        _config = WslConfig.Load();
        _loading = true;
        ProcSlider.Value = _config.Processors ?? WslConfig.DefaultProcessors;
        MemSlider.Value = Math.Round((double)(_config.Memory ?? WslConfig.DefaultMemory) / GB);
        SwapSlider.Value = Math.Round((double)(_config.Swap ?? WslConfig.DefaultSwap(_config.Memory ?? WslConfig.DefaultMemory)) / GB);
        _loading = false;
        Setting_Changed(this, null!);
        ResourcesHint.Text = Loc.F("Mon.ResourcesHint", HostInfo.CpuName, HostInfo.LogicalProcessors, Fmt.Size(HostInfo.PhysicalMemory));
    }

    private int WantedProcessors => (int)ProcSlider.Value;
    private long WantedMemory => (long)MemSlider.Value * GB;
    private long WantedSwap => (long)SwapSlider.Value * GB;

    private bool Dirty =>
        WantedProcessors != (_config.Processors ?? WslConfig.DefaultProcessors)
        || WantedMemory != (long)Math.Round((double)(_config.Memory ?? WslConfig.DefaultMemory) / GB) * GB
        || WantedSwap != (long)Math.Round((double)(_config.Swap ?? WslConfig.DefaultSwap(_config.Memory ?? WslConfig.DefaultMemory)) / GB) * GB;

    private void Setting_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_loading || !_ready) return;
        var c = Loc.Instance.Culture;
        ProcText.Text = WantedProcessors.ToString(c);
        MemText.Text = Loc.F("Mon.Gb", MemSlider.Value.ToString("N0", c));
        SwapText.Text = Loc.F("Mon.Gb", SwapSlider.Value.ToString("N0", c));
        ProcHint.Text = _config.Processors is null ? Loc.T("Mon.IsDefault") : Loc.F("Mon.OfHost", HostInfo.LogicalProcessors);
        MemHint.Text = _config.Memory is null ? Loc.T("Mon.IsDefault") : Loc.F("Mon.OfHost", Fmt.Size(HostInfo.PhysicalMemory));
        SwapHint.Text = _config.Swap is null ? Loc.T("Mon.IsDefault") : "";
        SaveButton.IsEnabled = UndoButton.IsEnabled = Dirty;
    }

    private void Undo_Click(object sender, RoutedEventArgs e) => LoadConfig();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var cfg = WslConfig.Load();
        cfg.Processors = WantedProcessors;
        cfg.Memory = WantedMemory;
        cfg.Swap = WantedSwap;
        try { cfg.Save(); }
        catch (Exception ex)
        {
            ThemedDialog.Show(this, Loc.T("Mon.SaveFailed"), ex.Message, null, DialogTone.Warning);
            return;
        }
        LoadConfig();
        UpdatePending(justSaved: true);
    }

    /// <summary>
    /// Zeigt den Hinweis auf den Neustart, solange die laufende VM andere Werte hat als die .wslconfig.
    /// Ohne Messung (WSL aus) bleibt nur der Hinweis direkt nach dem Speichern.
    /// </summary>
    private void UpdatePending(bool justSaved = false)
    {
        string? why = null;
        if (_last is { } s)
        {
            var procs = _config.Processors ?? WslConfig.DefaultProcessors;
            var mem = _config.Memory ?? WslConfig.DefaultMemory;
            // MemTotal liegt etwas unter dem eingestellten Wert (Kernel); 8 % Spielraum
            var memDiffers = Math.Abs(s.MemTotal - mem) > mem * 0.08;
            if (s.Cpus.Count != procs || memDiffers)
                why = Loc.F("Mon.PendingRunning", s.Cpus.Count, Fmt.Size(s.MemTotal), procs, Fmt.Size(mem));
        }
        else if (justSaved || PendingBar.Visibility == Visibility.Visible)
        {
            why = Loc.T("Mon.PendingSaved");
        }
        PendingBar.Visibility = why is null ? Visibility.Collapsed : Visibility.Visible;
        PendingText.Text = why ?? "";
    }

    /// <summary>Fragt nach und beendet WSL ganz (wsl --shutdown). Liefert false bei Abbruch oder Fehler.</summary>
    private bool ShutdownWsl(string title, string detail, string confirm)
    {
        var running = Wsl.Running();
        var list = running.Count > 0 ? string.Join(", ", running.Order()) : Loc.T("Mon.NoneRunning");
        if (!ThemedDialog.Confirm(this, title, Loc.F("Mon.RestartText", list), detail, confirm, tone: DialogTone.Danger, glyph: ""))
            return false;

        _busy = true;
        StopSampler();
        var (ok, msg) = ProgressDialog.RunSimple(this, title, Loc.T("Mon.Stopping"), "", Wsl.Shutdown);
        _busy = false;
        if (!ok) ThemedDialog.Show(this, title, Loc.T("Wsl.ShutdownFailed"), msg, DialogTone.Warning);
        PendingBar.Visibility = Visibility.Collapsed;
        return ok;
    }

    /// <summary>WSL beenden und die gewaehlte Distribution gleich wieder starten - neue .wslconfig-Werte gelten dann.</summary>
    private void Restart_Click(object sender, RoutedEventArgs e)
    {
        if (Distro is not { } d) return;
        if (ShutdownWsl(Loc.T("Mon.RestartTitle"), Loc.F("Mon.RestartDetail", d), Loc.T("Mon.Restart"))) StartSampler(d);
        else if (_sampler is null) ShowNotRunning(Loc.F("Mon.NotRunning", d), Loc.T("Mon.NotRunningText"), canStart: true);
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        if (ShutdownWsl(Loc.T("Mon.StopTitle"), Loc.T("Mon.StopDetail"), Loc.T("Mon.Stop")))
            ShowNotRunning(Loc.T("Mon.StoppedAll"), Loc.T("Mon.StoppedAllText"), canStart: true);
        else if (_sampler is null && Distro is { } d)
            ShowNotRunning(Loc.F("Mon.NotRunning", d), Loc.T("Mon.NotRunningText"), canStart: true);
    }

    // ---------- Virtuelle Festplatte ----------

    private long? _diskCurrentGb;

    private void UpdateDiskSetting()
    {
        var c = Loc.Instance.Culture;
        if (_last is not { DiskSize: > 0 } s || !Wsl.CanResize)
        {
            _diskCurrentGb = null;
            DiskSlider.IsEnabled = ResizeButton.IsEnabled = false;
            DiskText.Text = "–";
            DiskHint.Text = Wsl.CanResize ? Loc.T("Mon.DiskNeedsRunning") : Loc.T("Mon.NoResize");
            return;
        }
        var currentGb = (long)Math.Round((double)s.DiskSize / GB);
        if (_diskCurrentGb != currentGb)
        {
            // Untergrenze: Belegtes plus 10 % und 1 GB - kleiner schrumpft resize2fs nicht sicher
            var minGb = (long)Math.Ceiling(s.DiskUsed * 1.1 / GB) + 1;
            _loading = true;
            DiskSlider.Minimum = Math.Min(minGb, currentGb);
            DiskSlider.Maximum = Math.Max(2048, currentGb * 2);
            DiskSlider.Value = currentGb;
            _loading = false;
            _diskCurrentGb = currentGb;
        }
        DiskSlider.IsEnabled = true;
        DiskText.Text = Loc.F("Mon.Gb", DiskSlider.Value.ToString("N0", c));
        ResizeButton.IsEnabled = (long)DiskSlider.Value != currentGb;
        DiskHint.Text = Loc.F("Mon.DiskHint", Distro ?? "", Loc.F("Mon.Gb", currentGb.ToString("N0", c)), Fmt.Size(s.DiskUsed));
    }

    private void Disk_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_loading || DiskText is null || _diskCurrentGb is not { } cur) return;
        DiskText.Text = Loc.F("Mon.Gb", DiskSlider.Value.ToString("N0", Loc.Instance.Culture));
        ResizeButton.IsEnabled = (long)DiskSlider.Value != cur;
    }

    private void Resize_Click(object sender, RoutedEventArgs e)
    {
        if (Distro is not { } d || _diskCurrentGb is not { } cur) return;
        var target = (long)DiskSlider.Value;
        var c = Loc.Instance.Culture;
        var text = Loc.F(target < cur ? "Mon.ShrinkText" : "Mon.GrowText", d,
            Loc.F("Mon.Gb", cur.ToString("N0", c)), Loc.F("Mon.Gb", target.ToString("N0", c)));
        if (!ThemedDialog.Confirm(this, Loc.T("Mon.ResizeTitle"), text, Loc.T("Mon.ResizeDetail"), Loc.T("Mon.Resize"),
                tone: target < cur ? DialogTone.Danger : DialogTone.Warning, glyph: ""))
            return;

        _busy = true;
        StopSampler();
        var (ok, msg) = ProgressDialog.RunSimple(this, Loc.T("Mon.ResizeTitle"), Loc.F("Mon.Resizing", d), "",
            () => Wsl.Resize(d, target * GB));
        _busy = false;
        _diskCurrentGb = null;
        if (ok) ThemedDialog.Show(this, Loc.T("Mon.ResizeTitle"), Loc.F("Mon.ResizeDone", d, Loc.F("Mon.Gb", target.ToString("N0", c))), msg.Length > 0 ? msg : null, DialogTone.Success);
        else ThemedDialog.Show(this, Loc.T("Mon.ResizeTitle"), Loc.T("Mon.ResizeFailed"), msg, DialogTone.Warning);
        ShowNotRunning(Loc.F("Mon.NotRunning", d), Loc.T("Mon.NotRunningText"), canStart: true);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
