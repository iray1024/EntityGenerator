using EntityGenerator.Core.Connector.Abstractions;
using Wpf.Ui.Controls;

namespace EntityGenerator.Core.Framework.Abstractions;

public interface INavigationMenuManager
{
    NavigationViewItem NewConnectionMenuItem(IConnection connection);
}