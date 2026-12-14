using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DiskTree;

/// <summary>Zeile der Prozessgruppen: eine Gruppe (gleicher Name) oder ein Prozess darin.</summary>
public sealed class RamRow : INotifyPropertyChanged
{
    private readonly Action<RamRow>? _toggle;
    private string? _commandLine;

    public RamRow(string name, int count, long privateWs, long workingSet, long privateBytes, double share,
                  List<ProcInfo>? members, ProcInfo? proc, Action<RamRow>? toggle)
    {
        Name = name; Count = count; PrivateWs = privateWs; WorkingSet = workingSet; PrivateBytes = privateBytes;
        Share = share; Members = members; Proc = proc; _toggle = toggle;
    }

    public string Name { get; }
    public int Count { get; }
    public long PrivateWs { get; }
    public long WorkingSet { get; }
    public long PrivateBytes { get; }
    public double Share { get; }
    public List<ProcInfo>? Members { get; }
    public ProcInfo? Proc { get; }
    public bool IsGroup => Members is not null;

    private bool _expanded;
    public bool IsExpanded
    {
        get => _expanded;
        set
        {
            if (_expanded == value) return;
            _expanded = value;
            PropertyChanged?.Invoke(this, new(nameof(IsExpanded)));
            PropertyChanged?.Invoke(this, new(nameof(Chevron)));
            _toggle?.Invoke(this);
        }
    }

    public Thickness Indent => IsGroup ? new Thickness(0) : new Thickness(28, 0, 0, 0);
    public Visibility ToggleVisibility => IsGroup && Count > 1 ? Visibility.Visible : Visibility.Hidden;
    public string Chevron => _expanded ? "" : "";
    public FontWeight Weight => IsGroup ? FontWeights.SemiBold : FontWeights.Normal;
    public string CountText => IsGroup ? (Count > 1 ? Loc.F("Ram.Count", Count) : "") : $"PID {Proc!.Pid}";
    public string PrivateWsText => Fmt.Size(PrivateWs);
    public string WorkingSetText => Fmt.Size(WorkingSet);
    public string PrivateBytesText => Fmt.Size(PrivateBytes);
    /// <summary>Offene Handles; jedes Kernelobjekt dahinter liegt im Pool.</summary>
    public long Handles => Proc?.HandleCount ?? Members!.Sum(p => (long)p.HandleCount);
    public string HandlesText => Fmt.Count(Handles);
    public string StartedText => Proc is { Started.Year: > 1601 } p ? p.Started.ToString("g", Loc.Instance.Culture) : "";

    /// <summary>Erst beim Anzeigen gelesen - 600 Prozesse einzeln zu oeffnen dauert sonst beim Laden.</summary>
    public string CommandLine
    {
        get
        {
            if (_commandLine is not null) return _commandLine;
            var pid = Proc?.Pid ?? (Count == 1 ? Members![0].Pid : 0);
            return _commandLine = pid > 4 ? ProcessSnapshot.CommandLine(pid) ?? "" : "";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// Arbeitsspeicher: Aufteilung des physischen Speichers, Prozessgruppen, verwaiste Prozesse (mit sicherem
/// Beenden) und Hinweise zu WSL. Liest nur, bis der Nutzer ausdruecklich etwas beendet.
/// </summary>
public partial class MemoryWindow : Window
{
    private readonly ObservableCollection<RamRow> _rows = [];
    private List<OrphanCandidate> _orphans = [];
    private bool _loading;

    // Feste Farben je Teil, lesbar in hell und dunkel
    private static readonly Color CProc = Color.FromRgb(0x00, 0x78, 0xD4), CPool = Color.FromRgb(0x88, 0x64, 0xB8),
        CMod = Color.FromRgb(0xE3, 0x8B, 0x00), COther = Color.FromRgb(0x8A, 0x8A, 0x8A),
        CStandby = Color.FromRgb(0x7F, 0xBF, 0xEF), CFree = Color.FromRgb(0x2B, 0xB6, 0x73);

    public MemoryWindow()
    {
        InitializeComponent();
        GroupList.ItemsSource = _rows;
        FilterBox.Text = string.Join(", ", Orphans.Filter);
        HoursBox.Text = ClaudeHours.ToString(CultureInfo.CurrentCulture);
        Loaded += async (_, _) => await Reload();
        SizeChanged += (_, _) => TopScroll.MaxHeight = Math.Max(120, ActualHeight * 0.4);
    }

    private void FilterToggle_Changed(object sender, RoutedEventArgs e) =>
        FilterPanel.Visibility = FilterToggle.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    private static string HoursFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DiskTree", "orphan-claude-hours.txt");

    /// <summary>Ab wie vielen Stunden ein ruhiges Kind von claude.exe als Hinweis erscheint. Standard 2.</summary>
    private static double ClaudeHours
    {
        get
        {
            try { if (File.Exists(HoursFile) && double.TryParse(File.ReadAllText(HoursFile), CultureInfo.InvariantCulture, out var h) && h >= 0) return h; }
            catch (Exception) { }
            return 2;
        }
        set
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(HoursFile)!); File.WriteAllText(HoursFile, value.ToString(CultureInfo.InvariantCulture)); }
            catch (Exception) { }
        }
    }

    // ---------- Laden ----------

    private async Task Reload()
    {
        if (_loading) return;
        _loading = true;
        RefreshButton.IsEnabled = KillButton.IsEnabled = false;
        SetStatus("", Loc.T("Ram.Measuring"));
        var filter = Orphans.Filter;
        var hours = ClaudeHours;
        try
        {
            var (overview, procs, orphans, cfg, pools) = await Task.Run(() =>
            {
                var first = ProcessSnapshot.Take();
                var ov = MemoryOverview.Read(first);
                List<PoolTag> tags;
                try { tags = PoolTags.Read(); } catch (Exception) { tags = []; }
                // Zweiter Schnappschuss fuer die CPU-Last der Claude-Kinder
                Thread.Sleep(2500);
                var second = ProcessSnapshot.Take();
                return (ov, second, Orphans.Find(first, second, filter, hours), WslConfig.Load(), tags);
            });
            ShowOverview(overview);
            ShowGroups(procs, overview);
            ShowOrphans(orphans);
            ShowPools(pools);
            ShowHints(overview, procs, orphans, cfg, pools);
            SetStatus("", Loc.F("Ram.Done", DateTime.Now.ToString("T", Loc.Instance.Culture), Fmt.Count(procs.Count)));
        }
        catch (Exception ex)
        {
            SetStatus("", Loc.T("Ram.Failed") + " " + ex.Message);
        }
        finally
        {
            _loading = false;
            RefreshButton.IsEnabled = true;
            UpdateSelection();
        }
    }

    private void SetStatus(string glyph, string text)
    {
        StatusGlyph.Text = glyph;
        StatusText.Text = text;
    }

    private void ShowOverview(MemoryOverview o)
    {
        UsedText.Text = Loc.F("Ram.Used", Fmt.Size(o.InUse), Fmt.Size(o.Total), Fmt.Percent((double)o.InUse / o.Total));
        CommitText.Text = o.CommitTotal > o.Total
            ? Loc.F("Ram.CommitOver", Fmt.Size(o.CommitTotal), Fmt.Size(o.CommitLimit), Fmt.Size(o.CommitTotal - o.Total))
            : Loc.F("Ram.Commit", Fmt.Size(o.CommitTotal), Fmt.Size(o.CommitLimit));

        var parts = new (string Key, long Bytes, Color Color, string Tip)[]
        {
            ("Ram.PartProcesses", o.ProcessPrivate, CProc, "Ram.PartProcessesTip"),
            ("Ram.PartPools", o.Pools, CPool, "Ram.PartPoolsTip"),
            ("Ram.PartModified", o.Modified, CMod, "Ram.PartModifiedTip"),
            ("Ram.PartOther", o.Other, COther, "Ram.PartOtherTip"),
            ("Ram.PartStandby", o.Standby, CStandby, "Ram.PartStandbyTip"),
            ("Ram.PartFree", o.Free, CFree, "Ram.PartFreeTip"),
        };
        SegmentBar.ColumnDefinitions.Clear();
        SegmentBar.Children.Clear();
        Legend.Children.Clear();
        for (int i = 0; i < parts.Length; i++)
        {
            var (key, bytes, color, tipKey) = parts[i];
            var tip = Loc.T(tipKey);
            SegmentBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0, bytes), GridUnitType.Star) });
            var seg = new Border { Background = new SolidColorBrush(color), ToolTip = $"{Loc.T(key)}: {Fmt.Size(bytes)}\n{tip}" };
            Grid.SetColumn(seg, i);
            SegmentBar.Children.Add(seg);

            var item = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 18, 2), ToolTip = tip };
            item.Children.Add(new Border { Width = 10, Height = 10, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(color), Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center });
            item.Children.Add(new TextBlock { Text = Loc.T(key) + " " });
            item.Children.Add(new TextBlock { Text = Fmt.Size(bytes), FontWeight = FontWeights.SemiBold });
            Legend.Children.Add(item);
        }
    }

    private void ShowGroups(List<ProcInfo> procs, MemoryOverview o)
    {
        _rows.Clear();
        var groups = procs.Where(p => p.Pid > 4)
            .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g => (Name: g.Key, Members: g.OrderByDescending(p => p.PrivateWorkingSet).ToList()))
            .OrderByDescending(g => g.Members.Sum(p => p.PrivateWorkingSet));
        // Balken relativ zur groessten Gruppe - als Anteil am Gesamtspeicher waeren fast alle nur ein Strich
        double max = 0;
        foreach (var (name, members) in groups)
        {
            var priv = members.Sum(p => p.PrivateWorkingSet);
            if (max == 0) max = Math.Max(1, priv);
            _rows.Add(new RamRow(name, members.Count, priv, members.Sum(p => p.WorkingSet), members.Sum(p => p.PrivateBytes),
                priv / max, members, null, ToggleGroup));
        }
    }

    private void ToggleGroup(RamRow group)
    {
        var at = _rows.IndexOf(group);
        if (at < 0 || group.Members is null) return;
        if (group.IsExpanded)
        {
            var i = at + 1;
            foreach (var p in group.Members)
                _rows.Insert(i++, new RamRow(p.Name, 1, p.PrivateWorkingSet, p.WorkingSet, p.PrivateBytes,
                    group.PrivateWs > 0 ? group.Share * p.PrivateWorkingSet / group.PrivateWs : 0, null, p, null));
        }
        else
        {
            while (at + 1 < _rows.Count && !_rows[at + 1].IsGroup) _rows.RemoveAt(at + 1);
        }
    }

    private void ShowOrphans(List<OrphanCandidate> orphans)
    {
        _orphans = orphans;
        OrphanList.ItemsSource = orphans;
        NoOrphans.Visibility = orphans.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        var real = orphans.Count(c => !c.IsHint);
        OrphanTab.Header = real > 0 ? Loc.F("Ram.TabOrphansN", real) : Loc.T("Ram.TabOrphans");
    }

    // ---------- Hinweise ----------

    // ---------- Kernel-Pools ----------

    private List<PoolTag> _pools = [];
    /// <summary>Zuordnung Tag zu Treiber bleibt ueber "Neu messen" hinweg erhalten - die Dateien aendern sich nicht.</summary>
    private readonly Dictionary<string, string> _driverCache = [];
    private const int PoolRows = 300;

    private void ShowPools(List<PoolTag> pools)
    {
        _pools = pools.Take(PoolRows).ToList();
        foreach (var t in _pools)
            if (_driverCache.TryGetValue(t.Tag, out var d)) t.Drivers = d;
        PoolList.ItemsSource = _pools;
        PoolSummary.Text = pools.Count == 0 ? Loc.T("Ram.PoolsUnavailable")
            : Loc.F("Ram.PoolSummary", Fmt.Count(pools.Count), Fmt.Size(pools.Sum(t => t.Paged)), Fmt.Size(pools.Sum(t => t.NonPaged)), Math.Min(PoolRows, pools.Count));
        FindDriversButton.IsEnabled = pools.Count > 0;
    }

    private async void FindDrivers_Click(object sender, RoutedEventArgs e)
    {
        // Die groessten Tags; darunter lohnt die Suche nicht
        var tags = _pools.Take(60).Where(t => !_driverCache.ContainsKey(t.Tag)).Select(t => t.Tag).ToList();
        FindDriversButton.IsEnabled = false;
        SetStatus("", Loc.T("Ram.FindingDrivers"));
        try
        {
            var found = await Task.Run(() => PoolTags.FindDrivers(tags));
            // Bekannte Kernel-Tags ohne Fund (z. B. "Toke") gehoeren dem Kernel selbst
            foreach (var (tag, hit) in found)
                _driverCache[tag] = hit.Files.Count == 0 && PoolTags.Meaning(tag).Length > 0 ? Loc.T("Ram.TagKernel") : PoolTags.FormatDrivers(hit);
            foreach (var t in _pools)
                if (_driverCache.TryGetValue(t.Tag, out var d)) t.Drivers = d;
            SetStatus("", Loc.F("Ram.DriversFound", found.Count(x => x.Value.Files.Count > 0), found.Count));
        }
        catch (Exception ex) { SetStatus("", ex.Message); }
        finally { FindDriversButton.IsEnabled = true; }
    }

    private void ShowHints(MemoryOverview o, List<ProcInfo> procs, List<OrphanCandidate> orphans, WslConfig cfg, List<PoolTag> pools)
    {
        HintPanel.Children.Clear();
        // Ein einzelnes Pool-Tag mit mehreren hundert MB ist fast immer ein Leck oder ein sehr gieriger Treiber
        foreach (var t in pools.Where(t => t.Total >= 300L << 20).Take(2))
            AddHint("", Loc.F("Ram.HintPoolTag", t.Tag, Fmt.Size(t.Total), t.Meaning.Length > 0 ? t.Meaning : Loc.T("Ram.TagUnknown")),
                (Loc.T("Ram.ShowOrphans"), () => Tabs.SelectedItem = PoolTab, false));
        foreach (var p in procs.Where(p => p.Pid > 4 && p.HandleCount >= 15000).OrderByDescending(p => p.HandleCount).Take(2))
            AddHint("", Loc.F("Ram.HintHandles", p.Name, p.Pid, Fmt.Count(p.HandleCount)));
        var vm = procs.Where(p => Orphans.Base(p.Name) is "vmmemwsl" or "vmmem").Sum(p => p.WorkingSet);
        if (vm >= 2L << 30)
            AddHint("", Loc.F("Ram.HintWsl", Fmt.Size(vm)),
                (Loc.T("Ram.WslShutdown"), ShutdownWsl, true), (Loc.T("Ram.OpenWslMonitor"), OpenWslMonitor, false));
        if (Wsl.FindDisks().Count > 0 && cfg.Memory is null)
            AddHint("", Loc.F("Ram.HintNoLimit", Fmt.Size(WslConfig.DefaultMemory)),
                (Loc.T("Ram.SetLimit"), OpenWslMonitor, false));
        var real = orphans.Where(c => !c.IsHint).ToList();
        if (real.Count > 0)
            AddHint("", Loc.F("Ram.HintOrphans", real.Count, Fmt.Size(real.Sum(c => c.SubtreePrivateBytes))),
                (Loc.T("Ram.ShowOrphans"), () => Tabs.SelectedItem = OrphanTab, false));
        if (o.CommitTotal > o.Total)
            AddHint("", Loc.F("Ram.HintPaging", Fmt.Size(o.CommitTotal - o.Total)));
    }

    private void AddHint(string glyph, string text, params (string Label, Action Action, bool Danger)[] buttons)
    {
        var dock = new DockPanel();
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        DockPanel.SetDock(row, Dock.Right);
        foreach (var (label, action, danger) in buttons)
        {
            var b = new Button { Content = label, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            if (danger) b.Style = (Style)FindResource("DangerButtonStyle");
            b.Click += (_, _) => action();
            row.Children.Add(b);
        }
        dock.Children.Add(row);
        dock.Children.Add(new TextBlock { Text = glyph, Style = (Style)FindResource("Glyph"), FontSize = 16, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center });
        dock.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
        var border = new Border
        {
            Child = dock, Margin = new Thickness(0, 0, 0, 8), Padding = new Thickness(12, 8, 8, 8), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1),
        };
        border.SetResourceReference(BackgroundProperty, "SystemFillColorAttentionBackgroundBrush");
        border.SetResourceReference(BorderBrushProperty, "CardStrokeColorDefaultBrush");
        HintPanel.Children.Add(border);
    }

    private async void ShutdownWsl()
    {
        var running = Wsl.Running();
        var list = running.Count > 0 ? string.Join(", ", running.Order()) : Loc.T("Mon.NoneRunning");
        if (!ThemedDialog.Confirm(this, Loc.T("Mon.StopTitle"), Loc.F("Mon.RestartText", list), Loc.T("Mon.StopDetail"),
                Loc.T("Mon.Stop"), tone: DialogTone.Danger, glyph: ""))
            return;
        var (ok, msg) = ProgressDialog.RunSimple(this, Loc.T("Mon.StopTitle"), Loc.T("Mon.Stopping"), "", Wsl.Shutdown);
        if (!ok) ThemedDialog.Show(this, Loc.T("Mon.StopTitle"), Loc.T("Wsl.ShutdownFailed"), msg, DialogTone.Warning);
        await Reload();
    }

    private void OpenWslMonitor()
    {
        if (Owner is MainWindow main) main.OpenWslMonitor();
        else new WslMonitorWindow().Show();
    }

    // ---------- Verwaiste Prozesse ----------

    private void Selection_Changed(object sender, RoutedEventArgs e) => UpdateSelection();

    private void UpdateSelection()
    {
        var sel = _orphans.Where(c => c.IsChecked).ToList();
        KillButton.IsEnabled = sel.Count > 0 && !_loading;
        var real = _orphans.Where(c => !c.IsHint).ToList();
        SelectionText.Text = sel.Count > 0
            ? Loc.F("Ram.Selected", sel.Count, Fmt.Size(sel.Sum(c => c.SubtreePrivateBytes)))
            : Loc.F("Ram.DryRun", real.Count, _orphans.Count - real.Count);
    }

    private void SelectOrphans_Click(object sender, RoutedEventArgs e)
    {
        foreach (var c in _orphans) c.IsChecked = !c.IsHint && c.CanKill;
        UpdateSelection();
    }

    private void SelectNone_Click(object sender, RoutedEventArgs e)
    {
        foreach (var c in _orphans) c.IsChecked = false;
        UpdateSelection();
    }

    private async void Kill_Click(object sender, RoutedEventArgs e)
    {
        var sel = _orphans.Where(c => c.IsChecked && c.CanKill).ToList();
        if (sel.Count == 0) return;
        var warning = sel.Any(c => c.IsHint) ? Loc.T("Ram.KillHintWarning") + "\n\n" : "";
        var names = warning + string.Join("\n", sel.Take(12).Select(c => $"• {c.Name} (PID {c.Pid}, {c.PrivateText}{(c.SubtreeCount > 1 ? ", " + c.SubtreeText : "")})"))
                    + (sel.Count > 12 ? "\n" + Loc.F("Ram.AndMore", sel.Count - 12) : "");
        if (!ThemedDialog.Confirm(this, Loc.T("Ram.KillTitle"),
                Loc.F("Ram.KillText", sel.Count, Fmt.Size(sel.Sum(c => c.SubtreePrivateBytes))), names,
                Loc.T("Ram.Kill"), tone: DialogTone.Danger, glyph: ""))
            return;

        var results = ProgressDialog.RunSimple(this, Loc.T("Ram.KillTitle"), Loc.T("Ram.Killing"), "",
            () => sel.Select(c => (c, r: Orphans.Kill(c))).ToList());
        var failed = results.Where(x => !x.r.Ok).ToList();
        var detail = failed.Count == 0 ? null
            : string.Join("\n", failed.Select(x => $"• {x.c.Name} (PID {x.c.Pid}): {x.r.Message}"));
        ThemedDialog.Show(this, Loc.T("Ram.KillTitle"),
            Loc.F("Ram.KillResult", results.Count - failed.Count, failed.Count, Orphans.LogFile), detail,
            failed.Count == 0 ? DialogTone.Success : DialogTone.Warning);
        await Reload();
    }

    private async void ApplyFilter_Click(object sender, RoutedEventArgs e)
    {
        var names = Orphans.Parse(FilterBox.Text);
        Orphans.Filter = names.Length > 0 ? names : Orphans.DefaultFilter;
        FilterBox.Text = string.Join(", ", Orphans.Filter);
        if (double.TryParse(HoursBox.Text.Replace(',', '.'), CultureInfo.InvariantCulture, out var h) && h >= 0) ClaudeHours = h;
        HoursBox.Text = ClaudeHours.ToString(CultureInfo.CurrentCulture);
        await Reload();
    }

    private async void DefaultFilter_Click(object sender, RoutedEventArgs e)
    {
        FilterBox.Text = string.Join(", ", Orphans.DefaultFilter);
        HoursBox.Text = 2.ToString(CultureInfo.CurrentCulture);
        await Task.Yield();
        ApplyFilter_Click(sender, e);
    }

    private void OpenLog_Click(object sender, RoutedEventArgs e)
    {
        var log = Orphans.LogFile;
        if (File.Exists(log)) Process.Start(new ProcessStartInfo(log) { UseShellExecute = true });
        else ThemedDialog.Show(this, Loc.T("Ram.OpenLog"), Loc.F("Ram.NoLog", log));
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await Reload();

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
