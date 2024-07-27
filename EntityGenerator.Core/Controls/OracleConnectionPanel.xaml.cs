using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.Oracle;
using System.Net;
using System.Windows.Controls;

namespace EntityGenerator.Core.Controls;

public partial class OracleConnectionPanel : UserControl, IConnectionPanel<OracleConnectionPanelViewModel, OracleConnection>
{
    public OracleConnectionPanel()
    {
        ViewModel = new();
        DataContext = this;

        InitializeComponent();
    }

    public OracleConnectionPanelViewModel ViewModel { get; set; }

    public IConnection GetConnection()
    {
        return ViewModel.Connection;
    }
}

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
}