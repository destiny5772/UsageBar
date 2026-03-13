namespace UsageBar.Providers.Adapters.AdapterContracts;

public sealed class AdapterDiagnosticsDto
{
    public bool IsAvailable { get; init; }

    public string Severity { get; init; } = "Error";

    public string Message { get; init; } = string.Empty;

    public List<AdapterActionDto> Actions { get; init; } = [];
}
