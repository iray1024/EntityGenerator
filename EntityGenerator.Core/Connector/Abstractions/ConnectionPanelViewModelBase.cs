using CommunityToolkit.Mvvm.ComponentModel;

namespace EntityGenerator.Core.Connector.Abstractions;

public abstract partial class ConnectionPanelViewModelBase<TConnection> : ObservableObject, IConnectionViewModel<TConnection>
    where TConnection : class, IConnection
{
    [ObservableProperty]
    protected TConnection _connection = default!;

    protected ConnectionPanelViewModelBase(IConnection? connection = null)
    {
        if (connection is TConnection conn)
        {
            Connection = conn;
        }
    }
}