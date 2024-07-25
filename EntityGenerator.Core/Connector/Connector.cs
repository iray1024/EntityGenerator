using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.Oracle;
using EntityGenerator.Core.Framework.Attributes;
using SqlSugar;

namespace EntityGenerator.Core.Connector;

[Inject<IConnector>]
internal class Connector : IConnector
{
    #region Template
    private const string _oracleConnectionStringTemplate = "DATA SOURCE=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={HOST})(PORT={PORT})))(CONNECT_DATA=(SERVER=DEDICATED)({MODE})));PASSWORD={PASSWORD};USER ID={USERID};";
    #endregion

    public ISqlSugarClient Connect(IConnection connection)
    {
        var connectionString = string.Empty;

        if (connection is OracleConnection oracleConnection)
        {
            connectionString = _oracleConnectionStringTemplate
                .Replace("{HOST}", oracleConnection.Host.ToString())
                .Replace("{PORT}", oracleConnection.Port.ToString())
                .Replace("{MODE}", oracleConnection.Mode is OracleInstanceLocateMode.Sid
                    ? $"SID={oracleConnection.Database}"
                    : $"Service name={oracleConnection.Database}")
                .Replace("{PASSWORD}", oracleConnection.Password)
                .Replace("{USERID}", oracleConnection.Username);
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("参数与数据库驱动参数不匹配", nameof(connection));
        }

        var connectionConfig = new ConnectionConfig
        {
            DbType = connection.DbType,
            IsAutoCloseConnection = true,
            ConnectionString = connectionString,
            InitKeyType = InitKeyType.Attribute
        };

        var db = new SqlSugarClient(connectionConfig);

        return db;
    }
}