using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UsageBar.Core.Abstractions;
using UsageBar.Core.Formatting;
using UsageBar.Core.Models;
using UsageBar.Infrastructure.Cache;
using UsageBar.Infrastructure.Settings;

namespace UsageBar.App.ViewModels;

public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly IReadOnlyDictionary<string, IUsageProvider> _providersById;
    private readonly ISettingsService _settingsService;
    private readonly ICacheService _cacheService;
    private PeriodicTimer? _timer;
    private CancellationTokenSource? _timerCts;

    [ObservableProperty]
    private ObservableCollection<ProviderCardState> _providers = [];

    [ObservableProperty]
    private string _lastUpdatedText = "Never updated";

    [ObservableProperty]
    private bool _isLoading;

    public MainViewModel(
        IEnumerable<IUsageProvider> providers,
        ISettingsService settingsService,
        ICacheService cacheService)
    {
        _providersById = providers.ToDictionary(provider => provider.ProviderId, StringComparer.OrdinalIgnoreCase);
        _settingsService = settingsService;
        _cacheService = cacheService;
    }

    public Task InitializeAsync()
    {
        LoadSnapshots(_cacheService.Items.Values);
        return Task.CompletedTask;
    }

    public async Task StartAsync()
    {
        await RefreshAsync();

        _timerCts = new CancellationTokenSource();
        _timer = new PeriodicTimer(TimeSpan.FromSeconds(_settingsService.Settings.RefreshIntervalSeconds));
        _ = RunTimerAsync(_timerCts.Token);
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (IsLoading)
        {
            return;
        }

        IsLoading = true;
        try
        {
            var enabled = _settingsService.Settings.Providers
                .Where(provider => provider.IsEnabled)
                .OrderBy(provider => provider.Order)
                .ToArray();

            var tasks = enabled
                .Where(setting => _providersById.ContainsKey(setting.Id))
                .Select(async setting => await _providersById[setting.Id].FetchAsync(CancellationToken.None))
                .ToArray();

            var snapshots = await Task.WhenAll(tasks);
            LoadSnapshots(snapshots);
            await _cacheService.SaveAsync(snapshots);
            LastUpdatedText = $"Updated {DateTimeOffset.Now:HH:mm:ss}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public UsageSnapshot? FindSnapshot(string providerId) =>
        Providers.FirstOrDefault(item => item.ProviderId.Equals(providerId, StringComparison.OrdinalIgnoreCase))?.Snapshot;

    private void LoadSnapshots(IEnumerable<UsageSnapshot> snapshots)
    {
        var orderedProviders = _settingsService.Settings.Providers
            .OrderBy(setting => setting.Order)
            .Select(setting => snapshots.FirstOrDefault(snapshot => snapshot.ProviderId.Equals(setting.Id, StringComparison.OrdinalIgnoreCase)))
            .Where(snapshot => snapshot is not null)
            .Cast<UsageSnapshot>()
            .Select(snapshot => new ProviderCardState(snapshot, snapshot.GetSummaryWindows()))
            .ToArray();

        Providers = new ObservableCollection<ProviderCardState>(orderedProviders);
    }

    private async Task RunTimerAsync(CancellationToken cancellationToken)
    {
        if (_timer is null)
        {
            return;
        }

        try
        {
            while (await _timer.WaitForNextTickAsync(cancellationToken))
            {
                await RefreshAsync();
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        _timerCts?.Cancel();
        _timerCts?.Dispose();
        _timer?.Dispose();
    }
}
