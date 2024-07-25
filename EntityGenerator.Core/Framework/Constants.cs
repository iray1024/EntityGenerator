using System.IO;

namespace EntityGenerator.Core.Framework;

public static class Constants
{
    public static class Paths
    {
        public static string AppDataDir { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EntityGenerator");

        public static string SettingsPath { get; } = Path.Combine(AppDataDir, "settings.json");
    }
}