using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using UsageBar.App.ViewModels;
using UsageBar.Core.Models;

namespace UsageBar.App.Views;

public sealed partial class ProviderDetailPage : Page
{
    public event EventHandler? BackRequested;

    private readonly ProviderDetailViewModel _viewModel;

    public ProviderDetailPage()
    {
        InitializeComponent();
        _viewModel = App.Services.GetRequiredService<ProviderDetailViewModel>();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is not UsageSnapshot snapshot)
        {
            return;
        }

        _viewModel.Load(snapshot);
        TitleText.Text = snapshot.ProviderId;
        WindowsItemsControl.ItemsSource = snapshot.Windows;
    }

    private void OnBackClicked(object sender, RoutedEventArgs e)
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}
