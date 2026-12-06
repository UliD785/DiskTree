using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;

namespace DiskTree;

/// <summary>
/// Eigene Fensterknoepfe (Minimieren, Maximieren, Schliessen) im Stil von Windows 11, fuer Fenster
/// mit eigener Titelleiste wie in Outlook (neu). Die Knoepfe von Windows werden ausgeblendet; der
/// Maximieren-Knopf meldet sich bei Windows als solcher, damit die Snap-Layouts beim Darueberfahren
/// erscheinen. Ausserdem gleicht das Steuerelement den Rand beim Maximieren aus.
/// </summary>
public sealed class CaptionButtons : StackPanel
{
    private const int WM_NCHITTEST = 0x0084, WM_NCLBUTTONDOWN = 0x00A1, WM_NCLBUTTONUP = 0x00A2,
                      WM_NCMOUSELEAVE = 0x02A2, WM_NCMOUSEMOVE = 0x00A0, HTMAXBUTTON = 9, GWL_STYLE = -16;
    private const long WS_SYSMENU = 0x00080000;

    private readonly Button _min, _max, _close;
    private Window? _window;
    private bool _maxPressed;

    /// <summary>Hoehe der Titelleiste; die Knoepfe fuellen sie ganz.</summary>
    public static readonly DependencyProperty ButtonHeightProperty =
        DependencyProperty.Register(nameof(ButtonHeight), typeof(double), typeof(CaptionButtons), new PropertyMetadata(40.0, (d, _) => ((CaptionButtons)d).Resize()));
    public double ButtonHeight { get => (double)GetValue(ButtonHeightProperty); set => SetValue(ButtonHeightProperty, value); }

    /// <summary>Nur Schliessen (fuer feste Fenster wie "Info").</summary>
    public bool CloseOnly { get; set; }

    public CaptionButtons()
    {
        Orientation = Orientation.Horizontal;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Top;
        WindowChrome.SetIsHitTestVisibleInChrome(this, true);

        _min = Make("", Loc.T("Caption.Minimize"), false, (_, _) => SystemCommands.MinimizeWindow(_window!));
        _max = Make("", Loc.T("Caption.Maximize"), false, (_, _) => ToggleMax());
        _close = Make("", Loc.T("Caption.Close"), true, (_, _) => SystemCommands.CloseWindow(_window!));
        Children.Add(_min);
        Children.Add(_max);
        Children.Add(_close);
        Loaded += OnLoaded;
    }

    private Button Make(string glyph, string tip, bool danger, RoutedEventHandler click)
    {
        var b = new Button
        {
            Content = new TextBlock { Text = glyph, FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 10 },
            ToolTip = tip, Width = 46, Height = ButtonHeight, Focusable = false, IsTabStop = false,
            Template = ButtonTemplate(danger),
        };
        b.SetResourceReference(Control.ForegroundProperty, "TextFillColorPrimaryBrush");
        b.Click += click;
        WindowChrome.SetIsHitTestVisibleInChrome(b, true);
        return b;
    }

    // Flaches Rechteck ohne Rahmen; beim Darueberfahren leicht hinterlegt, Schliessen rot
    private static ControlTemplate ButtonTemplate(bool danger)
    {
        var t = new ControlTemplate(typeof(Button));
        var border = new FrameworkElementFactory(typeof(Border)) { Name = "Bd" };
        border.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
        content.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
        border.AppendChild(content);
        t.VisualTree = border;

        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
        if (danger)
        {
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xC4, 0x2B, 0x1C)), "Bd"));
            hover.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xC8, 0x40, 0x31)), "Bd"));
            pressed.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
        }
        else
        {
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SubtleFillColorSecondaryBrush"), "Bd"));
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SubtleFillColorTertiaryBrush"), "Bd"));
        }
        t.Triggers.Add(hover);
        t.Triggers.Add(pressed);
        var active = new Trigger { Property = TagProperty, Value = "hot" };
        active.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SubtleFillColorSecondaryBrush"), "Bd"));
        t.Triggers.Add(active);
        return t;
    }

    private void Resize()
    {
        foreach (var b in Children.OfType<Button>()) b.Height = ButtonHeight;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_window is not null) return;
        _window = Window.GetWindow(this);
        if (_window is null) return;

        var resizable = _window.ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;
        if (CloseOnly || !resizable) { _max.Visibility = Visibility.Collapsed; }
        if (CloseOnly || _window.ResizeMode == ResizeMode.NoResize) { _min.Visibility = Visibility.Collapsed; }

        _window.StateChanged += (_, _) => UpdateState();
        UpdateState();

        var hwnd = new WindowInteropHelper(_window).Handle;
        // Windows zeichnet seine Knoepfe sonst unter unsere; ohne Systemmenue bleiben sie weg
        var style = GetWindowLongPtr(hwnd, GWL_STYLE).ToInt64();
        SetWindowLongPtr(hwnd, GWL_STYLE, new IntPtr(style & ~WS_SYSMENU));
        HwndSource.FromHwnd(hwnd)?.AddHook(Hook);
    }

    private void UpdateState()
    {
        var maximized = _window!.WindowState == WindowState.Maximized;
        ((TextBlock)_max.Content).Text = maximized ? "" : "";
        _max.ToolTip = Loc.T(maximized ? "Caption.Restore" : "Caption.Maximize");
        // Maximiert ragt das Fenster um den Rahmen ueber den Bildschirm hinaus
        if (_window.Content is FrameworkElement root)
            root.Margin = maximized ? new Thickness(7) : new Thickness(0);
    }

    private void ToggleMax()
    {
        if (_window!.WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(_window);
        else SystemCommands.MaximizeWindow(_window);
    }

    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (_max.Visibility != Visibility.Visible || !_max.IsVisible) return IntPtr.Zero;
        switch (msg)
        {
            case WM_NCHITTEST:
                if (OverMax(lParam))
                {
                    _max.Tag = "hot";
                    handled = true;
                    return new IntPtr(HTMAXBUTTON);
                }
                _max.Tag = null;
                break;
            case WM_NCLBUTTONDOWN when wParam.ToInt32() == HTMAXBUTTON:
                _maxPressed = true;
                handled = true;
                break;
            case WM_NCLBUTTONUP when wParam.ToInt32() == HTMAXBUTTON:
                if (_maxPressed) ToggleMax();
                _maxPressed = false;
                handled = true;
                break;
            case WM_NCMOUSELEAVE:
            case WM_NCMOUSEMOVE when wParam.ToInt32() != HTMAXBUTTON:
                _max.Tag = null;
                _maxPressed = false;
                break;
        }
        return IntPtr.Zero;
    }

    private bool OverMax(IntPtr lParam)
    {
        var x = (short)(lParam.ToInt64() & 0xFFFF);
        var y = (short)((lParam.ToInt64() >> 16) & 0xFFFF);
        try
        {
            var p = _max.PointFromScreen(new Point(x, y));
            return p.X >= 0 && p.Y >= 0 && p.X < _max.ActualWidth && p.Y < _max.ActualHeight;
        }
        catch (InvalidOperationException) { return false; }
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
}
