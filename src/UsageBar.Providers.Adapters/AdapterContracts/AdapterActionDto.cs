namespace UsageBar.Providers.Adapters.AdapterContracts;

public sealed class AdapterActionDto
{
    public string Label { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Command { get; init; }
}
