using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DiskTree;

/// <summary>
/// Zeigt den Fortschritt einer Loeschung, waehrend sie im Hintergrund laeuft. Der Balken
/// folgt den freigegebenen Bytes gegen die vorher gemessene Menge; ist die unbekannt,
/// laeuft er unbestimmt. Schliessen geht erst, wenn die Arbeit zu Ende oder abgebrochen ist.
/// </summary>
public partial class ProgressDialog : Window
{
    private readonly DeleteProgress _progress;
    private readonly long _totalBytes;
    private readonly CancellationTokenSource _cts = new();
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private bool _done;
    private bool _simple;

    private ProgressDialog(string title, long totalBytes, DeleteProgress progress)
    {
        InitializeComponent();
        Title = title;
        TitleText.Text = title;
        _progress = progress;
        _totalBytes = totalBytes;
        Bar.IsIndeterminate = totalBytes <= 0;
        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(120), DispatcherPriority.Normal, (_, _) => Refresh(), Dispatcher);
        Closing += (_, e) => { if (!_done) { e.Cancel = true; Cancel(); } };
        Loaded += (_, _) =>
        {
            // Der Besen wackelt, solange gearbeitet wird - sichtbar, dass sich etwas tut
            Wiggle.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty,
                new DoubleAnimation(-12, 12, TimeSpan.FromMilliseconds(420)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                                                                              EasingFunction = new SineEase() });
        };
        Refresh();
    }

    private void Refresh()
    {
        var bytes = _progress.Bytes;
        StageText.Text = _progress.Stage;
        if (_simple)
        {
            CurrentText.Text = _progress.Current;
            ElapsedText.Text = $"{_watch.Elapsed:mm\\:ss}";
            return;
        }
        AmountText.Text = _totalBytes > 0 ? Loc.F("Progress.FreedOf", Fmt.Size(bytes), Fmt.Size(_totalBytes)) : Loc.F("Progress.Freed", Fmt.Size(bytes));
        if (_totalBytes > 0)
        {
            var share = Math.Min(1, (double)bytes / _totalBytes);
            Bar.Value = share;
            PercentText.Text = Fmt.Percent(share);
        }
        var skipped = _progress.SkippedFiles;
        CountText.Text = Loc.F("Progress.FilesDeleted", Fmt.Count(_progress.Files)) + (skipped > 0 ? " · " + Loc.F("Progress.InUse", Fmt.Count(skipped)) : "");
        CurrentText.Text = _progress.Current;
        ElapsedText.Text = $"{_watch.Elapsed:mm\\:ss}" + (_cts.IsCancellationRequested ? " · " + Loc.T("Progress.Canceling") : "");
    }

    private void Cancel()
    {
        if (_cts.IsCancellationRequested) return;
        _cts.Cancel();
        CancelButton.IsEnabled = false;
        CancelButton.Content = Loc.T("Progress.CancelingButton");
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Cancel();

    private void Drag(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    /// <summary>
    /// Fuer Vorgaenge ohne Zaehler, die sich nicht sicher abbrechen lassen (WSL anhalten, komprimieren):
    /// unbestimmter Balken, Arbeitsschritt, verstrichene Zeit, kein Abbrechen.
    /// </summary>
    public static T RunSimple<T>(Window owner, string title, string stage, string detail, Func<T> work)
    {
        var progress = new DeleteProgress { Stage = stage, Current = detail };
        var dlg = new ProgressDialog(title, 0, progress) { Owner = owner, _simple = true };
        dlg.AmountText.Visibility = dlg.PercentText.Visibility = dlg.CountText.Visibility = Visibility.Collapsed;
        dlg.CancelButton.Visibility = Visibility.Collapsed;
        dlg.Refresh();
        T result = default!;
        Exception? error = null;
        dlg.Loaded += async (_, _) =>
        {
            dlg._timer.Start();
            try { result = await Task.Run(work); }
            catch (Exception ex) { error = ex; }
            finally
            {
                dlg._done = true;
                dlg._timer.Stop();
                dlg.Close();
            }
        };
        dlg.ShowDialog();
        if (error is not null) throw new InvalidOperationException(error.Message, error);
        return result;
    }

    /// <summary>
    /// Fuehrt <paramref name="work"/> im Hintergrund aus und zeigt dabei den Dialog.
    /// Kehrt erst zurueck, wenn die Arbeit fertig oder abgebrochen ist.
    /// </summary>
    public static T Run<T>(Window owner, string title, long totalBytes, DeleteProgress progress,
                           Func<CancellationToken, T> work, T canceledResult)
    {
        var dlg = new ProgressDialog(title, totalBytes, progress) { Owner = owner };
        var result = canceledResult;
        Exception? error = null;
        dlg.Loaded += async (_, _) =>
        {
            try { result = await Task.Run(() => work(dlg._cts.Token)); }
            catch (OperationCanceledException) { }
            catch (Exception ex) { error = ex; }
            finally
            {
                dlg._done = true;
                dlg._timer.Stop();
                dlg.Close();
            }
        };
        dlg.ShowDialog();
        if (error is not null) throw new InvalidOperationException(error.Message, error);
        return result;
    }
}
