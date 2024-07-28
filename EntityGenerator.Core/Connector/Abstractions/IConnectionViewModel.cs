namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 连接配置的视图模型的抽象接口
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IConnectionViewModel<T>
    where T : class, IConnection
{
    T Connection { get; set; }
}