using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UsageBar.Infrastructure.Settings;

namespace UsageBar.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private AppSettings _settings;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        _settings = settingsService.Settings;
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        await _settingsService.SaveAsync();
    }
}
