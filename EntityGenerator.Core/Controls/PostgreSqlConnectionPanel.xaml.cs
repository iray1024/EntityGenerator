using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.PostgreSql;
using System.Windows.Controls;

namespace EntityGenerator.Core.Controls;

/// <summary>
/// PostgreSql数据库连接配置面板
/// </summary>
public partial class PostgreSqlConnectionPanel : UserControl, IConnectionPanel<PostgreSqlConnectionPanelViewModel, PostgreSqlConnection>
{
    public PostgreSqlConnectionPanel(IConnection? connection = null)
    {
        ViewModel = new(connection);
        DataContext = this;

        InitializeComponent();
    }

    /// <summary>
    /// 视图模型
    /// </summary>
    public PostgreSqlConnectionPanelViewModel ViewModel { get; set; }
}