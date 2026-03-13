using UsageBar.Core.Diagnostics;

namespace UsageBar.Core.Abstractions;

public interface IProviderDiagnostics
{
    string ProviderId { get; }

    Task<ProviderDiagnostics> CheckAsync(CancellationToken cancellationToken);
}
