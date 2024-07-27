namespace EntityGenerator.Core.Connector.Abstractions;

public interface IConnectionViewModel<T>
    where T : class, IConnection
{
    T Connection { get; set; }
}