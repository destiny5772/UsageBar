using UsageBar.Core.Models;

namespace UsageBar.Infrastructure.Cache;

public sealed class SnapshotCache
{
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.Now;

    public Dictionary<string, UsageSnapshot> Items { get; init; } = [];
}
