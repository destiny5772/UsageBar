using UsageBar.Core.Diagnostics;

namespace UsageBar.Core.Models;

public sealed record UsageSnapshot(
    string ProviderId,
    string? Identity,
    string? Source,
    DateTimeOffset FetchedAt,
    IReadOnlyList<UsageWindow> Windows,
    string? Error,
    ProviderDiagnostics Diagnostics)
{
    public bool HasError => !string.IsNullOrWhiteSpace(Error);

    public static UsageSnapshot Empty(
        string providerId,
        ProviderDiagnostics diagnostics,
        string? error = null) =>
        new(
            providerId,
            null,
            null,
            DateTimeOffset.Now,
            Array.Empty<UsageWindow>(),
            error,
            diagnostics);
}
