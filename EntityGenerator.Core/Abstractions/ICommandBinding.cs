using CommunityToolkit.Mvvm.Input;

namespace EntityGenerator.Core.Abstractions;

public interface ICommandBinding
{
    IAsyncRelayCommand AddConnectionCommand { get; }

    IAsyncRelayCommand RemoveConnectionCommand { get; }
}