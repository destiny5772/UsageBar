namespace UsageBar.Infrastructure.Settings;

public sealed class ProviderSettings
{
    public required string Id { get; init; }

    public bool IsEnabled { get; set; } = true;

    public int Order { get; set; }
}
