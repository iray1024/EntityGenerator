using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Generator.Options;
using EntityGenerator.Core.Models;
using EntityGenerator.Settings;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.Contracts;
using System.Windows;

namespace EntityGenerator.ViewModels;

[Inject(ServiceLifetime = ServiceLifetime.Transient)]
public partial class GenerateWindowViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IOptionsSnapshot<GenerateOptions> _generateOptions;

    [ObservableProperty]
    private ObservableCollection<DatabaseDriverProviderType> _providerTypes = [];

    [ObservableProperty]
    private DatabaseDriverProviderType _selectedProviderType;

    [ObservableProperty]
    private string? _namespace;

    [ObservableProperty]
    private string? _entityConfigurationNamespace;

    [ObservableProperty]
    private string? _suffix;

    [ObservableProperty]
    private string? _baseClass;

    [ObservableProperty]
    private ObservableCollection<InterfaceModel> _interfacesView = [];

    [ObservableProperty]
    private ObservableCollection<UsingModel> _usingsView = [];

    [ObservableProperty]
    private string _outputPath;

    [ObservableProperty]
    private Visibility _isEntityConfigurationVisible = Visibility.Collapsed;

    public GenerateWindowViewModel(
        ISettingsService settingsService,
        IOptionsSnapshot<GenerateOptions> options)
    {
        _settingsService = settingsService;
        _generateOptions = options;

        ProviderTypes = [DatabaseDriverProviderType.SqlSugar, DatabaseDriverProviderType.EntityFrameworkCore];

        SelectedProviderType = options.Value.SelectedProviderType;

        var targetOptions = options.Value.Options.FirstOrDefault(x => x.DatabaseDriverProviderType == SelectedProviderType)
            ?? GenerateOptionsItem.Create(SelectedProviderType);

        Contract.Assert(targetOptions is not null);

        Namespace = targetOptions.Namespace;
        EntityConfigurationNamespace = (targetOptions as EntityframeworkCoreGenerateOptionsItem)?.EntityConfigurationNamespace;
        Suffix = targetOptions.Suffix;
        BaseClass = targetOptions.BaseClass;

        InterfacesView = [.. targetOptions.Interfaces.Select(x => new InterfaceModel { Interface = x })];
        UsingsView = [.. targetOptions.Usings.Select(x => new UsingModel { Using = x })];
        OutputPath = targetOptions.OutputPath;

        InterfacesView.CollectionChanged += OnInterfacesViewCollectionChanged;
        UsingsView.CollectionChanged += OnUsingsViewCollectionChanged;
    }

    public bool IsInterfacesEmpty => InterfacesView.Count == 0;
    public bool IsUsingsEmpty => UsingsView.Count == 0;

    public bool EnsureGenerate()
    {
        if (!string.IsNullOrWhiteSpace(Namespace) &&
            !string.IsNullOrWhiteSpace(OutputPath))
        {
            _generateOptions.Value.SelectedProviderType = SelectedProviderType;
            var targetOptions = _generateOptions.Value.Options.FirstOrDefault(x => x.DatabaseDriverProviderType == SelectedProviderType);
            if (targetOptions is null)
            {
                targetOptions = GenerateOptionsItem.Create(SelectedProviderType);
                targetOptions.DatabaseDriverProviderType = SelectedProviderType;
                _generateOptions.Value.Options.Add(targetOptions);
            }

            targetOptions.Namespace = Namespace;
            if (targetOptions is EntityframeworkCoreGenerateOptionsItem item)
            {
                item.EntityConfigurationNamespace = EntityConfigurationNamespace ?? string.Empty;
            }

            targetOptions.Suffix = Suffix;
            targetOptions.BaseClass = BaseClass;
            targetOptions.Interfaces = [.. InterfacesView.Select(x => x.Interface)];
            targetOptions.Usings = [.. UsingsView.Select(x => x.Using)];
            targetOptions.OutputPath = OutputPath;

            _settingsService.Settings.GenerateOptions = _generateOptions.Value;

            _settingsService.Save();

            return true;
        }

        return false;
    }

    [RelayCommand]
    private void AddInterface()
    {
        InterfacesView.Add(new InterfaceModel());
    }

    [RelayCommand]
    private void RemoveInterface(InterfaceModel model)
    {
        var target = InterfacesView.FirstOrDefault(x => x.Id == model.Id);

        if (target is not null)
        {
            InterfacesView.Remove(target);
        }
    }

    [RelayCommand]
    private void AddUsing()
    {
        UsingsView.Add(new UsingModel());
    }

    [RelayCommand]
    private void RemoveUsing(UsingModel model)
    {
        var target = UsingsView.FirstOrDefault(x => x.Id == model.Id);

        if (target is not null)
        {
            UsingsView.Remove(target);
        }
    }

    [RelayCommand]
    private void ChangeOutputPath()
    {
        var folderBrowserDialog = new OpenFolderDialog
        {
            Title = "实体生成到...",
            InitialDirectory = OutputPath,
        };

        if (folderBrowserDialog.ShowDialog() == true)
        {
            if (string.Equals(folderBrowserDialog.FolderName, OutputPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            OutputPath = folderBrowserDialog.FolderName;
        }
    }

    private void OnInterfacesViewCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(IsInterfacesEmpty));
    }

    private void OnUsingsViewCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(IsUsingsEmpty));
    }

    partial void OnSelectedProviderTypeChanged(DatabaseDriverProviderType value)
    {
        if (value is DatabaseDriverProviderType.EntityFrameworkCore)
        {
            IsEntityConfigurationVisible = Visibility.Visible;
            var targetOptions = _generateOptions.Value.Options.FirstOrDefault(x => x.DatabaseDriverProviderType == value);
            if (targetOptions is not null)
            {
                EntityConfigurationNamespace = (targetOptions as EntityframeworkCoreGenerateOptionsItem)?.EntityConfigurationNamespace;
            }

            return;
        }

        IsEntityConfigurationVisible = Visibility.Collapsed;
    }
}