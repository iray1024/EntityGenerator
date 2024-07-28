using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using SqlSugar;

namespace EntityGenerator.Core.Connector.Oracle;

[Inject<IConnectionMapper>(ServiceKey = DbType.Oracle)]
internal class OracleConnectionMapper : IConnectionMapper
{
    public void Map(IConnection fromConnection, IConnection toConnection)
    {
        toConnection.Host = fromConnection.Host;
        toConnection.Port = fromConnection.Port;
        toConnection.Database = fromConnection.Database;
        toConnection.Username = fromConnection.Username;
        toConnection.Password = fromConnection.Password;
    }
}