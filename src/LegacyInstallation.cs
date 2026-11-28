using System.Collections.Generic;
using System.IO;
using BepInEx.Configuration;

namespace UnityFontSync
{
    internal static class LegacyInstallation
    {
        public const string PluginGuid = "zeldrisho.UnityVietnameseFontSync";
        private const string ConfigName = PluginGuid + ".cfg";
        private const string DllName = "UnityVietnameseFontSync.dll";

        public static string MigrateConfig(ConfigFile config)
        {
            string destination = config.ConfigFilePath;
            string source = Path.Combine(Path.GetDirectoryName(destination), ConfigName);
            if (File.Exists(destination) || !File.Exists(source)) return null;

            // Copy rather than move so the user's original stays available as a backup.
            File.Copy(source, destination);
            config.Reload();
            return source;
        }

        public static IEnumerable<string> FindOldDlls(string pluginDirectory)
        {
            if (!Directory.Exists(pluginDirectory)) yield break;
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                MatchCasing = MatchCasing.CaseInsensitive,
                AttributesToSkip = 0
            };
            foreach (string path in Directory.EnumerateFiles(pluginDirectory, DllName, options)) yield return path;
        }
    }
}
