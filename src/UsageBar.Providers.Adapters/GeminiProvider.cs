using UsageBar.Core.Abstractions;
using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;

namespace UsageBar.Providers.Adapters;

public sealed class GeminiProvider : IUsageProvider, IProviderDiagnostics
{
    private readonly NodeAdapterHost _host;

    public GeminiProvider(NodeAdapterHost? host = null)
    {
        _host = host ?? new NodeAdapterHost();
    }

    public string ProviderId => "gemini";

    public Task<ProviderDiagnostics> CheckAsync(CancellationToken cancellationToken) =>
        _host.CheckAsync(ProviderId, "gemini", cancellationToken);

    public Task<UsageSnapshot> FetchAsync(CancellationToken cancellationToken) =>
        _host.FetchAsync(ProviderId, "gemini", cancellationToken);
}
