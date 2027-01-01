using System.Text.Json;

namespace KreatonReleases;

public sealed class AppSettings
{
    public const string DefaultManifestUrl = "https://raw.githubusercontent.com/kreaton/WindowsApps/main/packages.json";
    public const string DefaultCatalogUrl = "https://kreaton.github.io/WindowsApps/";

    /// <summary>Where packages.json lives; a GitHub Action rebuilds it four times a day.</summary>
    public string ManifestUrl { get; set; } = DefaultManifestUrl;
    /// <summary>The store web page whose app cards (icons, taglines, colours) the app shows.</summary>
    public string CatalogUrl { get; set; } = DefaultCatalogUrl;
    public bool ShowAll { get; set; }
    /// <summary>The card order: Store, Name, Newest or State.</summary>
    public string SortBy { get; set; } = "Store";
    /// <summary>How the apps are shown: Cards, List or Icons.</summary>
    public string View { get; set; } = "Cards";
    /// <summary>The list's order: the property behind a column of it.</summary>
    public string ListSort { get; set; } = "Title";
    public bool ListDescending { get; set; }

    public static string DataDir { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KreatonReleases");

    static string FilePath => Path.Combine(DataDir, "settings.json");

    /// <summary>
    /// Takes over from Kreaton Packages, as the app was called up to version 1.0.5: its settings, and the portable apps
    /// it unpacked. Call once at startup.
    /// </summary>
    public static void MoveOldData() => MoveOldData(Path.Combine(Path.GetDirectoryName(DataDir)!, "KreatonPackages"), DataDir);

    internal static void MoveOldData(string from, string to)
    {
        try
        {
            string settings = Path.Combine(from, "settings.json"), apps = Path.Combine(from, "apps");
            Directory.CreateDirectory(to);
            if (File.Exists(settings) && !File.Exists(Path.Combine(to, "settings.json")))
                File.Move(settings, Path.Combine(to, "settings.json"));
            if (Directory.Exists(apps) && !Directory.Exists(Path.Combine(to, "apps")))
                Directory.Move(apps, Path.Combine(to, "apps"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Something in there is in use: the next start tries again
        }
    }

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
                if (string.IsNullOrWhiteSpace(s.ManifestUrl)) s.ManifestUrl = DefaultManifestUrl;
                if (string.IsNullOrWhiteSpace(s.CatalogUrl)) s.CatalogUrl = DefaultCatalogUrl;
                return s;
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
