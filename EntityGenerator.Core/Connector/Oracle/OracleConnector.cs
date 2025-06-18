using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Framework.Impl;
using EntityGenerator.Core.Metadata;
using EntityGenerator.Core.Metadata.Oracle;
using Microsoft.Extensions.Caching.Memory;
using SqlSugar;

namespace EntityGenerator.Core.Connector.Oracle;

/// <summary>
/// Oracle数据库的连接器实现
/// </summary>
[Inject<IConnector>(ServiceKey = DbType.Oracle)]
internal class OracleConnector : IConnector
{
    #region Template
    private const string _oracleConnectionStringTemplate = "DATA SOURCE=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={HOST})(PORT={PORT})))(CONNECT_DATA=(SERVER=DEDICATED)({MODE})));PASSWORD={PASSWORD};USER ID={USERID};";
    #endregion

    /// <summary>
    /// 连接数据库并返回用于加载元数据的 <see cref="IMetadataLoader"/> 实例
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    public IMetadataLoader Connect(IConnection connection)
    {
        if (connection is not OracleConnection oracleConnection)
        {
            throw new ArgumentException("不是可用的Oracle连接对象", nameof(connection));
        }

        var connectionString = _oracleConnectionStringTemplate
                .Replace("{HOST}", oracleConnection.Host.ToString())
                .Replace("{PORT}", oracleConnection.Port.ToString())
                .Replace("{MODE}", oracleConnection.Mode is OracleInstanceLocateMode.Sid
                    ? $"SID={oracleConnection.Database}"
                    : $"SERVICE_NAME={oracleConnection.Database}")
                .Replace("{PASSWORD}", oracleConnection.Password)
                .Replace("{USERID}", oracleConnection.Username);

        var memoryCache = AppCore.GetRequiredService<IMemoryCache>();

        var connectionConfig = new ConnectionConfig
        {
            DbType = connection.DbType,
            IsAutoCloseConnection = true,
            ConnectionString = connectionString,
            InitKeyType = InitKeyType.Attribute,
            ConfigureExternalServices = new ConfigureExternalServices()
            {
                DataInfoCacheService = new InMemoryCacheService(memoryCache)
            }
        };

        var db = new SqlSugarClient(connectionConfig);

        return new OracleMetadataLoader(db);
    }

    /// <summary>
    /// 测试数据库连接，成功返回数据库服务器版本，失败返回null
    /// </summary>
    /// <param name="connection"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<string?> TestAsync(IConnection connection, CancellationToken cancellationToken = default)
    {
        var loader = Connect(connection);

        try
        {
            var result = await loader.SugarClient.Ado.SqlQueryAsync<dynamic>("""
                SELECT BANNER AS DB_VERSION
                FROM V$VERSION 
                WHERE BANNER LIKE 'Oracle%'
                """);

            if (result.FirstOrDefault() is not null)
            {
                var dict = result.Cast<IDictionary<string, object>>();

                return dict.First()["DB_VERSION"].ToString();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}