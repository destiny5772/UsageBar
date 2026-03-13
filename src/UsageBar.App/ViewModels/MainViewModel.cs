using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UsageBar.Core.Abstractions;
using UsageBar.Core.Diagnostics;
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
    private PeriodicTimer? _tickTimer;
    private CancellationTokenSource? _tickCts;
    private DateTimeOffset? _lastRefreshedAt;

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
                .Select(setting => FetchSnapshotSafeAsync(setting.Id, _providersById[setting.Id], CancellationToken.None))
                .ToArray();

            var snapshots = await Task.WhenAll(tasks);
            LoadSnapshots(snapshots);
            await _cacheService.SaveAsync(snapshots);
            _lastRefreshedAt = DateTimeOffset.Now;
            UpdateElapsedText();
            RestartTickTimer();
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
        var snapshotMap = snapshots.ToDictionary(snapshot => snapshot.ProviderId, StringComparer.OrdinalIgnoreCase);

        var orderedProviders = _settingsService.Settings.Providers
            .Where(setting => setting.IsEnabled)
            .OrderBy(setting => setting.Order)
            .Select(setting => snapshotMap.TryGetValue(setting.Id, out var snapshot)
                ? snapshot
                : CreatePlaceholderSnapshot(setting.Id))
            .Select(snapshot => new ProviderCardState(snapshot, snapshot.GetSummaryWindows()))
            .ToArray();

        Providers = new ObservableCollection<ProviderCardState>(orderedProviders);
    }

    private static async Task<UsageSnapshot> FetchSnapshotSafeAsync(
        string providerId,
        IUsageProvider provider,
        CancellationToken cancellationToken)
    {
        try
        {
            return await provider.FetchAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            return UsageSnapshot.Empty(
                providerId,
                ProviderDiagnostics.Error($"{providerId} refresh failed"),
                ex.Message);
        }
    }

    private static UsageSnapshot CreatePlaceholderSnapshot(string providerId) =>
        UsageSnapshot.Empty(
            providerId,
            ProviderDiagnostics.Warning("Waiting for first refresh"),
            "Waiting for first refresh");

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

    private void UpdateElapsedText()
    {
        if (_lastRefreshedAt is null)
        {
            LastUpdatedText = "Never updated";
            return;
        }

        var minutes = (int)(DateTimeOffset.Now - _lastRefreshedAt.Value).TotalMinutes;
        LastUpdatedText = minutes switch
        {
            0 => "Updated just now",
            1 => "Updated 1 min ago",
            _ => $"Updated {minutes} mins ago"
        };
    }

    private void RestartTickTimer()
    {
        _tickCts?.Cancel();
        _tickCts?.Dispose();
        _tickCts = new CancellationTokenSource();
        _tickTimer?.Dispose();
        _tickTimer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        _ = RunTickTimerAsync(_tickCts.Token);
    }

    private async Task RunTickTimerAsync(CancellationToken cancellationToken)
    {
        if (_tickTimer is null)
        {
            return;
        }

        try
        {
            while (await _tickTimer.WaitForNextTickAsync(cancellationToken))
            {
                UpdateElapsedText();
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
        _tickCts?.Cancel();
        _tickCts?.Dispose();
        _tickTimer?.Dispose();
    }
}
