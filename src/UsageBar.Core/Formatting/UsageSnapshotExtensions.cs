using UsageBar.Core.Models;

namespace UsageBar.Core.Formatting;

public static class UsageSnapshotExtensions
{
    public static IReadOnlyList<UsageWindow> GetSummaryWindows(this UsageSnapshot snapshot, int maxCount = 3) =>
        snapshot.Windows
            .OrderBy(window => window.SummaryPriority)
            .ThenBy(window => window.DetailOrder)
            .Take(maxCount)
            .ToArray();
}
