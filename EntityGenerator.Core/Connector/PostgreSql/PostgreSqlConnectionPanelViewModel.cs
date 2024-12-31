using EntityGenerator.Core.Connector.Abstractions;
using SqlSugar;
using System.Net;

namespace EntityGenerator.Core.Connector.PostgreSql;

public class PostgreSqlConnectionPanelViewModel : ConnectionPanelViewModelBase<PostgreSqlConnection>
{
    public PostgreSqlConnectionPanelViewModel(IConnection? connection = null)
        : base(connection)
    {
        if (Connection is null)
        {
            Connection = new PostgreSqlConnection();

            Connection.Host = IPAddress.Loopback;
            Connection.Port = 5432;
            Connection.Database = "postgres";
            Connection.Username = "postgres";
            Connection.DbType = DbType.PostgreSQL;
        }
    }
}