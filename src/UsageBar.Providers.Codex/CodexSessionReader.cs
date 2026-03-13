using System.Text.Json;

namespace UsageBar.Providers.Codex;

public sealed class CodexSessionReader
{
    private readonly string _sessionsRoot;

    public CodexSessionReader(string? sessionsRoot = null)
    {
        _sessionsRoot = sessionsRoot
            ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".codex",
                "sessions");
    }

    public string SessionsRoot => _sessionsRoot;

    public CodexRateLimitRecord? ReadLatest()
    {
        if (!Directory.Exists(_sessionsRoot))
        {
            return null;
        }

        foreach (var file in Directory.EnumerateFiles(_sessionsRoot, "*.jsonl", SearchOption.AllDirectories)
                     .Select(path => new FileInfo(path))
                     .OrderByDescending(file => file.LastWriteTimeUtc))
        {
            var record = TryReadFile(file.FullName);
            if (record is not null)
            {
                return record;
            }
        }

        return null;
    }

    private static CodexRateLimitRecord? TryReadFile(string path)
    {
        CodexRateLimitRecord? latest = null;

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains("\"rate_limits\"", StringComparison.Ordinal))
            {
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(line);
                if (!document.RootElement.TryGetProperty("payload", out var payload) ||
                    !payload.TryGetProperty("rate_limits", out var rateLimits) ||
                    rateLimits.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                latest = new CodexRateLimitRecord(
                    ParseWindow(rateLimits, "primary"),
                    ParseWindow(rateLimits, "secondary"),
                    rateLimits.TryGetProperty("plan_type", out var planType) ? planType.GetString() : null,
                    document.RootElement.TryGetProperty("timestamp", out var timestamp)
                        ? DateTimeOffset.Parse(timestamp.GetString()!)
                        : DateTimeOffset.Now);
            }
            catch (JsonException)
            {
                continue;
            }
        }

        return latest;
    }

    private static CodexRateLimitWindow? ParseWindow(JsonElement rateLimits, string propertyName)
    {
        if (!rateLimits.TryGetProperty(propertyName, out var window) || window.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        DateTimeOffset? resetAt = null;
        if (window.TryGetProperty("resets_at", out var resetsAtElement) &&
            resetsAtElement.ValueKind == JsonValueKind.Number &&
            resetsAtElement.TryGetInt64(out var resetsAt))
        {
            resetAt = DateTimeOffset.FromUnixTimeSeconds(resetsAt).ToLocalTime();
        }

        return new CodexRateLimitWindow(
            window.TryGetProperty("used_percent", out var usedPercent) && usedPercent.ValueKind == JsonValueKind.Number
                ? usedPercent.GetDouble()
                : 0d,
            window.TryGetProperty("window_minutes", out var windowMinutes) && windowMinutes.ValueKind == JsonValueKind.Number
                ? windowMinutes.GetInt32()
                : 0,
            resetAt);
    }
}
