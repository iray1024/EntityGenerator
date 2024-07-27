using EntityGenerator.Core.Metadata;

namespace EntityGenerator.Core.Connector.Abstractions;

public interface IConnector
{
    IMetadataLoader Connect(IConnection connection);

    Task<string?> TestAsync(IConnection connection, CancellationToken cancellationToken = default);
}