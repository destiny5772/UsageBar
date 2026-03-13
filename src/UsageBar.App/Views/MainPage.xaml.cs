using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using UsageBar.App.Controls;
using UsageBar.App.ViewModels;
using UsageBar.Core.Models;

namespace UsageBar.App.Views;

public sealed partial class MainPage : Page
{
    public event EventHandler? SettingsRequested;
    public event EventHandler<UsageSnapshot>? ProviderDetailRequested;

    public MainViewModel ViewModel { get; }

    public MainPage()
    {
        InitializeComponent();
        ViewModel = App.Services.GetRequiredService<MainViewModel>();
        DataContext = ViewModel;
    }

    private void OnCardLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is ProviderCard card)
        {
            card.CardClicked -= OnCardClicked;
            card.CardClicked += OnCardClicked;
        }
    }

    private void OnCardClicked(object? sender, UsageSnapshot snapshot)
    {
        ProviderDetailRequested?.Invoke(this, snapshot);
    }

    private async void OnRefreshClicked(object sender, RoutedEventArgs e)
    {
        await ViewModel.RefreshAsync();
    }

    private void OnSettingsClicked(object sender, RoutedEventArgs e)
    {
        SettingsRequested?.Invoke(this, EventArgs.Empty);
    }
}
