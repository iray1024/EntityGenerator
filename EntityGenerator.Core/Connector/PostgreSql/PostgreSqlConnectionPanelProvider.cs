using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Controls;
using EntityGenerator.Core.Framework.Attributes;
using SqlSugar;
using System.Windows.Controls;

namespace EntityGenerator.Core.Connector.PostgreSql;

/// <summary>
/// PostgreSql数据库连接配置面板的实现
/// </summary>
[Inject<IConnectionPanelProvider>(ServiceKey = DbType.PostgreSQL)]
internal sealed class PostgreSqlConnectionPanelProvider : IConnectionPanelProvider
{
    /// <summary>
    /// 将 <see cref="PostgreSqlConnectionPanel"/> 展示在 <paramref name="presenter"/> 中
    /// </summary>    
    public void SetPresenter(ContentPresenter presenter, IConnection? connection)
    {
        presenter.Content = new PostgreSqlConnectionPanel(connection);
    }
}