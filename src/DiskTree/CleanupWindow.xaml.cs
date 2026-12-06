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
        var previous = _items.Where(i => i.IsChecked).Select(i => i.Name).ToHashSet();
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
        SetStatus("", "Prüfe …");
        _liveTimer.Start();
        RefreshLive();
        try
        {
            var ct = cts.Token;
            // Grosse Bereiche zuerst anstossen, damit sie nicht als letzte allein laufen
            var order = _items.OrderByDescending(i => i.Group == "System" && i.Name.StartsWith("Temp", StringComparison.Ordinal))
                              .ThenByDescending(i => i.Group is "Entwicklung" or "Browser").ToList();
            await Task.Run(() => Parallel.ForEach(order, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = 6 }, item =>
            {
                Cleanup.Measure(item, ct);
                Interlocked.Increment(ref _measured);
                // Empfohlenes sofort anhaken, sobald es gemessen ist
                Dispatcher.BeginInvoke(() =>
                {
                    if (!ct.IsCancellationRequested)
                        item.IsChecked = item.CanSelect && (keepChoice ? previous.Contains(item.Name) : item.Recommended);
                });
            }), ct);

            var total = _items.Where(i => i.Kind != CleanupKind.Hint && !i.Blocked).Sum(i => Math.Max(0, i.Size));
            SetStatus("", $"Insgesamt {Fmt.Size(total)} in {Fmt.Count(_items.Count(i => i.CanSelect))} Bereichen bereinigbar.");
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
        MeasureCount.Text = $"{_measured} von {n}";
        var running = _items.Where(i => i.IsMeasuring).Select(i => i.Name).ToList();
        MeasureText.Text = running.Count == 0 ? "Prüfe Bereiche …" : "Zähle: " + string.Join(", ", running);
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
        SelectedCount.Text = selected.Count == 1 ? "1 Bereich" : $"{selected.Count} Bereiche";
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
        if (!ThemedDialog.Confirm(this, $"{Fmt.Size(planned)} freigeben?",
                "Die angehakten Bereiche werden endgültig geleert – nicht über den Papierkorb. Dateien, die gerade in Verwendung sind, bleiben stehen.",
                list, "Bereinigen", "Abbrechen", DialogTone.Danger))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        UpdateSelected();
        var progress = new DeleteProgress();
        var result = ProgressDialog.Run(this, "Räume auf", planned, progress, ct =>
        {
            var total = Deleter.Result.Empty;
            foreach (var item in selected)
            {
                ct.ThrowIfCancellationRequested();
                progress.Stage = item.Name;
                total = total.Add(Cleanup.Clean(item, ct, progress));
            }
            return total;
        }, canceledResult: new Deleter.Result(progress.Bytes, progress.Files, progress.SkippedFiles, "abgebrochen"));
        _cleaning = false;

        // Bei Abbruch steht im Ergebnis nur der Stand vor dem Start - den echten liefert progress
        var freed = Math.Max(result.FreedBytes, progress.Bytes);
        var files = Math.Max(result.Deleted, progress.Files);
        var skipped = Math.Max(result.Skipped, progress.SkippedFiles);
        FreedBytes += freed;

        var canceled = result.FirstError == "abgebrochen";
        var detail = skipped > 0 ? $"{Fmt.Count(skipped)} Dateien waren in Verwendung oder ohne Recht und sind geblieben." : null;
        ThemedDialog.Show(this, canceled ? $"Abgebrochen – {Fmt.Size(freed)} freigegeben" : $"{Fmt.Size(freed)} freigegeben",
            $"{Fmt.Count(files)} Dateien gelöscht.", detail, canceled ? DialogTone.Warning : DialogTone.Success);
        SetStatus("", $"{Fmt.Size(freed)} freigegeben ({Fmt.Count(files)} Dateien).");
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

    private const string WslStopWarning =
        "Die Distribution wird dafür angehalten – alles, was darin läuft, wird beendet (z. B. Docker, Kubernetes, " +
        "Datenbanken, offene Shells). Wer auf Nummer sicher gehen will, sichert vorher mit „wsl --export“.";

    private async void CompactWsl(WslDisk disk)
    {
        if (_cleaning) return;
        var item = _items.FirstOrDefault(i => i.Wsl == disk);
        var estimate = item is { Size: > 0 } ? $"Geschätzt frei: etwa {Fmt.Size(item.Size)}." : "Wie viel frei wird, lässt sich vorher nicht schätzen.";
        if (!Wsl.CanCompact && !Cleanup.IsAdmin)
        {
            ThemedDialog.Show(this, "Komprimieren nicht möglich",
                "Diese WSL-Version kennt „--compact“ nicht. Entweder WSL aktualisieren („wsl --update“) oder DiskTree als Administrator starten – dann komprimiert DiskTree über diskpart.",
                null, DialogTone.Warning);
            return;
        }
        var how = Wsl.CanCompact ? "" : "\n\nDiese WSL-Version kann das nicht selbst; DiskTree beendet deshalb ganz WSL (alle Distributionen) und komprimiert mit diskpart.";
        if (!ThemedDialog.Confirm(this, $"„{disk.Distro}“ komprimieren?",
                WslStopWarning + " Das kann bei großen Abbildern mehrere Minuten dauern." + how,
                $"{disk.VhdPath}\n{estimate}", "Anhalten und komprimieren", "Abbrechen", DialogTone.Warning))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        try
        {
            var (ok, freed, message) = ProgressDialog.RunSimple(this, "Komprimiere WSL-Abbild",
                $"{disk.Distro} wird angehalten und komprimiert …", disk.VhdPath, () => Wsl.Compact(disk));
            if (ok)
            {
                FreedBytes += freed;
                ThemedDialog.Show(this, $"{Fmt.Size(freed)} freigegeben", $"Das Abbild von „{disk.Distro}“ ist komprimiert.",
                    string.IsNullOrWhiteSpace(message) ? null : message, DialogTone.Success);
            }
            else ThemedDialog.Show(this, "Komprimieren fehlgeschlagen", "WSL hat einen Fehler gemeldet.", message, DialogTone.Warning);
        }
        catch (InvalidOperationException ex) { ThemedDialog.Show(this, "Komprimieren fehlgeschlagen", ex.Message, null, DialogTone.Warning); }
        finally { _cleaning = false; }
        await Reload(keepChoice: true);
    }

    private async void ToggleSparse(WslDisk disk)
    {
        if (_cleaning) return;
        var on = !disk.IsSparse;
        if (!Wsl.CanSetSparse)
        {
            ThemedDialog.Show(this, "Nicht möglich", "Diese WSL-Version kennt „--set-sparse“ nicht. Bitte WSL aktualisieren: „wsl --update“.", null, DialogTone.Warning);
            return;
        }
        var message = on
            ? "Danach gibt WSL Platz, den Linux freigibt, laufend an Windows zurück. " + WslStopWarning
            : "Danach wächst das Abbild wieder nur noch und schrumpft nicht mehr von selbst. " + WslStopWarning;
        if (on && Wsl.SparseNeedsUnsafe)
            message += "\n\nDiese WSL-Version stuft Sparse als unsicher ein (Berichte über beschädigte Abbilder) und verlangt dafür „--allow-unsafe“. Mit dem Bestätigen wird es mitgegeben.";
        if (!ThemedDialog.Confirm(this, on ? $"Sparse für „{disk.Distro}“ einschalten?" : $"Sparse für „{disk.Distro}“ ausschalten?",
                message, disk.VhdPath, on ? "Anhalten und einschalten" : "Anhalten und ausschalten", "Abbrechen", DialogTone.Warning))
            return;

        _measureCts?.Cancel();
        _cleaning = true;
        try
        {
            var (ok, output) = ProgressDialog.RunSimple(this, on ? "Schalte Sparse ein" : "Schalte Sparse aus",
                $"{disk.Distro} wird angehalten …", disk.VhdPath, () => Wsl.SetSparse(disk, on));
            if (ok)
                ThemedDialog.Show(this, on ? "Sparse ist an" : "Sparse ist aus",
                    on ? "Freigewordener Platz geht ab jetzt laufend an Windows zurück. Was schon belegt ist, gibt erst „Komprimieren“ frei."
                       : "Das Abbild schrumpft nicht mehr von selbst. „Komprimieren“ gibt Platz bei Bedarf einmalig frei.",
                    string.IsNullOrWhiteSpace(output) ? null : output, DialogTone.Success);
            else ThemedDialog.Show(this, "Umschalten fehlgeschlagen", "WSL hat einen Fehler gemeldet.", output, DialogTone.Warning);
        }
        catch (InvalidOperationException ex) { ThemedDialog.Show(this, "Umschalten fehlgeschlagen", ex.Message, null, DialogTone.Warning); }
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
        catch (Win32Exception) { SetStatus("", "Ohne Adminrechte weiter."); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
