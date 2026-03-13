using UsageBar.Core.Abstractions;
using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;

namespace UsageBar.Providers.Adapters;

public sealed class ClaudeZhipuProvider : IUsageProvider, IProviderDiagnostics
{
    private readonly NodeAdapterHost _host;

    public ClaudeZhipuProvider(NodeAdapterHost? host = null)
    {
        _host = host ?? new NodeAdapterHost();
    }

    public string ProviderId => "claude-zhipu";

    public Task<ProviderDiagnostics> CheckAsync(CancellationToken cancellationToken) =>
        _host.CheckAsync(ProviderId, "claude-zhipu", cancellationToken);

    public Task<UsageSnapshot> FetchAsync(CancellationToken cancellationToken) =>
        _host.FetchAsync(ProviderId, "claude-zhipu", cancellationToken);
}
