using SqlSugar;

namespace EntityGenerator.Core.Connector.Abstractions;

public interface IConnector
{
    ISqlSugarClient Connect(IConnection connection);
}