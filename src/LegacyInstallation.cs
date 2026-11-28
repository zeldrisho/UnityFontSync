using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Configuration;

namespace UnityFontSync
{
    internal static class LegacyInstallation
    {
        private const string ConfigName = "zeldrisho.UnityVietnameseFontSync.cfg";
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
            foreach (string path in Directory.EnumerateFiles(pluginDirectory, "*", SearchOption.AllDirectories))
                if (string.Equals(Path.GetFileName(path), DllName, StringComparison.OrdinalIgnoreCase)) yield return path;
        }
    }
}
