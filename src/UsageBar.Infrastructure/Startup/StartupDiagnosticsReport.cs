using UsageBar.Core.Diagnostics;

namespace UsageBar.Infrastructure.Startup;

public sealed record StartupDiagnosticsReport(
    IReadOnlyList<ProviderDiagnostics> ProviderDiagnostics)
{
    public bool AnyAvailable => ProviderDiagnostics.Any(item => item.IsAvailable);
}
