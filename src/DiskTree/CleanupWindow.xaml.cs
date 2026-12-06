using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;

namespace DiskTree;

/// <summary>Aufraeum-Empfehlungen: messen, auswaehlen, bereinigen.</summary>
public partial class CleanupWindow : Window
{
    private readonly Action<string> _scanPath;
    private List<CleanupItem> _items = [];
    private CancellationTokenSource? _cts;

    /// <summary>Summe dessen, was in diesem Fenster freigegeben wurde.</summary>
    public long FreedBytes { get; private set; }

    /// <param name="scanPath">Zeigt einen Ordner im Hauptfenster (scannt ihn).</param>
    public CleanupWindow(Action<string> scanPath)
    {
        InitializeComponent();
        _scanPath = scanPath;
        AdminButton.Visibility = Cleanup.IsAdmin ? Visibility.Collapsed : Visibility.Visible;
        Loaded += async (_, _) => await Reload(keepChoice: false);
        Closing += (_, e) => { if (_cts is not null) e.Cancel = true; };   // nicht mitten im Loeschen
    }

    private async Task Reload(bool keepChoice)
    {
        var previous = _items.Where(i => i.IsChecked).Select(i => i.Name).ToHashSet();
        foreach (var i in _items) i.PropertyChanged -= Item_PropertyChanged;

        _items = Cleanup.Discover();
        foreach (var i in _items)
        {
            if (i.Name == "Downloads") i.Action = () => { _scanPath(i.Paths[0]); Close(); };
            if (i.Kind == CleanupKind.Hint && i.Action is null && i.Paths.Count > 0 && System.IO.Directory.Exists(i.Paths[0]))
                i.Action = () => { _scanPath(i.Paths[0]); Close(); };
            i.PropertyChanged += Item_PropertyChanged;
        }
        ((CollectionViewSource)Resources["Grouped"]).Source = _items;

        SetBusy(true, "", "Prüfe …");
        _cts = new CancellationTokenSource();
        try
        {
            var ct = _cts.Token;
            await Task.Run(() => Parallel.ForEach(_items, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = 4 },
                item => Cleanup.Measure(item, ct)), ct);

            foreach (var i in _items)
                i.IsChecked = i.CanSelect && (keepChoice ? previous.Contains(i.Name) : i.Recommended);

            var total = _items.Where(i => i.Kind != CleanupKind.Hint && !i.Blocked).Sum(i => Math.Max(0, i.Size));
            SetStatus("", $"Insgesamt {Fmt.Size(total)} in {Fmt.Count(_items.Count(i => i.CanSelect))} Bereichen bereinigbar.");
        }
        catch (OperationCanceledException) { SetStatus("", "Abgebrochen."); }
        finally
        {
            _cts.Dispose();
            _cts = null;
            SetBusy(false, null, null);
            UpdateSelected();
        }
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
        CleanButton.IsEnabled = _cts is null && selected.Count > 0;
    }

    private void SetBusy(bool busy, string? glyph, string? text)
    {
        RefreshButton.IsEnabled = !busy;
        CleanButton.IsEnabled = !busy;
        ItemsList.IsEnabled = !busy;
        if (glyph is not null) SetStatus(glyph, text ?? "");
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

        var list = string.Join("\n", selected.Select(i => $"  •  {i.Name} – {Fmt.Size(i.Size)}"));
        var text = $"Diese Bereiche endgültig bereinigen?\n\n{list}\n\nZusammen {Fmt.Size(selected.Sum(i => i.Size))}. " +
                   "Das geht nicht über den Papierkorb und lässt sich nicht rückgängig machen.";
        if (MessageBox.Show(this, text, "Bereinigen", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
            return;

        _cts = new CancellationTokenSource();
        SetBusy(true, "", "Bereinige …");
        var total = Deleter.Result.Empty;
        try
        {
            var ct = _cts.Token;
            foreach (var item in selected)
            {
                SetStatus("", $"Bereinige {item.Name} …");
                var r = await Task.Run(() => Cleanup.Clean(item, ct), ct);
                total = total.Add(r);
            }
        }
        catch (OperationCanceledException) { }
        finally
        {
            _cts.Dispose();
            _cts = null;
        }

        FreedBytes += total.FreedBytes;
        var skipped = total.Skipped > 0 ? $" {Fmt.Count(total.Skipped)} Dateien waren in Verwendung oder ohne Recht und sind geblieben." : "";
        await Reload(keepChoice: false);
        SetStatus("", $"{Fmt.Size(total.FreedBytes)} freigegeben ({Fmt.Count(total.Deleted)} Dateien).{skipped}");
    }

    private void HintAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CleanupItem item }) item.Action?.Invoke();
    }

    private void Admin_Click(object sender, RoutedEventArgs e)
    {
        // Neustart mit Adminrechten; Windows fragt per UAC. Lehnt der Nutzer ab, bleibt alles, wie es ist.
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!, "--cleanup") { UseShellExecute = true, Verb = "runas" });
            Application.Current.Shutdown();
        }
        catch (System.ComponentModel.Win32Exception) { SetStatus("", "Ohne Adminrechte weiter."); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
