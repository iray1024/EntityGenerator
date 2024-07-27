using CommunityToolkit.Mvvm.Input;

namespace EntityGenerator.Core.Framework.Abstractions;

public interface ICommandBinding
{
    IRelayCommand AddConnectionCommand { get; }

    IRelayCommand<string> RemoveConnectionCommand { get; }
}