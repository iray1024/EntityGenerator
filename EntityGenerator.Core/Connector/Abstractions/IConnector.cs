using EntityGenerator.Core.Metadata;

namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 数据库连接器接口
/// </summary>
public interface IConnector
{
    /// <summary>
    /// 连接数据库并返回用于加载元数据的 <see cref="IMetadataLoader"/> 实例
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    IMetadataLoader Connect(IConnection connection);

    /// <summary>
    /// 测试数据库连接，成功返回数据库服务器版本，失败返回null
    /// </summary>
    /// <param name="connection"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string?> TestAsync(IConnection connection, CancellationToken cancellationToken = default);
}