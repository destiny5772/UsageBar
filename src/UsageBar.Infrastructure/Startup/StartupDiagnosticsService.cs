using UsageBar.Core.Abstractions;

namespace UsageBar.Infrastructure.Startup;

public sealed class StartupDiagnosticsService
{
    private readonly IReadOnlyList<IProviderDiagnostics> _providers;

    public StartupDiagnosticsService(IEnumerable<IProviderDiagnostics> providers)
    {
        _providers = providers.ToArray();
    }

    public async Task<StartupDiagnosticsReport> CheckAsync(CancellationToken cancellationToken = default)
    {
        var diagnostics = new List<Core.Diagnostics.ProviderDiagnostics>();
        foreach (var provider in _providers)
        {
            diagnostics.Add(await provider.CheckAsync(cancellationToken));
        }

        return new StartupDiagnosticsReport(diagnostics);
    }
}
