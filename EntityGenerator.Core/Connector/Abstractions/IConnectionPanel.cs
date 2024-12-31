using System.Runtime.CompilerServices;

namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 连接配置面板的抽象接口
/// </summary>
/// <typeparam name="TViewModel"></typeparam>
/// <typeparam name="TConnection"></typeparam>
public interface IConnectionPanel<TViewModel, TConnection> : IConnectionPanel
    where TViewModel : class, IConnectionViewModel<TConnection>
    where TConnection : class, IConnection
{
    TViewModel ViewModel { get; set; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IConnection IConnectionPanel.GetConnection()
    {
        return ViewModel.Connection;
    }
}

/// <summary>
/// 连接配置面板的抽象接口，用于从下级泛型接口中解耦，便于获取 <see cref="IConnection"/> 对象的实例
/// </summary>
public interface IConnectionPanel
{
    IConnection GetConnection();
}