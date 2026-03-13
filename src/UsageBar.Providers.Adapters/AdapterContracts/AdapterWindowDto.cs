namespace UsageBar.Providers.Adapters.AdapterContracts;

public sealed class AdapterWindowDto
{
    public string Key { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public string ShortLabel { get; init; } = string.Empty;

    public double UsedPercent { get; init; }

    public DateTimeOffset? ResetsAt { get; init; }

    public string? ResetDescription { get; init; }

    public int SummaryPriority { get; init; }

    public int DetailOrder { get; init; }
}
