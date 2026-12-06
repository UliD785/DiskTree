using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;

namespace DiskTree;

public partial class MainWindow : Window
{
    private CancellationTokenSource? _cts;
    private Scanner? _scanner;
    private Node? _root;
    private NodeViewModel? _rootVm;
    private Metric _metric = Metric.Size;
    private readonly Stopwatch _watch = new();
    private readonly DispatcherTimer _progressTimer;
    private int _selectionVersion;
    private List<DriveItem> _drives = [];

    private static readonly string SettingsDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DiskTree");

    public MainWindow()
    {
        InitializeComponent();
        _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _progressTimer.Tick += (_, _) => ShowProgress();
        ApplyTheme(LoadThemeSetting());
        LoadDrives();

        Loaded += async (_, _) =>
        {
            // Aufruf mit Pfad: DiskTree.exe "D:\Daten" scannt sofort.
            var args = Environment.GetCommandLineArgs();
            // Neustart mit Adminrechten aus dem Aufraeum-Fenster
            if (args.Length > 1 && args[1] == "--cleanup") { OpenCleanup(); return; }
            if (args.Length > 1 && Directory.Exists(args[1]))
            {
                SelectPath(args[1]);
                await StartScan(args[1]);
            }
        };
    }

    // ---------- Darstellung ----------

    private static readonly string[] ThemeOrder = ["System", "Light", "Dark"];

    private void Theme_Click(object sender, RoutedEventArgs e)
    {
        var current = Application.Current.ThemeMode.Value ?? "System";
        var next = ThemeOrder[(Array.IndexOf(ThemeOrder, current) + 1) % ThemeOrder.Length];
        ApplyTheme(next);
        try
        {
            Directory.CreateDirectory(SettingsDir);
            File.WriteAllText(Path.Combine(SettingsDir, "theme.txt"), next);
        }
        catch (IOException) { /* Einstellung ist Bequemlichkeit */ }
        catch (UnauthorizedAccessException) { }
    }

    private void ApplyTheme(string mode)
    {
        Application.Current.ThemeMode = mode switch
        {
            "Light" => ThemeMode.Light,
            "Dark" => ThemeMode.Dark,
            _ => ThemeMode.System,
        };
        (ThemeGlyph.Text, ThemeButton.ToolTip) = mode switch
        {
            "Light" => ("\uE706", "Darstellung: Hell – klicken für Dunkel"),
            "Dark" => ("\uE708", "Darstellung: Dunkel – klicken für System"),
            _ => ("\uE790", "Darstellung: wie Windows – klicken für Hell"),
        };
    }

    private static string LoadThemeSetting()
    {
        try
        {
            var f = Path.Combine(SettingsDir, "theme.txt");
            return File.Exists(f) ? File.ReadAllText(f).Trim() : "System";
        }
        catch (Exception) { return "System"; }
    }

    // ---------- Aufraeumen ----------

    private void Cleanup_Click(object sender, RoutedEventArgs e) => OpenCleanup();

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private void OpenCleanup()
    {
        string? scanAfter = null;
        var w = new CleanupWindow(path => scanAfter = path) { Owner = this };
        w.ShowDialog();

        if (w.FreedBytes > 0)
        {
            SetStatus("", $"Aufgeräumt: {Fmt.Size(w.FreedBytes)} freigegeben. Neu scannen zeigt den aktuellen Stand im Baum.");
            if (_root is not null) ShowDriveUsage(_root.FullPath, _root);
            else RefreshDrives();
        }
        if (scanAfter is not null && _cts is null)
        {
            SelectPath(scanAfter);
            _ = StartScan(scanAfter);
        }
    }

    // ---------- Laufwerke ----------

    private void LoadDrives()
    {
        _drives = ReadDrives();
        DriveBox.ItemsSource = _drives;
        DriveBox.SelectedIndex = _drives.Count > 0 ? 0 : -1;
    }

    /// <summary>
    /// Liest Belegung und freien Platz der Laufwerke neu - nach Loeschen, Aufraeumen und Scan.
    /// Gewaehlte Ordner bleiben in der Liste, die Auswahl bleibt stehen.
    /// </summary>
    private void RefreshDrives()
    {
        var selected = (DriveBox.SelectedItem as DriveItem)?.Root;
        var drives = ReadDrives();
        var folders = _drives.Where(i => !drives.Any(d => string.Equals(d.Root, i.Root, StringComparison.OrdinalIgnoreCase))
                                         && Path.GetPathRoot(i.Root) != i.Root);
        _drives = [.. drives, .. folders];
        DriveBox.ItemsSource = _drives;
        DriveBox.SelectedItem = _drives.FirstOrDefault(i => string.Equals(i.Root, selected, StringComparison.OrdinalIgnoreCase));
    }

    private static List<DriveItem> ReadDrives()
    {
        var items = new List<DriveItem>();
        foreach (var d in DriveInfo.GetDrives())
        {
            try
            {
                if (!d.IsReady) continue;
                var label = string.IsNullOrWhiteSpace(d.VolumeLabel) ? DriveTypeName(d.DriveType) : d.VolumeLabel;
                var used = d.TotalSize - d.TotalFreeSpace;
                items.Add(new DriveItem(d.RootDirectory.FullName,
                    $"{label} ({d.Name.TrimEnd('\\')})",
                    $"{Fmt.Size(d.AvailableFreeSpace)} frei von {Fmt.Size(d.TotalSize)}",
                    d.TotalSize == 0 ? 0 : (double)used / d.TotalSize,
                    ShellIcons.ForPath(d.RootDirectory.FullName)));
            }
            catch (IOException) { /* Laufwerk verschwunden */ }
        }
        return items;
    }

    private static string DriveTypeName(DriveType t) => t switch
    {
        DriveType.Fixed => "Lokaler Datenträger",
        DriveType.Removable => "Wechseldatenträger",
        DriveType.Network => "Netzlaufwerk",
        DriveType.CDRom => "Optisches Laufwerk",
        _ => "Laufwerk",
    };

    private void SelectPath(string path)
    {
        path = Path.GetFullPath(path);
        var existing = _drives.FirstOrDefault(i => string.Equals(i.Root, path, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            existing = new DriveItem(path, Path.GetFileName(path.TrimEnd('\\')) is { Length: > 0 } n ? n : path,
                                     path, 0, ShellIcons.Folder);
            _drives = [.. _drives, existing];
            DriveBox.ItemsSource = _drives;
        }
        DriveBox.SelectedItem = existing;
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog { Title = "Ordner zum Scannen wählen" };
        if (dlg.ShowDialog(this) == true)
            SelectPath(dlg.FolderName);
    }

    // ---------- Scannen ----------

    private async void Scan_Click(object sender, RoutedEventArgs e)
    {
        if (DriveBox.SelectedItem is DriveItem item)
            await StartScan(item.Root);
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => _cts?.Cancel();

    private async Task StartScan(string path)
    {
        if (_cts is not null) return;
        _cts = new CancellationTokenSource();
        _scanner = new Scanner();
        _root = null;
        _rootVm = null;
        Tree.ItemsSource = null;
        ClearSelectionPanel();
        SetBusy(true);

        try
        {
            var scanner = _scanner;
            var ct = _cts.Token;
            _root = await Task.Run(() => scanner.Scan(path, ct), ct);
            ShowTree(null, null);
            ShowDriveUsage(path, _root);
            SetStatus("\uE73E", Summary(scanner, "Fertig"));
        }
        catch (OperationCanceledException) { SetStatus("\uE711", "Abgebrochen."); }
        catch (Exception ex) { SetStatus("\uE783", "Fehler: " + ex.Message); }
        finally
        {
            SetBusy(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private async void RescanSelected_Click(object sender, RoutedEventArgs e)
    {
        if (_cts is not null || Tree.SelectedItem is not NodeViewModel vm || !vm.IsDirectory) return;
        await RescanNode(vm.Node, "Neu gescannt: ");
    }

    /// <summary>Scannt einen Ordner neu und setzt ihn in den bestehenden Baum ein.</summary>
    private async Task RescanNode(Node old, string statusPrefix)
    {
        if (old.Parent is null) { await StartScan(old.FullPath); return; }

        var expanded = CollectExpanded();
        _cts = new CancellationTokenSource();
        _scanner = new Scanner();
        SetBusy(true);
        try
        {
            var scanner = _scanner;
            var ct = _cts.Token;
            var path = old.FullPath;
            var fresh = await Task.Run(() => scanner.Scan(path, ct, old.Parent), ct);

            // Neuen Knoten einsetzen und die Summen der Vorfahren nachziehen.
            var parent = old.Parent!;
            parent.Children![parent.Children.IndexOf(old)] = fresh;
            ApplyDelta(parent, fresh.Size - old.Size, fresh.Allocated - old.Allocated,
                       fresh.FileCount - old.FileCount, fresh.FolderCount - old.FolderCount);

            ShowTree(expanded, path);
            ShowDriveUsage(_root!.FullPath, _root);
            SetStatus("\uE73E", Summary(scanner, statusPrefix + path));
        }
        catch (OperationCanceledException) { SetStatus("\uE711", "Abgebrochen."); }
        catch (Exception ex) { SetStatus("\uE783", "Fehler: " + ex.Message); }
        finally
        {
            SetBusy(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    /// <summary>Traegt eine Aenderung in alle Vorfahren ein und sortiert dort neu.</summary>
    private static void ApplyDelta(Node from, long dSize, long dAlloc, long dFiles, long dFolders)
    {
        for (var p = from; p is not null; p = p.Parent)
        {
            p.Size += dSize;
            p.Allocated += dAlloc;
            p.FileCount += dFiles;
            p.FolderCount += dFolders;
            p.Children!.Sort((a, b) => b.Size.CompareTo(a.Size));
        }
    }

    // ---------- Loeschen ----------

    private void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        if (Tree.SelectedItem is NodeViewModel vm) _ = DeleteNode(vm.Node, permanent: false);
    }

    private void DeleteSelectedPermanently_Click(object sender, RoutedEventArgs e)
    {
        if (Tree.SelectedItem is NodeViewModel vm) _ = DeleteNode(vm.Node, permanent: true);
    }

    private void FileDelete_Click(object sender, RoutedEventArgs e)
    {
        if (FilesList.SelectedItem is FileRow row) _ = DeleteNode(row.Node, permanent: false);
    }

    private void FileDeletePermanently_Click(object sender, RoutedEventArgs e)
    {
        if (FilesList.SelectedItem is FileRow row) _ = DeleteNode(row.Node, permanent: true);
    }

    // Entf = Papierkorb, Umschalt+Entf = endgueltig - wie im Explorer
    private void Tree_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Delete || Tree.SelectedItem is not NodeViewModel vm) return;
        e.Handled = true;
        _ = DeleteNode(vm.Node, Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
    }

    private void FilesList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Delete || FilesList.SelectedItem is not FileRow row) return;
        e.Handled = true;
        _ = DeleteNode(row.Node, Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
    }

    private async Task DeleteNode(Node node, bool permanent)
    {
        if (_cts is not null) return;   // waehrend eines Scans nicht
        var path = node.FullPath;

        if (node.Parent is null)
        {
            ThemedDialog.Show(this, "Nicht löschbar", "Den gescannten Ordner selbst löscht DiskTree nicht – bitte einen Eintrag darin wählen.");
            return;
        }
        if (Deleter.Refusal(path) is { } why)
        {
            ThemedDialog.Show(this, "Löschen nicht möglich", why, path, DialogTone.Warning);
            return;
        }

        var what = node.IsDirectory
            ? $"Ordner mit {Fmt.Count(node.FileCount)} Dateien und {Fmt.Count(node.FolderCount)} Unterordnern, {Fmt.Size(node.Size)}."
            : $"Datei, {Fmt.Size(node.Size)}.";
        if (node.IsLink) what = "Verknüpfung – gelöscht wird nur der Link, nicht sein Ziel.";
        var message = what + (permanent ? " Das lässt sich nicht rückgängig machen." : " Wiederherstellen geht über den Papierkorb.");
        if (Deleter.IsSystemArea(path))
            message += "\n\nAchtung: Das liegt in einem System- oder Programmordner. Programme oder Windows können danach Fehler zeigen.";

        var title = permanent ? $"„{node.Name}“ endgültig löschen?" : $"„{node.Name}“ in den Papierkorb?";
        var tone = permanent ? DialogTone.Danger : Deleter.IsSystemArea(path) ? DialogTone.Warning : DialogTone.Question;
        if (!ThemedDialog.Confirm(this, title, message, path, permanent ? "Endgültig löschen" : "In den Papierkorb", "Abbrechen", tone))
            return;

        var expanded = CollectExpanded();
        string? error = null;
        long skipped = 0;
        if (permanent)
        {
            SetStatus("", "Lösche " + path + " …");
            var progress = new DeleteProgress { Stage = node.Name };
            try
            {
                var r = ProgressDialog.Run(this, "Lösche", node.Size, progress,
                    ct => Deleter.DeletePermanently(path, ct, progress),
                    canceledResult: new Deleter.Result(progress.Bytes, progress.Files, progress.SkippedFiles, "abgebrochen"));
                skipped = Math.Max(r.Skipped, progress.SkippedFiles);
                error = r.FirstError;
            }
            catch (InvalidOperationException ex) { error = ex.Message; }
        }
        else
        {
            // Auf dem UI-Thread: Windows zeigt dabei seinen eigenen Fortschritt und seine Rueckfragen.
            var owner = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var (ok, aborted, err) = Deleter.ToRecycleBin(path, owner);
            if (aborted) error = "abgebrochen";
            else if (!ok) error = err;
        }

        var gone = !File.Exists(path) && !Directory.Exists(path);
        if (gone)
        {
            var parent = node.Parent!;
            parent.Children!.Remove(node);
            ApplyDelta(parent, -node.Size, -node.Allocated,
                       node.IsDirectory ? -node.FileCount : -1,
                       node.IsDirectory ? -(node.FolderCount + 1) : 0);
            ShowTree(expanded, parent.FullPath);
            ShowDriveUsage(_root!.FullPath, _root);
            SetStatus("", (permanent ? "Gelöscht: " : "In den Papierkorb: ") + $"{path} ({Fmt.Size(node.Size)})");
        }
        else if (node.IsDirectory)
        {
            // Teilweise geloescht (gesperrte Dateien) - den Rest neu einlesen
            await RescanNode(node, "Nicht alles gelöscht, neu eingelesen: ");
            SetStatus("", $"Nicht alles gelöscht ({Fmt.Count(skipped)} Dateien in Verwendung oder ohne Recht): {error ?? path}");
        }
        else
        {
            SetStatus("", "Nicht gelöscht: " + (error ?? path));
        }
    }

    private static string Capitalize(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];

    // ---------- Umschalten Groesse / Belegt ----------

    private void Metric_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsInitialized) return;
        var metric = ByAllocatedButton.IsChecked == true ? Metric.Allocated : Metric.Size;
        if (metric == _metric) return;
        _metric = metric;

        SizeHeader.FontWeight = metric == Metric.Size ? FontWeights.SemiBold : FontWeights.Normal;
        AllocHeader.FontWeight = metric == Metric.Allocated ? FontWeights.SemiBold : FontWeights.Normal;

        if (_root is null) return;
        var selected = (Tree.SelectedItem as NodeViewModel)?.Node.FullPath;
        ShowTree(CollectExpanded(), selected);
    }

    /// <summary>Baut die Ansicht neu auf und stellt aufgeklappte Ordner und die Auswahl wieder her.</summary>
    private void ShowTree(HashSet<string>? expanded, string? selectPath)
    {
        if (_root is null) return;
        _rootVm = new NodeViewModel(_root, null, _metric) { IsExpanded = true };
        Tree.ItemsSource = new[] { _rootVm };
        EmptyState.Visibility = Visibility.Collapsed;
        ExpandButton.IsEnabled = true;

        if (expanded is not null) RestoreExpanded(_rootVm, expanded, selectPath);
        if (selectPath is null || string.Equals(selectPath, _root.FullPath, StringComparison.OrdinalIgnoreCase))
            _rootVm.IsSelected = true;
    }

    private HashSet<string> CollectExpanded()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (_rootVm is not null) Collect(_rootVm);
        return set;

        void Collect(NodeViewModel vm)
        {
            if (!vm.IsExpanded) return;
            set.Add(vm.Node.FullPath);
            foreach (var c in vm.Children) Collect(c);
        }
    }

    private static void RestoreExpanded(NodeViewModel vm, HashSet<string> set, string? selectPath)
    {
        foreach (var c in vm.Children)
        {
            var p = c.Node.FullPath;
            if (selectPath is not null && string.Equals(p, selectPath, StringComparison.OrdinalIgnoreCase)) c.IsSelected = true;
            if (c.IsDirectory && set.Contains(p)) { c.IsExpanded = true; RestoreExpanded(c, set, selectPath); }
        }
    }

    // ---------- Status ----------

    private void SetBusy(bool busy)
    {
        ScanButton.IsEnabled = !busy;
        BrowseButton.IsEnabled = !busy;
        DriveBox.IsEnabled = !busy;
        CancelButton.IsEnabled = busy;
        ExpandButton.IsEnabled = !busy && _root is not null;
        BusyBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        if (busy) { _watch.Restart(); _progressTimer.Start(); ShowProgress(); }
        else { _watch.Stop(); _progressTimer.Stop(); }
    }

    private void SetStatus(string glyph, string text)
    {
        StatusGlyph.Text = glyph;
        StatusText.Text = text;
    }

    private void ShowProgress()
    {
        if (_scanner is null) return;
        SetStatus("\uE895", $"Scanne … {Fmt.Count(_scanner.Files)} Dateien · {Fmt.Count(_scanner.Folders)} Ordner · " +
                            $"{Fmt.Size(_scanner.Bytes)} · {_watch.Elapsed:mm\\:ss} · {_scanner.Current}");
    }

    private string Summary(Scanner s, string prefix)
    {
        var denied = s.Denied > 0 ? $" · {Fmt.Count(s.Denied)} Ordner ohne Zugriff" : "";
        return $"{prefix}: {Fmt.Count(s.Files)} Dateien, {Fmt.Count(s.Folders)} Ordner, {Fmt.Size(s.Bytes)} " +
               $"(belegt {Fmt.Size(s.AllocatedBytes)}) in {_watch.Elapsed.TotalSeconds:N1} s{denied}";
    }

    private void ShowDriveUsage(string path, Node root)
    {
        RefreshDrives();
        try
        {
            var d = new DriveInfo(Path.GetPathRoot(path)!);
            var used = d.TotalSize - d.TotalFreeSpace;
            DriveIcon.Source = ShellIcons.ForPath(d.RootDirectory.FullName);
            DriveBar.Value = d.TotalSize == 0 ? 0 : (double)used / d.TotalSize;
            DriveText.Text = $"Laufwerk {d.Name.TrimEnd('\\')}  ·  {Fmt.Size(used)} belegt  ·  {Fmt.Size(d.AvailableFreeSpace)} frei von {Fmt.Size(d.TotalSize)}";
            ScannedText.Text = Fmt.Size(root.Size);
            ScannedAllocText.Text = Fmt.Size(root.Allocated);
            DrivePanel.Visibility = Visibility.Visible;
        }
        catch (Exception) { DrivePanel.Visibility = Visibility.Collapsed; }
    }

    // ---------- Baum ----------

    private void Expand_Click(object sender, RoutedEventArgs e)
    {
        var vm = Tree.SelectedItem as NodeViewModel ?? _rootVm;
        while (vm is not null)
        {
            vm.IsExpanded = true;
            var next = vm.Children.FirstOrDefault(c => c.IsDirectory && NodeViewModel.ValueOf(c.Node, _metric) > 0);
            if (next is null) { vm.IsSelected = true; break; }
            vm = next;
        }
    }

    private async void Tree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is not NodeViewModel vm) return;
        var node = vm.Node;
        var version = ++_selectionVersion;

        SelIcon.Source = vm.Icon;
        SelName.Text = node.Parent is null ? node.Name : node.Name;
        SelInfo.Text = node.IsDirectory
            ? $"{Fmt.Size(node.Size)} · belegt {Fmt.Size(node.Allocated)} · {Fmt.Count(node.FileCount)} Dateien · {Fmt.Count(node.FolderCount)} Ordner"
            : $"{Fmt.Size(node.Size)} · belegt {Fmt.Size(node.Allocated)} · geändert {node.Modified:dd.MM.yyyy HH:mm}";
        SelPath.Text = node.FullPath;

        var target = node.IsDirectory ? node : node.Parent ?? node;
        var metric = _metric;
        var (files, exts) = await Task.Run(() => (
            Scanner.LargestFiles(target, 200, n => NodeViewModel.ValueOf(n, metric)),
            Scanner.ByExtension(target, metric == Metric.Allocated)));
        if (version != _selectionVersion) return; // inzwischen anders ausgewaehlt

        // Symbole und Typnamen auf dem UI-Thread holen (Shell-Aufrufe brauchen STA).
        FilesList.ItemsSource = files.Select(f => new FileRow(
            ShellIcons.ForFile(f.Name), f.Name, Fmt.Size(f.Size), Fmt.Size(f.Allocated),
            f.Parent?.FullPath ?? "", f.Modified.ToString("dd.MM.yyyy HH:mm"), f.FullPath, f)).ToList();
        ExtList.ItemsSource = exts.Select(x => new ExtensionRow(
            ShellIcons.ForFile("x" + (x.Extension == "(ohne)" ? "" : x.Extension)), x.Extension, ShellIcons.TypeNameOf(x.Extension),
            Fmt.Size(x.Size), Fmt.Size(x.Allocated), Fmt.Count(x.Count), Fmt.Percent(x.Share),
            x.Share * NodeViewModel.BarWidth, metric == Metric.Allocated)).ToList();
    }

    private void ClearSelectionPanel()
    {
        SelIcon.Source = null;
        SelName.Text = "Keine Auswahl";
        SelInfo.Text = "";
        SelPath.Text = "";
        FilesList.ItemsSource = null;
        ExtList.ItemsSource = null;
        DrivePanel.Visibility = Visibility.Collapsed;
        EmptyState.Visibility = Visibility.Visible;
        ExpandButton.IsEnabled = false;
    }

    private void Tree_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Tree.SelectedItem is NodeViewModel { IsDirectory: false } vm)
            RevealInExplorer(vm.Node.FullPath);
    }

    // Im TreeView waehlt ein Rechtsklick die Zeile nicht aus - das Kontextmenue wirkte
    // sonst auf den zuvor markierten Eintrag (meist den Ordner statt der Datei).
    private void Tree_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        for (var d = e.OriginalSource as DependencyObject; d is not null;
             d = d is System.Windows.Media.Visual ? System.Windows.Media.VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
        {
            if (d is TreeViewItem item)
            {
                item.IsSelected = true;
                item.Focus();
                return;
            }
            if (d is TreeView) return;
        }
    }

    private void ShowInExplorer_Click(object sender, RoutedEventArgs e)
    {
        if (Tree.SelectedItem is NodeViewModel vm) RevealInExplorer(vm.Node.FullPath);
    }

    private void CopyPath_Click(object sender, RoutedEventArgs e)
    {
        if (Tree.SelectedItem is NodeViewModel vm) Clipboard.SetText(vm.Node.FullPath);
    }

    // ---------- Dateiliste ----------

    private void FilesList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (FilesList.SelectedItem is FileRow row) RevealInExplorer(row.FullPath);
    }

    private void FileShowInExplorer_Click(object sender, RoutedEventArgs e)
    {
        if (FilesList.SelectedItem is FileRow row) RevealInExplorer(row.FullPath);
    }

    private void FileCopyPath_Click(object sender, RoutedEventArgs e)
    {
        if (FilesList.SelectedItem is FileRow row) Clipboard.SetText(row.FullPath);
    }

    private static void RevealInExplorer(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"") { UseShellExecute = true });
        }
        catch (Exception) { /* Explorer nicht startbar - nichts zu tun */ }
    }
}
