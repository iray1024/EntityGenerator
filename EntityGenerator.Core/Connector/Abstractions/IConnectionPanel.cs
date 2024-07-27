namespace EntityGenerator.Core.Connector.Abstractions;

public interface IConnectionPanel<TViewModel, TConnection> : IConnectionPanel
    where TViewModel : class, IConnectionViewModel<TConnection>
    where TConnection : class, IConnection
{
    TViewModel ViewModel { get; set; }
}

public interface IConnectionPanel
{
    IConnection GetConnection();
}