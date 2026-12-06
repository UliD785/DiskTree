using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DiskTree;

/// <summary>Holt die Symbole und Typnamen, die auch der Explorer zeigt - je Endung zwischengespeichert.</summary>
public static class ShellIcons
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ShFileInfo
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string szTypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfo(string path, uint attributes, ref ShFileInfo info, uint size, uint flags);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);

    private const uint Icon = 0x100, LargeIcon = 0x0, TypeName = 0x400, UseFileAttributes = 0x10;
    private const uint AttrDirectory = 0x10, AttrNormal = 0x80;

    private static readonly Dictionary<string, ImageSource?> IconCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> TypeCache = new(StringComparer.OrdinalIgnoreCase);

    // Grosses Symbol (32 px), angezeigt in 16-20 DIP - bleibt auf hochaufloesenden Bildschirmen scharf.
    public static ImageSource? Folder => Get("<folder>", "folder", AttrDirectory, Icon | LargeIcon | UseFileAttributes);

    public static ImageSource? ForFile(string name)
    {
        var ext = Path.GetExtension(name);
        return Get(ext.Length == 0 ? "<none>" : ext, "x" + ext, AttrNormal, Icon | LargeIcon | UseFileAttributes);
    }

    /// <summary>Echtes Symbol eines vorhandenen Pfads, z. B. eines Laufwerks.</summary>
    public static ImageSource? ForPath(string path) => Get("path:" + path, path, 0, Icon | LargeIcon);

    public static string TypeNameOf(string extension)
    {
        if (TypeCache.TryGetValue(extension, out var t)) return t;
        var info = new ShFileInfo();
        SHGetFileInfo("x" + (extension == "(ohne)" ? "" : extension), AttrNormal, ref info, (uint)Marshal.SizeOf<ShFileInfo>(), TypeName | UseFileAttributes);
        t = string.IsNullOrWhiteSpace(info.szTypeName) ? Loc.T("Ext.File") : info.szTypeName;
        TypeCache[extension] = t;
        return t;
    }

    private static ImageSource? Get(string key, string path, uint attributes, uint flags)
    {
        if (IconCache.TryGetValue(key, out var cached)) return cached;
        ImageSource? image = null;
        var info = new ShFileInfo();
        if (SHGetFileInfo(path, attributes, ref info, (uint)Marshal.SizeOf<ShFileInfo>(), flags) != IntPtr.Zero && info.hIcon != IntPtr.Zero)
        {
            try
            {
                var bmp = Imaging.CreateBitmapSourceFromHIcon(info.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                bmp.Freeze();
                image = bmp;
            }
            finally { DestroyIcon(info.hIcon); }
        }
        IconCache[key] = image;
        return image;
    }
}
