using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Models;
using EntityGenerator.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace EntityGenerator.Views.Pages;

[Inject]
public partial class DatabasePage : Page, Wpf.Ui.Abstractions.Controls.INavigationAware
{
    private CancellationTokenSource _cancellationTokenSource = new();

    public DatabasePage()
    {
        var vm = AppCore.GetRequiredService<DatabasePageViewModel>();

        ViewModel = vm;
        DataContext = this;

        InitializeComponent();

        ViewModel.SchemaLoaded += OnSchemaLoaded;
    }

    public DatabasePageViewModel ViewModel { get; set; }

    private async void OnSchemaMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.Source is TextBlock { DataContext: SchemaModel model })
        {
            await _cancellationTokenSource.CancelAsync();
            _cancellationTokenSource = new();
            FilterBox.Clear();

            await ViewModel.LoadTablesAsync(model, _cancellationTokenSource.Token);

            AllCheckBox.IsChecked = false;
        }
    }

    private async void OnGenerateButtonClick(object sender, RoutedEventArgs e)
    {
        await ViewModel.Generate();
    }

    private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
    {
        if (e.Source is Wpf.Ui.Controls.TextBox textBox)
        {
            ViewModel.FilterText = textBox.Text;

            var view = ViewModel.TablesView.Cast<TableModel>();
            if (view.All(x => x.IsSelected))
            {
                AllCheckBox.IsChecked = true;
                ViewModel.CanGenerate = true;
            }
            else if (view.All(x => !x.IsSelected))
            {
                AllCheckBox.IsChecked = false;
                ViewModel.CanGenerate = false;
            }
            else
            {
                AllCheckBox.IsChecked = null;
                ViewModel.CanGenerate = true;
            }
        }
    }

    private void OnAllCheckBoxClick(object sender, RoutedEventArgs e)
    {
        var view = ViewModel.TablesView.Cast<TableModel>();

        if (view.All(x => x.IsSelected))
        {
            foreach (var item in view)
            {
                item.IsSelected = false;
            }

            AllCheckBox.IsChecked = false;
        }
        else
        {
            foreach (var item in view)
            {
                item.IsSelected = true;
            }

            AllCheckBox.IsChecked = true;
            ViewModel.CanGenerate = true;
        }

        ViewModel.TablesView.Refresh();
    }

    private void OnSchemaLoaded(object? sender, EventArgs e)
    {
        root.Visibility = Visibility.Visible;
    }

    Task Wpf.Ui.Abstractions.Controls.INavigationAware.OnNavigatedToAsync()
    {
        root.Visibility = Visibility.Hidden;
        AllCheckBox.IsChecked = false;

        return Task.CompletedTask;
    }

    Task Wpf.Ui.Abstractions.Controls.INavigationAware.OnNavigatedFromAsync()
    {
        return Task.CompletedTask;
    }
}