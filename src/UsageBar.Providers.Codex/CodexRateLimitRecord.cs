namespace UsageBar.Providers.Codex;

public sealed record CodexRateLimitWindow(double UsedPercent, int WindowMinutes, DateTimeOffset? ResetsAt);

public sealed record CodexRateLimitRecord(
    CodexRateLimitWindow? Primary,
    CodexRateLimitWindow? Secondary,
    string? PlanType,
    DateTimeOffset CapturedAt);
