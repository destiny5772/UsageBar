namespace UsageBar.Core.Models;

public sealed record ProviderCardState(
    UsageSnapshot Snapshot,
    IReadOnlyList<UsageWindow> SummaryWindows)
{
    public string ProviderId => Snapshot.ProviderId;
}
