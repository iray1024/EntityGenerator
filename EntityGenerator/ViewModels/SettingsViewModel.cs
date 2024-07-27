using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace EntityGenerator.ViewModels;

[Inject]
public sealed partial class SettingsViewModel : ObservableObject, INavigationAware
{
    private bool _isInitialized = false;

    private readonly INavigationService _navigationService;
    private readonly ISettingsService _settings;
    private readonly ICommandBinding _commandBinding;

    [ObservableProperty]
    private string _appVersion = string.Empty;

    [ObservableProperty]
    private ObservableCollection<IConnection> _connections;

    public bool IsEmpty => Connections.Count == 0;

    private ApplicationTheme _currentApplicationTheme;
    public ApplicationTheme CurrentApplicationTheme
    {
        get => _currentApplicationTheme;
        set
        {
            SetProperty(ref _currentApplicationTheme, value);
            _settings.Settings.Theme = _currentApplicationTheme;
            OnCurrentApplicationThemeChanged(_currentApplicationTheme);
            OnPropertyChanged();
            UpdateConfigFile();
        }
    }

    public SettingsViewModel(
        INavigationService navigationService,
        ISettingsService settings,
        ICommandBinding commandBinding)
    {
        _navigationService = navigationService;
        _settings = settings;
        _commandBinding = commandBinding;

        CurrentApplicationTheme = _settings.Settings.Theme;

        Connections = _settings.Settings.Connections;
        Connections.CollectionChanged += OnCollectionChanged;
    }

    public void UpdateConfigFile()
    {
        _settings.Save();
    }

    public void OnNavigatedTo()
    {
        if (!_isInitialized)
        {
            InitializeViewModel();
        }
    }

    public void OnNavigatedFrom()
    {

    }

    private static void OnCurrentApplicationThemeChanged(ApplicationTheme newValue)
    {
        ApplicationThemeManager.Apply(newValue, WindowBackdropType.Mica, true);
    }

    private void InitializeViewModel()
    {
        CurrentApplicationTheme = ApplicationThemeManager.GetAppTheme();
        AppVersion = $"{GetAssemblyVersion()}";

        ApplicationThemeManager.Changed += OnThemeChanged;

        _isInitialized = true;
    }

    private void OnThemeChanged(ApplicationTheme currentApplicationTheme, Color systemAccent)
    {
        if (CurrentApplicationTheme != currentApplicationTheme)
        {
            CurrentApplicationTheme = currentApplicationTheme;
        }
    }

    private static string GetAssemblyVersion()
    {
        return Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? string.Empty;
    }

    private void OnCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(IsEmpty));
    }

    public IAsyncRelayCommand AddConnectionCommand => _commandBinding.AddConnectionCommand;

    public IAsyncRelayCommand RemoveConnectionCommand => _commandBinding.RemoveConnectionCommand;
}