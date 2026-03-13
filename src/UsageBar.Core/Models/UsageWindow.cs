namespace UsageBar.Core.Models;

public sealed record UsageWindow(
    string Key,
    string Label,
    string ShortLabel,
    double UsedPercent,
    DateTimeOffset? ResetsAt,
    string? ResetDescription,
    int SummaryPriority,
    int DetailOrder)
{
    public string PercentText => $"{UsedPercent:F1}%";
}
