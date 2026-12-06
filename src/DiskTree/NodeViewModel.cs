using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace DiskTree;

public static class Fmt
{
    private static CultureInfo C => Loc.Instance.Culture;
    // Einheiten je Sprache: Franzoesisch schreibt o/Ko/Mo/Go wie der Explorer
    private static string[] Units => Loc.T("Fmt.Units").Split('|');

    public static string Size(long bytes)
    {
        double v = bytes;
        int u = 0;
        while (v >= 1024 && u < 5) { v /= 1024; u++; }
        var units = Units;
        return u == 0 ? $"{bytes.ToString("N0", C)} {units[0]}" : $"{v.ToString(v < 10 ? "N2" : v < 100 ? "N1" : "N0", C)} {units[Math.Min(u, units.Length - 1)]}";
    }

    public static string Count(long n) => n.ToString("N0", C);
    public static string Percent(double p) => Loc.F("Fmt.Percent", (p * 100).ToString("N1", C));
    public static string Date(DateTime d) => d.ToString("g", C);
}

/// <summary>Wonach Balken, Anteile und Reihenfolge rechnen.</summary>
public enum Metric { Size, Allocated }

/// <summary>Eine Zeile im Baum. Kinder entstehen erst, wenn WPF sie braucht.</summary>
public sealed class NodeViewModel : INotifyPropertyChanged
{
    public const double BarWidth = 72;

    private List<NodeViewModel>? _children;
    private bool _isExpanded;
    private bool _isSelected;

    public NodeViewModel(Node node, Node? reference, Metric metric)
    {
        Node = node;
        Metric = metric;
        var refValue = reference is null ? 0 : ValueOf(reference, metric);
        Share = reference is null ? 1 : refValue == 0 ? 0 : (double)ValueOf(node, metric) / refValue;
    }

    public static long ValueOf(Node n, Metric m) => m == Metric.Allocated ? n.Allocated : n.Size;

    public Node Node { get; }
    public Metric Metric { get; }
    public double Share { get; }

    public string Name => Node.Name;
    public string SizeText => Fmt.Size(Node.Size);
    public string AllocatedText => Fmt.Size(Node.Allocated);
    /// <summary>Deutlich weniger belegt als gross: komprimiert, sparse oder nur in der Cloud.</summary>
    public bool AllocatedDiffers => Node.Allocated < Node.Size * 0.9;
    public bool ByAllocated => Metric == Metric.Allocated;
    public string PercentText => Fmt.Percent(Share);
    public double BarFill => Math.Max(0, Math.Min(1, Share)) * BarWidth;
    public bool IsDirectory => Node.IsDirectory;
    public bool IsLink => Node.IsLink;

    public ImageSource? Icon => Node.Parent is null
        ? ShellIcons.ForPath(Node.Name)
        : Node.IsDirectory ? ShellIcons.Folder : ShellIcons.ForFile(Node.Name);

    public string Info
    {
        get
        {
            if (Node.IsLink) return Loc.T("Tree.LinkNotCounted");
            if (!Node.IsDirectory) return Fmt.Date(Node.Modified);
            var s = Loc.F("Tree.FilesFolders", Fmt.Count(Node.FileCount), Fmt.Count(Node.FolderCount));
            return Node.AccessDenied ? s + " · " + Loc.T("Tree.NoAccess") : s;
        }
    }

    public bool HasProblem => Node.AccessDenied;

    public IReadOnlyList<NodeViewModel> Children =>
        _children ??= Node.Children is null
            ? []
            : Node.Children
                .OrderByDescending(c => ValueOf(c, Metric))
                .Select(c => new NodeViewModel(c, Node, Metric))
                .ToList();

    public bool IsExpanded
    {
        get => _isExpanded;
        set { if (_isExpanded != value) { _isExpanded = value; OnPropertyChanged(); } }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set { if (_isSelected != value) { _isSelected = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed record FileRow(ImageSource? Icon, string Name, string SizeText, string AllocatedText, string Folder, string Modified, string FullPath, Node Node);

public sealed record ExtensionRow(ImageSource? Icon, string Extension, string TypeName, string SizeText, string AllocatedText,
                                  string CountText, string PercentText, double BarFill, bool ByAllocated);

public sealed record DriveItem(string Root, string Label, string Detail, double UsedShare, ImageSource? Icon);
