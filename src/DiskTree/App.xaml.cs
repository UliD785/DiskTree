using System.Configuration;
using System.Data;
using System.Windows;

namespace DiskTree;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Sprache vor dem ersten Fenster: gespeicherte Wahl, sonst wie Windows
        Loc.Instance.Set(Loc.LoadPreference());
        base.OnStartup(e);
    }
}

