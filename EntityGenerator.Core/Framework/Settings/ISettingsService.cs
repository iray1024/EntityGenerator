using EntityGenerator.Core.Framework.Settings;

namespace EntityGenerator.Settings;

public interface ISettingsService
{
    ISettings Settings { get; }

    void Save();

    void Load();

    event EventHandler SettingsChanged;
}