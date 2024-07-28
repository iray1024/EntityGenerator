using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Controls;
using EntityGenerator.Core.Framework.Attributes;
using SqlSugar;
using System.Windows.Controls;

namespace EntityGenerator.Core.Connector.Oracle;

/// <summary>
/// Oracle数据库连接配置面板的实现
/// </summary>
[Inject<IConnectionPanelProvider>(ServiceKey = DbType.Oracle)]
internal sealed class OracleConnectionPanelProvider : IConnectionPanelProvider
{
    /// <summary>
    /// 将 <see cref="OracleConnectionPanel"/> 展示在 <paramref name="presenter"/> 中
    /// </summary>    
    public void SetPresenter(ContentPresenter presenter, IConnection? connection)
    {
        presenter.Content = new OracleConnectionPanel(connection);
    }
}