using System.Windows;
using System.Windows.Media;

namespace DiskTree;

/// <summary>
/// Schlanker Verlaufsgraph: eine oder zwei Linien, rechts der neueste Wert. Die erste Linie ist
/// darunter gefuellt. Maximum 0 heisst: automatisch nach dem groessten Wert.
/// </summary>
public sealed class SparkGraph : FrameworkElement
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(IReadOnlyList<double>), typeof(SparkGraph), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty Values2Property = DependencyProperty.Register(
        nameof(Values2), typeof(IReadOnlyList<double>), typeof(SparkGraph), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(SparkGraph), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty CapacityProperty = DependencyProperty.Register(
        nameof(Capacity), typeof(int), typeof(SparkGraph), new FrameworkPropertyMetadata(60, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke), typeof(Brush), typeof(SparkGraph), new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty Stroke2Property = DependencyProperty.Register(
        nameof(Stroke2), typeof(Brush), typeof(SparkGraph), new FrameworkPropertyMetadata(Brushes.Orange, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty GridBrushProperty = DependencyProperty.Register(
        nameof(GridBrush), typeof(Brush), typeof(SparkGraph), new FrameworkPropertyMetadata(Brushes.LightGray, FrameworkPropertyMetadataOptions.AffectsRender));

    public IReadOnlyList<double>? Values { get => (IReadOnlyList<double>?)GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    public IReadOnlyList<double>? Values2 { get => (IReadOnlyList<double>?)GetValue(Values2Property); set => SetValue(Values2Property, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public int Capacity { get => (int)GetValue(CapacityProperty); set => SetValue(CapacityProperty, value); }
    public Brush Stroke { get => (Brush)GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
    public Brush Stroke2 { get => (Brush)GetValue(Stroke2Property); set => SetValue(Stroke2Property, value); }
    public Brush GridBrush { get => (Brush)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }

    protected override void OnRender(DrawingContext dc)
    {
        var w = ActualWidth; var h = ActualHeight;
        if (w < 4 || h < 4) return;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

        // Hilfslinien bei 0, 25, 50, 75, 100 %
        var grid = new Pen(Solid(GridBrush, 1), 1); grid.Freeze();
        for (int i = 0; i <= 4; i++)
        {
            var y = Math.Round(h * i / 4) + (i == 4 ? -0.5 : 0.5);
            dc.DrawLine(grid, new Point(0, y), new Point(w, y));
        }

        var max = Maximum;
        if (max <= 0)
        {
            max = Math.Max(Values?.DefaultIfEmpty(0).Max() ?? 0, Values2?.DefaultIfEmpty(0).Max() ?? 0);
            if (max <= 0) max = 1;
            max *= 1.15;
        }
        DrawSeries(dc, Values, Stroke, max, w, h, fill: true);
        DrawSeries(dc, Values2, Stroke2, max, w, h, fill: false);
    }

    private void DrawSeries(DrawingContext dc, IReadOnlyList<double>? values, Brush brush, double max, double w, double h, bool fill)
    {
        if (values is null || values.Count < 2) return;
        var step = w / Math.Max(1, Capacity - 1);
        var x0 = w - step * (values.Count - 1);
        Point P(int i) => new(x0 + i * step, h - 1 - Math.Clamp(values[i] / max, 0, 1) * (h - 2));

        if (fill)
        {
            var area = new StreamGeometry();
            using (var g = area.Open())
            {
                g.BeginFigure(new Point(x0, h), true, true);
                for (int i = 0; i < values.Count; i++) g.LineTo(P(i), false, false);
                g.LineTo(new Point(w, h), false, false);
            }
            area.Freeze();
            dc.DrawGeometry(Solid(brush, 0.18), null, area);
        }

        var line = new StreamGeometry();
        using (var g = line.Open())
        {
            g.BeginFigure(P(0), false, false);
            for (int i = 1; i < values.Count; i++) g.LineTo(P(i), true, true);
        }
        line.Freeze();
        var pen = new Pen(Solid(brush, 1), 1.5) { LineJoin = PenLineJoin.Round };
        pen.Freeze();
        dc.DrawGeometry(null, pen, line);
    }

    /// <summary>
    /// Eingefrorene Kopie als Volltonpinsel. Die Fluent-Pinsel des Themes lassen sich nicht einfrieren
    /// (Clone().Freeze() wirft), daher nur die Farbe uebernehmen.
    /// </summary>
    private static Brush Solid(Brush b, double opacity)
    {
        var color = b is SolidColorBrush sc ? sc.Color : Colors.Gray;
        var r = new SolidColorBrush(color) { Opacity = opacity * b.Opacity };
        r.Freeze();
        return r;
    }
}