using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Markup;

namespace DiskTree;

/// <summary>
/// Texte der Oberflaeche in der gewaehlten Sprache. Standard ist die Sprache von Windows, sofern
/// DiskTree sie kann, sonst Englisch. XAML bindet ueber <see cref="Tr"/> an den Indexer und
/// wechselt damit sofort mit; Texte aus dem Code holen sich ihren Wert beim Erzeugen.
/// </summary>
public sealed class Loc : INotifyPropertyChanged
{
    public static Loc Instance { get; } = new();

    /// <summary>Unterstuetzte Sprachen mit ihrem eigenen Namen.</summary>
    public static readonly (string Code, string Name)[] Languages =
    [
        ("de", "Deutsch"), ("en", "English"), ("es", "Español"), ("fr", "Français"), ("it", "Italiano"),
    ];

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string>> Tables = new()
    {
        ["de"] = StringsDe.Map, ["en"] = StringsEn.Map, ["es"] = StringsEs.Map, ["fr"] = StringsFr.Map, ["it"] = StringsIt.Map,
    };

    private IReadOnlyDictionary<string, string> _table = StringsEn.Map;

    /// <summary>Aktive Sprache ("de", "en", ...).</summary>
    public string Language { get; private set; } = "en";
    /// <summary>"" = wie Windows, sonst fest gewaehlt.</summary>
    public string Preference { get; private set; } = "";
    /// <summary>Kultur fuer Zahlen und Datum in der aktiven Sprache.</summary>
    public CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo("en-US");

    public event PropertyChangedEventHandler? PropertyChanged;
    /// <summary>Nach jedem Wechsel - fuer Texte, die der Code setzt.</summary>
    public event EventHandler? Changed;

    public string this[string key] => Lookup(key);

    /// <summary>Text zum Schluessel.</summary>
    public static string T(string key) => Instance.Lookup(key);

    /// <summary>Text zum Schluessel mit Platzhaltern {0}, {1} ...</summary>
    public static string F(string key, params object?[] args)
    {
        try { return string.Format(Instance.Culture, Instance.Lookup(key), args); }
        catch (FormatException) { return Instance.Lookup(key); }
    }

    private string Lookup(string key) =>
        _table.TryGetValue(key, out var s) ? s
        : StringsEn.Map.TryGetValue(key, out var en) ? en
        : StringsDe.Map.TryGetValue(key, out var de) ? de
        : key;

    // Anzeigesprache von Windows, festgehalten bevor Set() die UI-Kultur des Prozesses umstellt.
    // Danach liefert CurrentUICulture nur noch die zuletzt gewaehlte Sprache.
    private static readonly CultureInfo WindowsUiCulture = CultureInfo.CurrentUICulture;

    /// <summary>Sprache von Windows, wenn unterstuetzt, sonst Englisch.</summary>
    public static string SystemLanguage
    {
        get
        {
            var ui = WindowsUiCulture.TwoLetterISOLanguageName;
            if (Tables.ContainsKey(ui)) return ui;
            var installed = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
            return Tables.ContainsKey(installed) ? installed : "en";
        }
    }

    /// <summary>Stellt die Sprache ein; "" folgt Windows.</summary>
    public void Set(string preference)
    {
        Preference = Tables.ContainsKey(preference) ? preference : "";
        Language = Preference.Length > 0 ? Preference : SystemLanguage;
        _table = Tables[Language];

        // Zahlen und Datum: Region von Windows, wenn sie zur Sprache passt (de-AT, es-MX ...), sonst die Standardregion
        var region = CultureInfo.CurrentCulture;
        Culture = region.TwoLetterISOLanguageName == Language ? region : CultureInfo.GetCultureInfo(Language switch
        {
            "de" => "de-DE", "es" => "es-ES", "fr" => "fr-FR", "it" => "it-IT", _ => "en-US",
        });
        Thread.CurrentThread.CurrentUICulture = Culture;
        CultureInfo.DefaultThreadCurrentUICulture = Culture;

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
        Changed?.Invoke(this, EventArgs.Empty);
    }

    // ---------- Einstellung ----------

    private static readonly string SettingsFile =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DiskTree", "language.txt");

    public static string LoadPreference()
    {
        try { return File.Exists(SettingsFile) ? File.ReadAllText(SettingsFile).Trim() : ""; }
        catch (Exception) { return ""; }
    }

    public static void SavePreference(string preference)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, preference);
        }
        catch (Exception) { /* Einstellung ist Bequemlichkeit */ }
    }
}

/// <summary>XAML: <c>Text="{local:Tr Main.Scan}"</c> - wechselt mit der Sprache.</summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class Tr : MarkupExtension
{
    public Tr() { }
    public Tr(string key) { Key = key; }

    [ConstructorArgument("key")]
    public string Key { get; set; } = "";

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = Loc.Instance, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
