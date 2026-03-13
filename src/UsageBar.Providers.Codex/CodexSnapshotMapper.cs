using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;

namespace UsageBar.Providers.Codex;

public static class CodexSnapshotMapper
{
    public static UsageSnapshot Map(CodexRateLimitRecord record)
    {
        var windows = new List<UsageWindow>();

        if (record.Primary is not null)
        {
            windows.Add(new UsageWindow(
                "primary",
                "Primary 5h",
                "5h",
                record.Primary.UsedPercent,
                record.Primary.ResetsAt,
                FormatReset(record.Primary.ResetsAt),
                0,
                0));
        }

        if (record.Secondary is not null)
        {
            windows.Add(new UsageWindow(
                "secondary",
                "Secondary 7d",
                "7d",
                record.Secondary.UsedPercent,
                record.Secondary.ResetsAt,
                FormatReset(record.Secondary.ResetsAt),
                1,
                1));
        }

        return new UsageSnapshot(
            "codex",
            record.PlanType,
            "local sessions",
            record.CapturedAt.ToLocalTime(),
            windows,
            null,
            ProviderDiagnostics.Ok("Codex session data loaded"));
    }

    private static string? FormatReset(DateTimeOffset? resetAt) =>
        resetAt?.ToString("yyyy-MM-dd HH:mm:ss zzz");
}
