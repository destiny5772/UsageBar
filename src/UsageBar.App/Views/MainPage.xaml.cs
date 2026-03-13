using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.ComponentModel;
using UsageBar.App.Controls;
using UsageBar.App.ViewModels;
using UsageBar.Core.Models;

namespace UsageBar.App.Views;

public sealed partial class MainPage : Page
{
    public event EventHandler? SettingsRequested;
    public event EventHandler<UsageSnapshot>? ProviderDetailRequested;
    public event EventHandler? CardsRendered;

    public MainViewModel ViewModel { get; }

    public MainPage()
    {
        InitializeComponent();
        ViewModel = App.Services.GetRequiredService<MainViewModel>();
        DataContext = ViewModel;
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        RenderProviderCards();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.Providers))
        {
            DispatcherQueue.TryEnqueue(RenderProviderCards);
        }
    }

    private void OnCardClicked(object? sender, UsageSnapshot snapshot)
    {
        ProviderDetailRequested?.Invoke(this, snapshot);
    }

    private async void OnLastUpdatedTextClicked(object sender, RoutedEventArgs e)
    {
        await ViewModel.RefreshAsync();
    }

    private void OnSettingsClicked(object sender, RoutedEventArgs e)
    {
        SettingsRequested?.Invoke(this, EventArgs.Empty);
    }

    private void RenderProviderCards()
    {
        ProvidersStackPanel.Children.Clear();

        foreach (var state in ViewModel.Providers)
        {
            var card = new ProviderCard
            {
                State = state
            };
            card.CardClicked += OnCardClicked;
            ProvidersStackPanel.Children.Add(card);
        }

        EmptyStateText.Visibility = ProvidersStackPanel.Children.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        CardsRendered?.Invoke(this, EventArgs.Empty);
    }
}
