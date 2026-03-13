namespace UsageBar.Providers.Adapters.AdapterContracts;

public sealed class AdapterResponseDto
{
    public string Provider { get; init; } = string.Empty;

    public string? Identity { get; init; }

    public string? Source { get; init; }

    public DateTimeOffset FetchedAt { get; init; } = DateTimeOffset.Now;

    public List<AdapterWindowDto> Windows { get; init; } = [];

    public string? Error { get; init; }

    public AdapterDiagnosticsDto Diagnostics { get; init; } = new();
}
