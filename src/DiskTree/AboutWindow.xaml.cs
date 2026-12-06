using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Navigation;

namespace DiskTree;

/// <summary>Eine Komponente Dritter mit Lizenz - Quelle der Liste im Info-Fenster.</summary>
public sealed record ThirdPartyComponent(string Name, string Usage, string License, string Copyright, string Url);

/// <summary>Info: Version, Hersteller, Lizenz und Komponenten Dritter.</summary>
public partial class AboutWindow : Window
{
    /// <summary>Muss zu THIRD-PARTY-NOTICES.txt passen.</summary>
    public static ThirdPartyComponent[] Components() =>
    [
        new(".NET 10 Desktop Runtime (WPF)",
            Loc.T("About.DotNetUsage"),
            "MIT", "Copyright (c) .NET Foundation and Contributors", "https://github.com/dotnet/wpf"),
        new("WiX Toolset 5.0.2",
            Loc.T("About.WixUsage"),
            "MS-RL", "Copyright (c) .NET Foundation and contributors", "https://github.com/wixtoolset/wix"),
        new("Segoe Fluent Icons, Segoe UI Variable",
            Loc.T("About.FontsUsage"),
            "Windows", "Microsoft Corporation", "https://learn.microsoft.com/windows/apps/design/style/segoe-fluent-icons-font"),
        new("WSL (wsl.exe), diskpart",
            Loc.T("About.WslUsage"),
            "Windows", "Microsoft Corporation", "https://learn.microsoft.com/windows/wsl/"),
    ];

    public const string Manufacturer = "UliD785";

    public AboutWindow()
    {
        InitializeComponent();
        var asm = Assembly.GetExecutingAssembly();
        VersionText.Text = VersionString(asm);
        ManufacturerText.Text = Manufacturer;
        RuntimeText.Text = $"{RuntimeInformation.FrameworkDescription} · {RuntimeInformation.OSArchitecture} · {Environment.OSVersion.VersionString}";
        CopyrightText.Text = $"© 2026 {Manufacturer}";
        ComponentsList.ItemsSource = Components();
        LicenseBox.Text = ReadResource(asm, "LICENSE.txt");
        NoticesBox.Text = ReadResource(asm, "THIRD-PARTY-NOTICES.txt");
    }

    /// <summary>"1.3.0 (Build ba2dae0)" aus der InformationalVersion.</summary>
    public static string VersionString(Assembly asm)
    {
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? asm.GetName().Version?.ToString() ?? "?";
        var plus = info.IndexOf('+');
        if (plus < 0) return info;
        var sha = info[(plus + 1)..];
        return Loc.F("About.VersionBuild", info[..plus], sha[..Math.Min(7, sha.Length)]);
    }

    private static string ReadResource(Assembly asm, string name)
    {
        using var s = asm.GetManifestResourceStream(name);
        if (s is null) return Loc.T("About.NotFound");
        using var r = new StreamReader(s);
        return r.ReadToEnd();
    }

    private void Link_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); }
        catch (Exception) { /* kein Browser */ }
        e.Handled = true;
    }

    private void CopyInfo_Click(object sender, RoutedEventArgs e)
    {
        try { Clipboard.SetText($"DiskTree {VersionText.Text}\n{RuntimeText.Text}"); }
        catch (Exception) { /* Zwischenablage belegt */ }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
