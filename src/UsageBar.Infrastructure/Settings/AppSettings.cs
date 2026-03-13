namespace UsageBar.Infrastructure.Settings;

public sealed class AppSettings
{
    public int RefreshIntervalSeconds { get; set; } = 300;

    public AppThemePreference Theme { get; set; } = AppThemePreference.System;

    public bool LaunchDiagnosticsWhenUnavailable { get; set; } = true;

    public List<ProviderSettings> Providers { get; init; } =
    [
        new() { Id = "codex", Order = 0 },
        new() { Id = "claude-zhipu", Order = 1 },
        new() { Id = "gemini", Order = 2 }
    ];
}
