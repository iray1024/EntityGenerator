using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core.Connector.Abstractions;

namespace EntityGenerator.Core.Framework.Abstractions;

/// <summary>
/// 通用命令绑定接口
/// </summary>
public interface ICommandBinding
{
    /// <summary>
    /// 添加连接命令
    /// </summary>
    IRelayCommand AddConnectionCommand { get; }

    /// <summary>
    /// 删除连接命令，传入 <see cref="IConnection"/> 对象的ID
    /// </summary>
    IRelayCommand<string> RemoveConnectionCommand { get; }

    /// <summary>
    /// 编辑连接命令，传入 <see cref="IConnection"/> 对象的ID
    /// </summary>
    IRelayCommand<string> EditConnectionCommand { get; }
}