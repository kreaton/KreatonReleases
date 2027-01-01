using System.IO;
using KreatonReleases;

namespace KreatonReleases.Tests;

/// <summary>Apps that change their name by an update, this one included.</summary>
public sealed class RenameTests : IDisposable
{
    readonly string _root = Directory.CreateTempSubdirectory("kreatonreleases").FullName;

    string Folder(string name) => Directory.CreateDirectory(Path.Combine(_root, name)).FullName;

    [Fact]
    public void A_renamed_app_is_found_and_updated_in_its_old_folder()
    {
        var dir = Folder("KreatonView");
        File.WriteAllText(Path.Combine(dir, "Update.exe"), "");
        File.WriteAllText(Path.Combine(Folder(@"KreatonView\current"), "sq.version"), "<metadata><version>1.1.0</version></metadata>");
        // Names no real app has, so that an installed one can't be found instead
        var app = new PackageItem(new RepoInfo("RenamedTestApp", null, null, "https://github.com/kreaton/RenamedTestApp"));
        var entry = new UninstallEntry("RenamedTestApp", "Renamed Test App", "1.1.0", null, null, false, InstallLocation: dir);

        var found = InstalledApps.Detect(app, [entry]);

        Assert.Equal((InstallKind.Velopack, "1.1.0", dir), (found!.Kind, found.Version, found.Dir));
        Assert.Equal($"--silent --installto \"{dir}\"", InstallService.SetupArguments(found));
        Assert.Equal("--silent", InstallService.SetupArguments(null));
    }

    [Fact]
    public void A_lone_Update_exe_under_the_new_name_does_not_hide_the_app_in_its_old_folder()
    {
        var dir = Folder("OldTestApp");
        File.WriteAllText(Path.Combine(dir, "Update.exe"), "");
        File.WriteAllText(Path.Combine(Folder(@"OldTestApp\current"), "sq.version"), "<metadata><version>1.1.1</version></metadata>");
        File.WriteAllText(Path.Combine(Folder("RenamedTestApp"), "Update.exe"), "");
        var app = new PackageItem(new RepoInfo("RenamedTestApp", null, null, "https://github.com/kreaton/RenamedTestApp"));
        var entry = new UninstallEntry("RenamedTestApp", "Renamed Test App", "1.1.1", null, null, false, InstallLocation: dir);

        var found = InstalledApps.Detect(app, [entry], _root);

        Assert.Equal(("1.1.1", dir), (found!.Version, found.Dir));
        Assert.Null(InstalledApps.Detect(app, [], _root));
    }

    [Fact]
    public void Settings_and_portable_apps_move_from_Kreaton_Packages_once()
    {
        string old = Folder("old"), now = Path.Combine(_root, "new");
        File.WriteAllText(Path.Combine(old, "settings.json"), "old");
        File.WriteAllText(Path.Combine(Folder(@"old\apps\Tool"), ".version"), "1.0");

        AppSettings.MoveOldData(old, now);
        Assert.Equal("old", File.ReadAllText(Path.Combine(now, "settings.json")));
        Assert.True(File.Exists(Path.Combine(now, "apps", "Tool", ".version")));

        File.WriteAllText(Path.Combine(old, "settings.json"), "left by an old copy");
        AppSettings.MoveOldData(old, now);
        Assert.Equal("old", File.ReadAllText(Path.Combine(now, "settings.json")));
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}
