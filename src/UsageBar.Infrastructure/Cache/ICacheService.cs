using UsageBar.Core.Models;

namespace UsageBar.Infrastructure.Cache;

public interface ICacheService
{
    IReadOnlyDictionary<string, UsageSnapshot> Items { get; }

    Task LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(IEnumerable<UsageSnapshot> snapshots, CancellationToken cancellationToken = default);
}
