using EntityGenerator.Core.Connector.Abstractions;
using System.Collections.ObjectModel;
using Wpf.Ui.Appearance;

namespace EntityGenerator.Core.Framework.Settings;

[JsonConverter(typeof(ISettingsJsonConverter))]
public interface ISettings
{
    public ApplicationTheme Theme { get; set; }

    public ObservableCollection<IConnection> Connections { get; }
}