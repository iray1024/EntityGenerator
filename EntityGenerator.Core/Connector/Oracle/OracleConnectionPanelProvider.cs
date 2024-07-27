using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Controls;
using EntityGenerator.Core.Framework.Attributes;
using SqlSugar;
using System.Windows.Controls;

namespace EntityGenerator.Core.Connector.Oracle;

[Inject<IConnectionPanelProvider>(ServiceKey = DbType.Oracle)]
internal sealed class OracleConnectionPanelProvider : IConnectionPanelProvider
{
    public void SetPresenter(ContentPresenter presenter)
    {
        presenter.Content = new OracleConnectionPanel();
    }
}