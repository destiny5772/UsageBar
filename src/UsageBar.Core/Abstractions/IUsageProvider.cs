using UsageBar.Core.Models;

namespace UsageBar.Core.Abstractions;

public interface IUsageProvider
{
    string ProviderId { get; }

    Task<UsageSnapshot> FetchAsync(CancellationToken cancellationToken);
}
