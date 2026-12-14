using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace DiskTree;

public enum DialogTone { Info, Question, Warning, Danger, Success }

/// <summary>Eigener Dialog im Stil der App - ersetzt die MessageBox von Windows.</summary>
public partial class ThemedDialog : Window
{
    private bool _confirmed;

    private ThemedDialog(string title, string message, string? detail, string primary, string? secondary, DialogTone tone)
    {
        InitializeComponent();
        Title = title;
        TitleText.Text = title;
        MessageText.Text = message;
        MessageText.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible;
        DetailText.Text = detail ?? "";
        DetailBox.Visibility = string.IsNullOrEmpty(detail) ? Visibility.Collapsed : Visibility.Visible;

        PrimaryButton.Content = primary;
        if (secondary is null) SecondaryButton.Visibility = Visibility.Collapsed;
        else SecondaryButton.Content = secondary;

        var (glyph, brushKey) = tone switch
        {
            DialogTone.Question => ("", "AccentFillColorDefaultBrush"),
            DialogTone.Warning => ("", "SystemFillColorCautionBrush"),
            DialogTone.Danger => ("", "SystemFillColorCriticalBrush"),
            DialogTone.Success => ("", "SystemFillColorSuccessBrush"),
            _ => ("", "AccentFillColorDefaultBrush"),
        };
        IconGlyph.Text = glyph;
        IconGlyph.SetResourceReference(TextBlock.ForegroundProperty, brushKey);
        IconBack.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, brushKey);

        // Gefaehrliches nie per Eingabetaste bestaetigen
        if (tone == DialogTone.Danger)
        {
            PrimaryButton.Style = (Style)FindResource("DangerButtonStyle");
            SecondaryButton.IsDefault = true;
        }
        else
        {
            PrimaryButton.SetResourceReference(StyleProperty, "AccentButtonStyle");
            PrimaryButton.IsDefault = true;
        }

        Loaded += (_, _) =>
        {
            if (secondary is not null && tone == DialogTone.Danger) SecondaryButton.Focus();
            else PrimaryButton.Focus();
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var t = TimeSpan.FromMilliseconds(160);
            Card.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, t) { EasingFunction = ease });
            Zoom.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.96, 1, t) { EasingFunction = ease });
            Zoom.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.96, 1, t) { EasingFunction = ease });
        };
    }

    private void Primary_Click(object sender, RoutedEventArgs e) { _confirmed = true; Close(); }
    private void Secondary_Click(object sender, RoutedEventArgs e) { _confirmed = false; Close(); }

    private void Drag(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    /// <summary>Frage mit zwei Knoepfen. true, wenn bestaetigt.</summary>
    public static bool Confirm(Window owner, string title, string message, string? detail, string confirm,
                               string? cancel = null, DialogTone tone = DialogTone.Question, string? glyph = null)
    {
        var d = new ThemedDialog(title, message, detail, confirm, cancel ?? Loc.T("Common.Cancel"), tone) { Owner = owner };
        // Eigenes Symbol, wenn das des Tons irrefuehrt (Danger zeigt sonst einen Papierkorb)
        if (glyph is not null) d.IconGlyph.Text = glyph;
        d.ShowDialog();
        return d._confirmed;
    }

    /// <summary>Hinweis mit einem Knopf.</summary>
    public static void Show(Window owner, string title, string message, string? detail = null, DialogTone tone = DialogTone.Info)
    {
        var d = new ThemedDialog(title, message, detail, Loc.T("Common.Ok"), null, tone) { Owner = owner };
        d.ShowDialog();
    }
}
