using EntityGenerator.Core.Connector.Abstractions;
using System.Collections.ObjectModel;
using Wpf.Ui.Appearance;

namespace EntityGenerator.Core.Framework.Settings.Impl;

[Serializable]
[JsonConverter(typeof(SettingsJsonConverter))]
internal class Settings : ISettings
{
    public ApplicationTheme Theme { get; set; } = ApplicationTheme.Light;

    public ObservableCollection<IConnection> Connections { get; init; } = [];
}