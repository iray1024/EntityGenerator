using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Generator.Options;
using System.Collections.ObjectModel;
using System.IO;
using Wpf.Ui.Appearance;

namespace EntityGenerator.Core.Framework.Settings.Impl;

[Serializable]
[JsonConverter(typeof(SettingsJsonConverter))]
internal class Settings : ISettings
{
    public ApplicationTheme Theme { get; set; } = ApplicationTheme.Light;

    public ObservableCollection<IConnection> Connections { get; init; } = [];

    public GenerateOptions GenerateOptions { get; set; } = new() { OutputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities") };
}