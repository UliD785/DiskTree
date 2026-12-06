using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Das Symbol: blaue Kachel mit einem kleinen Baum aus drei Balken -
// oben der volle Ordner, darunter zwei eingerueckte, kuerzere Eintraege.
// Gezeichnet wird in einem 256er-Raster und fuer jede Groesse neu gerastert.
internal static class Program
{
    private static readonly int[] Sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];

    [STAThread]
    private static int Main(string[] args)
    {
        var outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);

        // 256 als PNG, alles darunter als BMP: aeltere Leser (GDI+, .NET Framework)
        // kennen PNG nur im 256er-Eintrag und zeigen sonst Rauschen.
        var images = Sizes.Select(s => (size: s, data: s >= 256 ? Png(Render(s)) : Dib(Render(s)))).ToList();
        WriteIco(Path.Combine(outDir, "DiskTree.ico"), images);
        File.WriteAllBytes(Path.Combine(outDir, "DiskTree.png"), images.Single(i => i.size == 256).data);
        // Logo im Setup-Fenster (bundle/Bundle.wxs)
        File.WriteAllBytes(Path.Combine(outDir, "DiskTree-64.png"), Png(Render(64)));
        Console.WriteLine($"Geschrieben: {Path.GetFullPath(outDir)} (DiskTree.ico mit {images.Count} Groessen, DiskTree.png)");
        return 0;
    }

    private static BitmapSource Render(int size)
    {
        var v = new DrawingVisual();
        using (var dc = v.RenderOpen())
        {
            dc.PushTransform(new ScaleTransform(size / 256.0, size / 256.0));
            var small = size <= 24;

            // Kachel mit Verlauf
            var tile = new LinearGradientBrush(Color.FromRgb(0x3A, 0x8D, 0xFF), Color.FromRgb(0x1B, 0x4F, 0xD8), 45);
            var inset = small ? 4.0 : 12.0;
            dc.DrawRoundedRectangle(tile, null, new Rect(inset, inset, 256 - 2 * inset, 256 - 2 * inset), 52, 52);

            var white = Brushes.White;
            var soft = new SolidColorBrush(Color.FromArgb(0xE0, 0xFF, 0xFF, 0xFF));
            var softer = new SolidColorBrush(Color.FromArgb(0xC0, 0xFF, 0xFF, 0xFF));

            if (small)
            {
                // In 16 px tragen keine duennen Linien - nur drei kraeftige Balken.
                Bar(dc, white, 44, 52, 212, 44);
                Bar(dc, soft, 92, 112, 172, 44);
                Bar(dc, softer, 92, 172, 132, 44);
            }
            else
            {
                Bar(dc, white, 56, 60, 200, 34);
                // Verbindungslinien des Baums
                var line = new Pen(soft, 12) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
                var g = new StreamGeometry();
                using (var c = g.Open())
                {
                    c.BeginFigure(new Point(78, 100), false, false);
                    c.LineTo(new Point(78, 190), true, true);
                    c.LineTo(new Point(100, 190), true, true);
                    c.BeginFigure(new Point(78, 137), false, false);
                    c.LineTo(new Point(100, 137), true, true);
                }
                dc.DrawGeometry(null, line, g);
                Bar(dc, soft, 112, 120, 172, 34);
                Bar(dc, softer, 112, 173, 158, 34);
            }
            dc.Pop();
        }
        var bmp = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bmp.Render(v);
        return bmp;
    }

    private static void Bar(DrawingContext dc, Brush b, double x, double y, double right, double h) =>
        dc.DrawRoundedRectangle(b, null, new Rect(x, y, right - x, h), h / 3.5, h / 3.5);

    private static byte[] Png(BitmapSource src)
    {
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(src));
        using var ms = new MemoryStream();
        enc.Save(ms);
        return ms.ToArray();
    }

    // Ein ICO-Eintrag im BMP-Format: BITMAPINFOHEADER mit doppelter Hoehe, 32-Bit-BGRA
    // von unten nach oben, danach die (hier leere) 1-Bit-Maske.
    private static byte[] Dib(BitmapSource src)
    {
        var bgra = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0);   // nicht vormultipliziert
        int w = bgra.PixelWidth, h = bgra.PixelHeight, stride = w * 4;
        var pixels = new byte[stride * h];
        bgra.CopyPixels(pixels, stride, 0);
        var maskStride = (w + 31) / 32 * 4;

        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        bw.Write(40); bw.Write(w); bw.Write(h * 2);
        bw.Write((short)1); bw.Write((short)32);
        bw.Write(0); bw.Write(stride * h + maskStride * h);
        bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);
        for (var y = h - 1; y >= 0; y--) bw.Write(pixels, y * stride, stride);
        bw.Write(new byte[maskStride * h]);
        bw.Flush();
        return ms.ToArray();
    }

    // ICO-Datei: Kopf, Verzeichnis, dann die Bilddaten.
    private static void WriteIco(string file, List<(int size, byte[] png)> images)
    {
        using var w = new BinaryWriter(File.Create(file));
        w.Write((short)0); w.Write((short)1); w.Write((short)images.Count);
        var offset = 6 + 16 * images.Count;
        foreach (var (size, png) in images)
        {
            w.Write((byte)(size >= 256 ? 0 : size));
            w.Write((byte)(size >= 256 ? 0 : size));
            w.Write((byte)0); w.Write((byte)0);
            w.Write((short)1); w.Write((short)32);
            w.Write(png.Length); w.Write(offset);
            offset += png.Length;
        }
        foreach (var (_, png) in images) w.Write(png);
    }
}
