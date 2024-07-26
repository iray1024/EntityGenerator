using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Models;
using EntityGenerator.ViewModels;
using SqlSugar;
using System.Windows;
using System.Windows.Controls;

namespace EntityGenerator.Views.Pages;

[Inject]
public partial class DatabasePage : Page
{
    public DatabasePage()
    {
        var vm = AppCore.GetRequiredService<DatabasePageViewModel>();

        ViewModel = vm;
        DataContext = this;

        InitializeComponent();
    }

    public DatabasePageViewModel ViewModel { get; set; }

    private async void TextBlock_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.Source is TextBlock { DataContext: SchemaModel model })
        {
            FilterBox.Clear();

            await ViewModel.LoadTableMetadata(model);
        }
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            AppCore.Loading();

            await Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                var tables = ViewModel.Tables.Where(x => x.IsSelected).ToList();

                foreach (var table in tables)
                {
                    await ViewModel.LoadColumnMetadata(table);
                }

                await DatabasePageViewModel.Generate(tables);
            });
        }
        finally
        {
            AppCore.Loaded();
        }
    }

    private void OnTableAllChecked(object sender, RoutedEventArgs e)
    {
        foreach (var item in ViewModel.Tables)
        {
            item.IsSelected = true;
        }
    }

    private void OnTableAllUnChecked(object sender, RoutedEventArgs e)
    {
        foreach (var item in ViewModel.Tables)
        {
            item.IsSelected = false;
        }
    }

    private void FilterBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (e.Source is Wpf.Ui.Controls.TextBox textBox)
        {
            ViewModel.FilterText = textBox.Text;
        }
    }
}