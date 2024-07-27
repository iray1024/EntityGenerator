using EntityGenerator.Core.Connector.Abstractions;

namespace EntityGenerator.Core.Connector;

public class SaveConnectionEventArgs(IConnection connection) : EventArgs
{
    public IConnection Connection { get; set; } = connection;
}