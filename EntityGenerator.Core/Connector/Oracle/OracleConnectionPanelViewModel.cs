using EntityGenerator.Core.Connector.Abstractions;
using SqlSugar;
using System.Net;

namespace EntityGenerator.Core.Connector.Oracle;

/// <summary>
/// <see cref="Controls.OracleConnectionPanel"/> 类的视图模型类
/// </summary>
public partial class OracleConnectionPanelViewModel : ConnectionPanelViewModelBase<OracleConnection>
{
    public OracleConnectionPanelViewModel(IConnection? connection = null)
        : base(connection)
    {
        if (Connection is null)
        {
            Connection = new OracleConnection();

            Connection.Host = IPAddress.Loopback;
            Connection.Port = 1521;
            Connection.Database = "ORCL";
            Connection.Mode = OracleInstanceLocateMode.Sid;
            Connection.Username = "system";
            Connection.DbType = DbType.Oracle;
        }
    }
}