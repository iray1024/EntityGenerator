using EntityGenerator.Core.Connector.Abstractions;

namespace EntityGenerator.Abstractions;

public interface IConnectionListProvider
{
    ICollection<IConnection> Connections { get; }

    void Add(IConnection playlist);
}