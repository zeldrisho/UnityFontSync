using System;
using System.IO;
using BepInEx.Configuration;
using UnityFontSync;
using Xunit;

public sealed class LegacyInstallationTests : IDisposable
{
    private const string OldConfigName = "zeldrisho.UnityVietnameseFontSync.cfg";
    private readonly string _directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;

    [Fact]
    public void MigrationReloadsOldValuesAndKeepsOriginal()
    {
        const string contents = "[General]\nEnabled = false\n[Fonts]\nCustomCharacters = Ω\n[Font.default]\nFile = Main.ttf\n";
        var config = OpenNewConfig();
        Assert.Null(LegacyInstallation.MigrateConfig(config));
        Assert.False(File.Exists(config.ConfigFilePath));
        string oldPath = Path.Combine(_directory, OldConfigName);
        File.WriteAllText(oldPath, contents);

        Assert.Equal(oldPath, LegacyInstallation.MigrateConfig(config));
        Assert.Equal(contents, File.ReadAllText(config.ConfigFilePath));
        Assert.Equal(contents, File.ReadAllText(oldPath));
        var settings = new PluginSettings(config);
        Assert.False(settings.Enabled);
        Assert.Contains((uint)'Ω', settings.Characters);
        Assert.Contains((uint)'đ', settings.Characters);
        Assert.Equal("Main.ttf", Assert.Single(settings.Profiles).File);
        Assert.Null(LegacyInstallation.MigrateConfig(config));
    }

    [Fact]
    public void MigrationNeverOverwritesExistingConfig()
    {
        var config = OpenNewConfig();
        const string contents = "[General]\nEnabled = true\n";
        File.WriteAllText(config.ConfigFilePath, contents);
        File.WriteAllText(Path.Combine(_directory, OldConfigName), "[General]\nEnabled = false\n");

        Assert.Null(LegacyInstallation.MigrateConfig(config));
        Assert.Equal(contents, File.ReadAllText(config.ConfigFilePath));
    }

    [Fact]
    public void FindsOldDllInNestedPluginDirectoryIgnoringCase()
    {
        string plugins = Path.Combine(_directory, "plugins");
        Assert.Empty(LegacyInstallation.FindOldDlls(plugins));
        string oldFolder = Directory.CreateDirectory(Path.Combine(plugins, "old")).FullName;
        string oldDll = Path.Combine(oldFolder, "UnityVietnameseFontSync.DLL");
        File.WriteAllText(oldDll, "");
        File.WriteAllText(Path.Combine(plugins, "UnityFontSync.dll"), "");

        Assert.Equal(oldDll, Assert.Single(LegacyInstallation.FindOldDlls(plugins)));
    }

    private ConfigFile OpenNewConfig() => new ConfigFile(Path.Combine(_directory, "zeldrisho.UnityFontSync.cfg"), false) { SaveOnConfigSet = false };

    public void Dispose() => Directory.Delete(_directory, true);
}
