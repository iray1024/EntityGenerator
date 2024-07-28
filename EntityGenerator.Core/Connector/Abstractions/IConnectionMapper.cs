namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 用于 <see cref="IConnection"/> 的数据映射器
/// </summary>
public interface IConnectionMapper
{
    void Map(IConnection fromConnection, IConnection toConnection);
}