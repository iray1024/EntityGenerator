using CommunityToolkit.Mvvm.Input;

namespace EntityGenerator.Core.Framework.Abstractions;

public interface ICommandBinding
{
    IAsyncRelayCommand AddConnectionCommand { get; }

    IAsyncRelayCommand RemoveConnectionCommand { get; }
}