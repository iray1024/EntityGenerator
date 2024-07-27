using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;

namespace EntityGenerator.Impl;

[Inject<ICommandBinding>]
internal partial class CommandBinding : ICommandBinding
{
    private readonly ISettingsService _settingsService;

    public CommandBinding(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    private async Task AddConnection()
    {

    }

    [RelayCommand]
    private async Task RemoveConnection()
    {

    }
}