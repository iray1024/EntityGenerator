using EntityGenerator.Core.Framework.Attributes;
using System.Windows.Controls;

namespace EntityGenerator.Views.Pages;

[Inject]
public partial class EmptyPage : Page
{
    public EmptyPage()
    {
        InitializeComponent();
    }
}