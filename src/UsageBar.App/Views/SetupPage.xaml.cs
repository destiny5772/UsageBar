using Microsoft.UI.Xaml.Controls;
using UsageBar.App.ViewModels;

namespace UsageBar.App.Views;

public sealed partial class SetupPage : Page
{
    public SetupViewModel? ViewModel
    {
        get => (SetupViewModel?)DataContext;
        set => DataContext = value;
    }

    public SetupPage()
    {
        InitializeComponent();
    }
}
