using EntityGenerator.Core;
using EntityGenerator.Core.Generator.Options;
using EntityGenerator.ViewModels;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace EntityGenerator.Views.Windows;

public partial class GenerateWindow : FluentWindow
{
    public GenerateWindow()
    {
        ViewModel = AppCore.GetRequiredService<GenerateWindowViewModel>();
        DataContext = this;

        InitializeComponent();
    }

    public GenerateWindowViewModel ViewModel { get; set; }

    private async void OnEnsureGenerate(object sender, RoutedEventArgs e)
    {
        if (Validation.GetHasError(NamespaceTextBox) ||
            string.IsNullOrWhiteSpace(NamespaceTextBox.Text))
        {
            var messageBox = new Wpf.Ui.Controls.MessageBox
            {
                Title = "生成配置",
                Content = "实体的命名空间是必填项",
                CloseButtonText = "确定"
            };

            await messageBox.ShowDialogAsync(true, AppCore.StoppingToken);

            return;
        }

        if (ProviderType.SelectedValue is DatabaseDriverProviderType.EntityFrameworkCore && (
            Validation.GetHasError(EntityConfigurationNamespaceTextBox) ||
            string.IsNullOrWhiteSpace(EntityConfigurationNamespaceTextBox.Text)))
        {
            var messageBox = new Wpf.Ui.Controls.MessageBox
            {
                Title = "生成配置",
                Content = "实体配置的命名空间是必填项",
                CloseButtonText = "确定"
            };

            await messageBox.ShowDialogAsync(true, AppCore.StoppingToken);

            return;
        }

        DialogResult = ViewModel.EnsureGenerate();

        Close();
    }
}

public class NotEmptyValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        return string.IsNullOrWhiteSpace(value.ToString())
            ? new ValidationResult(false, "字段不能为空")
            : ValidationResult.ValidResult;
    }
}