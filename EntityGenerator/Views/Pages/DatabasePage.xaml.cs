using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.ViewModels;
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
}