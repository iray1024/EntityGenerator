using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.Oracle;
using System.Net;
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

    /// <summary>
    /// 从面板对象获取 <see cref="IConnection"/> 连接对象
    /// </summary>
    /// <returns></returns>
    public IConnection GetConnection()
    {
        return ViewModel.Connection;
    }
}

/// <summary>
/// <see cref="OracleConnectionPanel"/> 类的视图模型类
/// </summary>
public partial class OracleConnectionPanelViewModel : ObservableObject, IConnectionViewModel<OracleConnection>
{
    [ObservableProperty]
    private OracleConnection _connection = new()
    {
        Host = IPAddress.Loopback,
        Port = 1521,
        Database = "ORCL",
        Mode = OracleInstanceLocateMode.Sid,
        Username = "system",
        DbType = SqlSugar.DbType.Oracle
    };

    public OracleConnectionPanelViewModel(IConnection? connection = null)
    {
        if (connection is OracleConnection oracleConnection)
        {
            Connection = oracleConnection;
        }
    }
}