using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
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
        FitToWorkArea();
        // Den WSL-Monitor gibt es nur, wenn WSL-2-Distributionen registriert sind
        if (Wsl.FindDisks().Count == 0) WslButton.Visibility = Visibility.Collapsed;
        PrepareCompactCommands();
        SizeChanged += (_, _) => { FitDriveBox(); FitCommandBar(); };
        _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _progressTimer.Tick += (_, _) => ShowProgress();
        ApplyTheme(LoadThemeSetting());
        LoadDrives();

        Loaded += async (_, _) =>
        {
            // Update-Suche im Hintergrund, blockiert weder Start noch Scan
            if (Updater.AutoCheck) _ = Dispatcher.InvokeAsync(() => CheckForUpdates(manual: false), DispatcherPriority.ApplicationIdle);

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

    private string _theme = "System";

    /// <summary>Zahnrad: Untermenues fuer Darstellung und Sprache, dazu Info.</summary>
    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu { PlacementTarget = SettingsButton, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };

        var theme = new MenuItem { Header = Loc.T("Settings.Theme"), Icon = MenuGlyph("") };
        foreach (var (mode, key, glyph) in new[] { ("System", "Settings.ThemeSystem", ""), ("Light", "Settings.ThemeLight", ""), ("Dark", "Settings.ThemeDark", "") })
        {
            var item = new MenuItem { Header = Loc.T(key), IsCheckable = true, IsChecked = _theme == mode, Icon = MenuGlyph(glyph) };
            item.Click += (_, _) => { ApplyTheme(mode); SaveThemeSetting(mode); };
            theme.Items.Add(item);
        }

        var language = new MenuItem { Header = Loc.T("Settings.Language"), Icon = MenuGlyph("") };
        var systemName = Loc.Languages.First(l => l.Code == Loc.SystemLanguage).Name;
        var sys = new MenuItem { Header = Loc.F("Settings.LanguageSystem", systemName), IsCheckable = true, IsChecked = Loc.Instance.Preference == "" };
        sys.Click += (_, _) => SetLanguage("");
        language.Items.Add(sys);
        language.Items.Add(new Separator());
        foreach (var (code, name) in Loc.Languages)
        {
            var item = new MenuItem { Header = name, IsCheckable = true, IsChecked = Loc.Instance.Preference == code };
            item.Click += (_, _) => SetLanguage(code);
            language.Items.Add(item);
        }

        var about = new MenuItem { Header = Loc.T("Settings.About"), Icon = MenuGlyph("") };
        about.Click += About_Click;

        var auto = new MenuItem { Header = Loc.T("Settings.AutoUpdate"), IsCheckable = true, IsChecked = Updater.AutoCheck };
        auto.Click += (_, _) => Updater.AutoCheck = auto.IsChecked;
        var checkNow = new MenuItem { Header = Loc.T("Settings.CheckNow"), Icon = MenuGlyph("") };
        checkNow.Click += async (_, _) => await CheckForUpdates(manual: true);

        menu.Items.Add(theme);
        menu.Items.Add(language);
        menu.Items.Add(new Separator());
        menu.Items.Add(auto);
        menu.Items.Add(checkNow);
        menu.Items.Add(new Separator());
        menu.Items.Add(about);
        menu.IsOpen = true;
    }

    // ---------- Updates ----------

    private UpdateInfo? _update;

    /// <summary>
    /// Sucht ein neueres Release. Automatisch: still, ohne Fehlermeldung, uebersprungene Version zaehlt nicht.
    /// Von Hand: meldet auch "aktuell" und Fehler.
    /// </summary>
    private async Task CheckForUpdates(bool manual)
    {
        UpdateInfo? info;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            info = await Updater.CheckAsync(cts.Token);
        }
        catch (Exception ex)
        {
            if (manual) ThemedDialog.Show(this, Loc.T("Update.CheckFailed"), Loc.T("Update.CheckFailedText"), ex.Message, DialogTone.Warning);
            return;
        }

        if (info is null)
        {
            if (manual) ThemedDialog.Show(this, Loc.T("Update.UpToDate"), Loc.F("Update.UpToDateText", Updater.Current.ToString(3)), null, DialogTone.Success);
            return;
        }
        if (!manual && Updater.Skipped == info.Version.ToString()) return;
        _update = info;
        ShowUpdateBar();
    }

    private void ShowUpdateBar()
    {
        if (_update is null) { UpdateBar.Visibility = Visibility.Collapsed; return; }
        UpdateText.Text = Loc.F("Update.Available", _update.Version.ToString(3), Updater.Current.ToString(3));
        UpdateBar.Visibility = Visibility.Visible;
    }

    private void UpdateInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_update is not { } info) return;
        if (!ThemedDialog.Confirm(this, Loc.F("Update.ConfirmTitle", info.Version.ToString(3)), Loc.T("Update.ConfirmText"),
                null, Loc.T("Update.ConfirmButton"), null, DialogTone.Question))
            return;
        string setup;
        try
        {
            setup = ProgressDialog.RunSimple(this, Loc.T("Update.Downloading"),
                Loc.F("Update.DownloadingStage", info.Version.ToString(3)), info.SetupUrl, () => Updater.Download(info));
        }
        catch (Exception ex)
        {
            ThemedDialog.Show(this, Loc.T("Update.Failed"), ex.Message, null, DialogTone.Warning);
            return;
        }
        try { Updater.InstallAndRestart(setup); }
        catch (Exception ex)
        {
            ThemedDialog.Show(this, Loc.T("Update.Failed"), ex.Message, setup, DialogTone.Warning);
            return;
        }
        _cts?.Cancel();
        Application.Current.Shutdown();
    }

    private void UpdateNotes_Click(object sender, RoutedEventArgs e)
    {
        if (_update is null) return;
        try { Process.Start(new ProcessStartInfo(_update.PageUrl) { UseShellExecute = true }); }
        catch (Exception) { /* kein Browser */ }
    }

    private void UpdateSkip_Click(object sender, RoutedEventArgs e)
    {
        if (_update is null) return;
        Updater.Skipped = _update.Version.ToString();
        _update = null;
        ShowUpdateBar();
    }

    private void UpdateDismiss_Click(object sender, RoutedEventArgs e)
    {
        _update = null;
        ShowUpdateBar();
    }

    private static TextBlock MenuGlyph(string glyph) =>
        new() { Text = glyph, FontFamily = (System.Windows.Media.FontFamily)Application.Current.FindResource("Icons"), FontSize = 14 };

    private void SetLanguage(string preference)
    {
        Loc.Instance.Set(preference);
        Loc.SavePreference(preference);
        Relocalize();
    }

    /// <summary>Texte, die der Code gesetzt hat, in der neuen Sprache neu erzeugen.</summary>
    private void Relocalize()
    {
        RefreshDrives();
        // Beschriftungen haben jetzt eine andere Laenge
        Dispatcher.InvokeAsync(FitCommandBar, DispatcherPriority.Loaded);
        if (_root is not null)
        {
            var selected = (Tree.SelectedItem as NodeViewModel)?.Node.FullPath;
            ShowTree(CollectExpanded(), selected);
            ShowDriveUsage(_root.FullPath, _root);
        }
        else ClearSelectionPanel();
        ShowUpdateBar();
        if (_cts is null) SetStatus("", Loc.T("Main.Ready"));
    }

    private void SaveThemeSetting(string mode)
    {
        try
        {
            Directory.CreateDirectory(SettingsDir);
            File.WriteAllText(Path.Combine(SettingsDir, "theme.txt"), mode);
        }
        catch (IOException) { /* Einstellung ist Bequemlichkeit */ }
        catch (UnauthorizedAccessException) { }
    }

    private void ApplyTheme(string mode)
    {
        _theme = mode is "Light" or "Dark" ? mode : "System";
        Application.Current.ThemeMode = _theme switch
        {
            "Light" => ThemeMode.Light,
            "Dark" => ThemeMode.Dark,
            _ => ThemeMode.System,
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

    private WslMonitorWindow? _wslMonitor;

    /// <summary>WSL-Monitor: nicht modal, damit man nebenher weiterarbeiten kann; hoechstens einmal offen.</summary>
    private void Wsl_Click(object sender, RoutedEventArgs e) => OpenWslMonitor();

    public void OpenWslMonitor()
    {
        if (_wslMonitor is { } open) { open.Activate(); return; }
        _wslMonitor = new WslMonitorWindow { Owner = this };
        _wslMonitor.Closed += (_, _) => _wslMonitor = null;
        _wslMonitor.Show();
    }

    private MemoryWindow? _memory;

    /// <summary>Arbeitsspeicher: ebenfalls nicht modal und hoechstens einmal offen.</summary>
    private void Memory_Click(object sender, RoutedEventArgs e)
    {
        if (_memory is { } open) { open.Activate(); return; }
        _memory = new MemoryWindow { Owner = this };
        _memory.Closed += (_, _) => _memory = null;
        _memory.Show();
    }

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private void OpenCleanup()
    {
        string? scanAfter = null;
        var w = new CleanupWindow(path => scanAfter = path) { Owner = this };
        w.ShowDialog();

        if (w.FreedBytes > 0)
        {
            SetStatus("", Loc.F("Main.CleanedUp", Fmt.Size(w.FreedBytes)));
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

    /// <summary>
    /// Startgroesse an den Arbeitsbereich des Bildschirms anpassen: hoechstens 92 % Breite und
    /// 90 % Hoehe, damit das Fenster auch bei 1366x768 oder 125 %+ Skalierung ganz sichtbar ist.
    /// </summary>
    private void FitToWorkArea()
    {
        var area = SystemParameters.WorkArea;
        Width = Math.Max(MinWidth, Math.Min(Width, Math.Floor(area.Width * 0.92)));
        Height = Math.Max(MinHeight, Math.Min(Height, Math.Floor(area.Height * 0.90)));
    }

    /// <summary>Laufwerkswahl in der Titelleiste schrumpft mit, damit rechts die Fensterknoepfe Platz behalten.</summary>
    private void FitDriveBox()
    {
        // Links App-Name, rechts zwei Symbole und drei Fensterknoepfe: je Seite rund 240 px
        DriveBox.Width = Math.Clamp(ActualWidth - 480, 240, 440);
    }

    /// <summary>Beschriftung (zweiter TextBlock) der Befehlsknoepfe; der erste ist das Symbol.</summary>
    private IEnumerable<(Button Button, TextBlock Glyph, TextBlock Label)> CommandLabels() =>
        CommandPanel.Children.OfType<Button>()
            .Select(b => b.Content as StackPanel)
            .Where(sp => sp is { Children.Count: 2 } && sp.Children[0] is TextBlock && sp.Children[1] is TextBlock)
            .Select(sp => ((Button)sp!.Parent, (TextBlock)sp.Children[0], (TextBlock)sp.Children[1]));

    /// <summary>Knoepfe ohne eigenen Tooltip zeigen ihre Beschriftung als Tooltip - noetig, wenn nur das Symbol steht.</summary>
    private void PrepareCompactCommands()
    {
        foreach (var (button, _, label) in CommandLabels())
            if (button.ToolTip is null && BindingOperations.GetBindingBase(button, ToolTipProperty) is null)
                button.SetBinding(ToolTipProperty, new Binding(nameof(TextBlock.Text)) { Source = label });
    }

    /// <summary>
    /// Passt die Befehlsleiste nicht in die Breite, zeigen die Knoepfe nur ihr Symbol und
    /// "Anteil nach" entfaellt. Gemessen wird immer die volle Form, damit nichts hin- und herspringt.
    /// </summary>
    private void FitCommandBar()
    {
        SetCompact(false);
        var inf = new Size(double.PositiveInfinity, double.PositiveInfinity);
        CommandPanel.Measure(inf);
        MetricPanel.Measure(inf);
        var needed = CommandPanel.DesiredSize.Width + MetricPanel.DesiredSize.Width + 24 + 16;
        SetCompact(needed > ActualWidth);
    }

    private void SetCompact(bool compact)
    {
        ShareByLabel.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        foreach (var (_, glyph, label) in CommandLabels())
        {
            label.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
            glyph.Margin = compact ? new Thickness(0) : new Thickness(0, 0, 8, 0);
        }
    }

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
                    Loc.F("Main.FreeOf", Fmt.Size(d.AvailableFreeSpace), Fmt.Size(d.TotalSize)),
                    d.TotalSize == 0 ? 0 : (double)used / d.TotalSize,
                    ShellIcons.ForPath(d.RootDirectory.FullName)));
            }
            catch (IOException) { /* Laufwerk verschwunden */ }
        }
        return items;
    }

    private static string DriveTypeName(DriveType t) => t switch
    {
        DriveType.Fixed => Loc.T("Drive.Fixed"),
        DriveType.Removable => Loc.T("Drive.Removable"),
        DriveType.Network => Loc.T("Drive.Network"),
        DriveType.CDRom => Loc.T("Drive.CdRom"),
        _ => Loc.T("Drive.Other"),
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
        var dlg = new OpenFolderDialog { Title = Loc.T("Main.PickFolderTitle") };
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
            SetStatus("\uE73E", Summary(scanner, Loc.T("Main.Done")));
        }
        catch (OperationCanceledException) { SetStatus("\uE711", Loc.T("Main.Canceled")); }
        catch (Exception ex) { SetStatus("\uE783", Loc.F("Main.Error", ex.Message)); }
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
        await RescanNode(vm.Node, Loc.T("Main.Rescanned"));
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
            SetStatus("\uE73E", Summary(scanner, statusPrefix + " " + path));
        }
        catch (OperationCanceledException) { SetStatus("\uE711", Loc.T("Main.Canceled")); }
        catch (Exception ex) { SetStatus("\uE783", Loc.F("Main.Error", ex.Message)); }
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
            ThemedDialog.Show(this, Loc.T("Del.NotDeletableTitle"), Loc.T("Del.NotDeletableRoot"));
            return;
        }
        if (Deleter.Refusal(path) is { } why)
        {
            ThemedDialog.Show(this, Loc.T("Del.ImpossibleTitle"), why, path, DialogTone.Warning);
            return;
        }

        var what = node.IsDirectory
            ? Loc.F("Del.WhatFolder", Fmt.Count(node.FileCount), Fmt.Count(node.FolderCount), Fmt.Size(node.Size))
            : Loc.F("Del.WhatFile", Fmt.Size(node.Size));
        if (node.IsLink) what = Loc.T("Del.WhatLink");
        var message = what + " " + Loc.T(permanent ? "Del.NoUndo" : "Del.Restorable");
        if (Deleter.IsSystemArea(path))
            message += "\n\n" + Loc.T("Del.SystemWarning");

        var title = Loc.F(permanent ? "Del.TitlePermanent" : "Del.TitleRecycle", node.Name);
        var tone = permanent ? DialogTone.Danger : Deleter.IsSystemArea(path) ? DialogTone.Warning : DialogTone.Question;
        if (!ThemedDialog.Confirm(this, title, message, path, Loc.T(permanent ? "Del.ButtonPermanent" : "Del.ButtonRecycle"), null, tone))
            return;

        var expanded = CollectExpanded();
        string? error = null;
        long skipped = 0;
        if (permanent)
        {
            SetStatus("", Loc.F("Del.Deleting", path));
            var progress = new DeleteProgress { Stage = node.Name };
            try
            {
                var r = ProgressDialog.Run(this, Loc.T("Del.ProgressTitle"), node.Size, progress,
                    ct => Deleter.DeletePermanently(path, ct, progress),
                    canceledResult: new Deleter.Result(progress.Bytes, progress.Files, progress.SkippedFiles, Deleter.CanceledMarker));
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
            if (aborted) error = Deleter.CanceledMarker;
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
            SetStatus("", Loc.F(permanent ? "Del.Deleted" : "Del.Recycled", path, Fmt.Size(node.Size)));
        }
        else if (node.IsDirectory)
        {
            // Teilweise geloescht (gesperrte Dateien) - den Rest neu einlesen
            await RescanNode(node, Loc.T("Del.PartialRescanned"));
            SetStatus("", Loc.F("Del.Partial", Fmt.Count(skipped), ErrorText(error) ?? path));
        }
        else
        {
            SetStatus("", Loc.F("Del.NotDeleted", ErrorText(error) ?? path));
        }
    }

    /// <summary>"abgebrochen" ist eine interne Markierung, kein Anzeigetext.</summary>
    private static string? ErrorText(string? error) => error == Deleter.CanceledMarker ? Loc.T("Common.Canceled") : error;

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
        SetStatus("\uE895", Loc.F("Main.Scanning", Fmt.Count(_scanner.Files), Fmt.Count(_scanner.Folders),
                            Fmt.Size(_scanner.Bytes), $"{_watch.Elapsed:mm\\:ss}", _scanner.Current));
    }

    private string Summary(Scanner s, string prefix)
    {
        var denied = s.Denied > 0 ? " · " + Loc.F("Main.Denied", Fmt.Count(s.Denied)) : "";
        return Loc.F("Main.Summary", prefix, Fmt.Count(s.Files), Fmt.Count(s.Folders), Fmt.Size(s.Bytes),
               Fmt.Size(s.AllocatedBytes), _watch.Elapsed.TotalSeconds.ToString("N1", Loc.Instance.Culture)) + denied;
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
            DriveText.Text = Loc.F("Main.DriveUsage", d.Name.TrimEnd('\\'), Fmt.Size(used), Fmt.Size(d.AvailableFreeSpace), Fmt.Size(d.TotalSize));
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
            ? Loc.F("Sel.FolderInfo", Fmt.Size(node.Size), Fmt.Size(node.Allocated), Fmt.Count(node.FileCount), Fmt.Count(node.FolderCount))
            : Loc.F("Sel.FileInfo", Fmt.Size(node.Size), Fmt.Size(node.Allocated), Fmt.Date(node.Modified));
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
            f.Parent?.FullPath ?? "", Fmt.Date(f.Modified), f.FullPath, f)).ToList();
        ExtList.ItemsSource = exts.Select(x => new ExtensionRow(
            ShellIcons.ForFile("x" + (x.Extension == "(ohne)" ? "" : x.Extension)), x.Extension == "(ohne)" ? Loc.T("Ext.None") : x.Extension, ShellIcons.TypeNameOf(x.Extension),
            Fmt.Size(x.Size), Fmt.Size(x.Allocated), Fmt.Count(x.Count), Fmt.Percent(x.Share),
            x.Share * NodeViewModel.BarWidth, metric == Metric.Allocated)).ToList();
    }

    private void ClearSelectionPanel()
    {
        SelIcon.Source = null;
        SelName.Text = Loc.T("Sel.None");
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
