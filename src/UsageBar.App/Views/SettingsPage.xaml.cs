using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using UsageBar.App.ViewModels;

namespace UsageBar.App.Views;

public sealed partial class SettingsPage : Page
{
    public event EventHandler? DiagnosticsRequested;

    public SettingsViewModel? ViewModel
    {
        get => (SettingsViewModel?)DataContext;
        set
        {
            DataContext = value;
            if (value is not null)
            {
                RefreshIntervalBox.Value = value.Settings.RefreshIntervalSeconds;
                LaunchDiagnosticsCheckBox.IsChecked = value.Settings.LaunchDiagnosticsWhenUnavailable;
                ProvidersItemsControl.ItemsSource = value.Settings.Providers.Select(provider => $"{provider.Order + 1}. {provider.Id}");
            }
        }
    }

    public SettingsPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null)
        {
            return;
        }

        ViewModel.Settings.RefreshIntervalSeconds = (int)RefreshIntervalBox.Value;
        ViewModel.Settings.LaunchDiagnosticsWhenUnavailable = LaunchDiagnosticsCheckBox.IsChecked == true;
        await ViewModel.SaveAsync();
    }

    private void OnDiagnosticsClicked(object sender, RoutedEventArgs e)
    {
        DiagnosticsRequested?.Invoke(this, EventArgs.Empty);
        App.Current.ShowSetupWindow();
    }
}
