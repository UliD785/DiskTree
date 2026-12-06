using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;

namespace DiskTree;

/// <summary>Aufraeum-Empfehlungen: messen, auswaehlen, bereinigen.</summary>
public partial class CleanupWindow : Window
{
    private readonly Action<string> _scanPath;
    private List<CleanupItem> _items = [];
    private CancellationTokenSource? _measureCts;
    private bool _cleaning;
    private int _measured;
    private readonly DispatcherTimer _liveTimer;

    /// <summary>Summe dessen, was in diesem Fenster freigegeben wurde.</summary>
    public long FreedBytes { get; private set; }

    /// <param name="scanPath">Zeigt einen Ordner im Hauptfenster (scannt ihn).</param>
    public CleanupWindow(Action<string> scanPath)
    {
        InitializeComponent();
        _scanPath = scanPath;
        AdminButton.Visibility = Cleanup.IsAdmin ? Visibility.Collapsed : Visibility.Visible;

        // Zwischenstaende der laufenden Zaehlungen sichtbar machen
        _liveTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(150), DispatcherPriority.Background, (_, _) => RefreshLive(), Dispatcher);
        _liveTimer.Stop();

        Loaded += async (_, _) => await Reload(keepChoice: false);
        Closing += (_, e) => { if (_cleaning) e.Cancel = true; else _measureCts?.Cancel(); };
    }

    private async Task Reload(bool keepChoice)
    {
        _measureCts?.Cancel();
        var previous = _items.Where(i => i.IsChecked).Select(i => i.Id).ToHashSet();
        foreach (var i in _items) i.PropertyChanged -= Item_PropertyChanged;

        _items = Cleanup.Discover();
        foreach (var i in _items)
        {
            if (i.Kind == CleanupKind.Hint && i.Action is null && i.Paths.Count > 0 && System.IO.Directory.Exists(i.Paths[0]))
            {
                var path = i.Paths[0];
                i.Action = () => { _scanPath(path); Close(); };
            }
            if (i.Wsl is { } disk)
            {
                i.Action = () => CompactWsl(disk);
                i.Action2 = () => ToggleSparse(disk);
            }
            i.PropertyChanged += Item_PropertyChanged;
        }
        ((CollectionViewSource)Resources["Grouped"]).Source = _items;

        var cts = _measureCts = new CancellationTokenSource();
        _measured = 0;
        MeasurePanel.Visibility = Visibility.Visible;
        RefreshButton.IsEnabled = false;
        SetStatus("", Loc.T("Cleanup.CheckingShort"));
        _liveTimer.Start();
        RefreshLive();
        try
        {
            var ct = cts.Token;
            // Grosse Bereiche zuerst anstossen, damit sie nicht als letzte allein laufen
            var order = _items.OrderByDescending(i => i.Id == "temp")
                              .ThenByDescending(i => i.GroupKey is "dev" or "browser").ToList();
            await Task.Run(() => Parallel.ForEach(order, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = 6 }, item =>
            {
                Cleanup.Measure(item, ct);
                Interlocked.Increment(ref _measured);
                // Empfohlenes sofort anhaken, sobald es gemessen ist
                Dispatcher.BeginInvoke(() =>
                {
                    if (!ct.IsCancellationRequested)
                        item.IsChecked = item.CanSelect && (keepChoice ? previous.Contains(item.Id) : item.Recommended);
                });
            }), ct);

            var total = _items.Where(i => i.Kind != CleanupKind.Hint && !i.Blocked).Sum(i => Math.Max(0, i.Size));
            SetStatus("", Loc.F("Cleanup.Total", Fmt.Size(total), Fmt.Count(_items.Count(i => i.CanSelect))));
        }
        catch (OperationCanceledException) { return; }
        finally
        {
            if (cts == _measureCts)
            {
                _liveTimer.Stop();
                MeasurePanel.Visibility = Visibility.Collapsed;
                RefreshButton.IsEnabled = true;
                _measureCts = null;
            }
            cts.Dispose();
            RefreshLive();
        }
    }

    private void RefreshLive()
    {
        foreach (var i in _items.Where(i => i.IsMeasuring)) i.RefreshLive();
        var n = _items.Count;
        MeasureBar.Value = n == 0 ? 0 : (double)_measured / n;
        MeasureCount.Text = Loc.F("Cleanup.MeasuredOf", _measured, n);
        var running = _items.Where(i => i.IsMeasuring).Select(i => i.Name).ToList();
        MeasureText.Text = running.Count == 0 ? Loc.T("Cleanup.Checking") : Loc.F("Cleanup.Counting", string.Join(", ", running));
        UpdateSelected();
    }

    private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CleanupItem.IsChecked) or nameof(CleanupItem.Size))
            Dispatcher.BeginInvoke(new Action(UpdateSelected));
    }

    private void UpdateSelected()
    {
        var selected = _items.Where(i => i.IsChecked && i.CanSelect).ToList();
        SelectedText.Text = Fmt.Size(selected.Sum(i => i.Size));
        SelectedCount.Text = selected.Count == 1 ? Loc.T("Cleanup.OneArea") : Loc.F("Cleanup.Areas", selected.Count);
        CleanButton.IsEnabled = !_cleaning && selected.Count > 0;
    }

    private void SetStatus(string glyph, string text)
    {
        StatusGlyph.Text = glyph;
        StatusText.Text = text;
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await Reload(keepChoice: true);

    private async void Clean_Click(object sender, RoutedEventArgs e)
    {
        var selected = _items.Where(i => i.IsChecked && i.CanSelect).ToList();
        if (selected.Count == 0) return;
        var planned = selected.Sum(i => i.Size);

        var list = string.Join("\n", selected.Select(i => $"•  {i.Name}  –  {Fmt.Size(i.Size)}"));
        if (!ThemedDialog.Confirm(this, Loc.F("Cleanup.ConfirmTitle", Fmt.Size(planned)),
                Loc.T("Cleanup.ConfirmText"), list, Loc.T("Cleanup.Clean"), null, DialogTone.Danger))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        UpdateSelected();
        var progress = new DeleteProgress();
        var result = ProgressDialog.Run(this, Loc.T("Cleanup.ProgressTitle"), planned, progress, ct =>
        {
            var total = Deleter.Result.Empty;
            foreach (var item in selected)
            {
                ct.ThrowIfCancellationRequested();
                progress.Stage = item.Name;
                total = total.Add(Cleanup.Clean(item, ct, progress));
            }
            return total;
        }, canceledResult: new Deleter.Result(progress.Bytes, progress.Files, progress.SkippedFiles, Deleter.CanceledMarker));
        _cleaning = false;

        // Bei Abbruch steht im Ergebnis nur der Stand vor dem Start - den echten liefert progress
        var freed = Math.Max(result.FreedBytes, progress.Bytes);
        var files = Math.Max(result.Deleted, progress.Files);
        var skipped = Math.Max(result.Skipped, progress.SkippedFiles);
        FreedBytes += freed;

        var canceled = result.FirstError == Deleter.CanceledMarker;
        var detail = skipped > 0 ? Loc.F("Cleanup.SkippedDetail", Fmt.Count(skipped)) : null;
        ThemedDialog.Show(this, Loc.F(canceled ? "Cleanup.CanceledFreed" : "Common.Freed", Fmt.Size(freed)),
            Loc.F("Cleanup.FilesDeleted", Fmt.Count(files)), detail, canceled ? DialogTone.Warning : DialogTone.Success);
        SetStatus("", Loc.F("Cleanup.StatusFreed", Fmt.Size(freed), Fmt.Count(files)));
        await Reload(keepChoice: false);
    }

    private void HintAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CleanupItem item }) item.Action?.Invoke();
    }

    private void HintAction2_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CleanupItem item }) item.Action2?.Invoke();
    }

    // ---------- WSL ----------

    private static string WslStopWarning => Loc.T("Wsl.StopWarning");

    private async void CompactWsl(WslDisk disk)
    {
        if (_cleaning) return;
        var item = _items.FirstOrDefault(i => i.Wsl == disk);
        var estimate = item is { Size: > 0 } ? Loc.F("Wsl.EstimateShort", Fmt.Size(item.Size)) : Loc.T("Wsl.NoEstimate");
        if (!Wsl.CanCompact && !Cleanup.IsAdmin)
        {
            ThemedDialog.Show(this, Loc.T("Wsl.CompactImpossibleTitle"), Loc.T("Wsl.NoCompact"),
                null, DialogTone.Warning);
            return;
        }
        var how = Wsl.CanCompact ? "" : "\n\n" + Loc.T("Wsl.DiskpartFallback");
        if (!ThemedDialog.Confirm(this, Loc.F("Wsl.CompactTitle", disk.Distro),
                WslStopWarning + " " + Loc.T("Wsl.CompactDuration") + how,
                $"{disk.VhdPath}\n{estimate}", Loc.T("Wsl.CompactButton"), null, DialogTone.Warning))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        try
        {
            var (ok, freed, message) = ProgressDialog.RunSimple(this, Loc.T("Wsl.CompactProgress"),
                Loc.F("Wsl.CompactStage", disk.Distro), disk.VhdPath, () => Wsl.Compact(disk));
            if (ok)
            {
                FreedBytes += freed;
                ThemedDialog.Show(this, Loc.F("Common.Freed", Fmt.Size(freed)), Loc.F("Wsl.CompactDone", disk.Distro),
                    string.IsNullOrWhiteSpace(message) ? null : message, DialogTone.Success);
            }
            else ThemedDialog.Show(this, Loc.T("Wsl.CompactFailed"), Loc.T("Wsl.ReportedError"), message, DialogTone.Warning);
        }
        catch (InvalidOperationException ex) { ThemedDialog.Show(this, Loc.T("Wsl.CompactFailed"), ex.Message, null, DialogTone.Warning); }
        finally { _cleaning = false; }
        await Reload(keepChoice: true);
    }

    private async void ToggleSparse(WslDisk disk)
    {
        if (_cleaning) return;
        var on = !disk.IsSparse;
        if (!Wsl.CanSetSparse)
        {
            ThemedDialog.Show(this, Loc.T("Wsl.NotPossible"), Loc.T("Wsl.NoSparse"), null, DialogTone.Warning);
            return;
        }
        var message = on
            ? Loc.T("Wsl.SparseOnText") + " " + WslStopWarning
            : Loc.T("Wsl.SparseOffText") + " " + WslStopWarning;
        if (on && Wsl.SparseNeedsUnsafe)
            message += "\n\n" + Loc.T("Wsl.SparseUnsafe");
        if (!ThemedDialog.Confirm(this, Loc.F(on ? "Wsl.SparseOnTitle" : "Wsl.SparseOffTitle", disk.Distro),
                message, disk.VhdPath, Loc.T(on ? "Wsl.SparseOnButton" : "Wsl.SparseOffButton"), null, DialogTone.Warning))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        try
        {
            var (ok, output) = ProgressDialog.RunSimple(this, Loc.T(on ? "Wsl.SparseOnProgress" : "Wsl.SparseOffProgress"),
                Loc.F("Wsl.Stopping", disk.Distro), disk.VhdPath, () => Wsl.SetSparse(disk, on));
            if (ok)
                ThemedDialog.Show(this, Loc.T(on ? "Wsl.SparseIsOn" : "Wsl.SparseIsOff"),
                    Loc.T(on ? "Wsl.SparseOnDone" : "Wsl.SparseOffDone"),
                    string.IsNullOrWhiteSpace(output) ? null : output, DialogTone.Success);
            else ThemedDialog.Show(this, Loc.T("Wsl.ToggleFailed"), Loc.T("Wsl.ReportedError"), output, DialogTone.Warning);
        }
        catch (InvalidOperationException ex) { ThemedDialog.Show(this, Loc.T("Wsl.ToggleFailed"), ex.Message, null, DialogTone.Warning); }
        finally { _cleaning = false; }
        await Reload(keepChoice: true);
    }

    private void Admin_Click(object sender, RoutedEventArgs e)
    {
        // Neustart mit Adminrechten; Windows fragt per UAC. Lehnt der Nutzer ab, bleibt alles, wie es ist.
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!, "--cleanup") { UseShellExecute = true, Verb = "runas" });
            Application.Current.Shutdown();
        }
        catch (Win32Exception) { SetStatus("", Loc.T("Cleanup.NoAdmin")); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
