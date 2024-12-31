using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.Oracle;
using System.Windows.Controls;

namespace EntityGenerator.Core.Controls;

/// <summary>
/// Oracle数据库连接配置面板
/// </summary>
public partial class OracleConnectionPanel : UserControl, IConnectionPanel<OracleConnectionPanelViewModel, OracleConnection>
{
    public OracleConnectionPanel(IConnection? connection = null)
    {
        ViewModel = new(connection);
        DataContext = this;

        InitializeComponent();
    }

    /// <summary>
    /// 视图模型
    /// </summary>
    public OracleConnectionPanelViewModel ViewModel { get; set; }
}