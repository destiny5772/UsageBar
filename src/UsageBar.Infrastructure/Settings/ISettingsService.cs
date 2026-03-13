namespace UsageBar.Infrastructure.Settings;

public interface ISettingsService
{
    AppSettings Settings { get; }

    event EventHandler? SettingsChanged;

    Task LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(CancellationToken cancellationToken = default);
}
