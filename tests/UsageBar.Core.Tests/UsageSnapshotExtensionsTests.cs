using UsageBar.Core.Diagnostics;
using UsageBar.Core.Formatting;
using UsageBar.Core.Models;

namespace UsageBar.Core.Tests;

[TestClass]
public sealed class UsageSnapshotExtensionsTests
{
    [TestMethod]
    public void GetSummaryWindows_OrdersByPriorityAndDetailOrder()
    {
        var snapshot = new UsageSnapshot(
            "gemini",
            "Gemini Code Assist",
            "sample",
            DateTimeOffset.Parse("2026-03-13T15:34:13+08:00"),
            [
                new UsageWindow("flash", "Flash", "Flash", 0.8, null, null, 1, 2),
                new UsageWindow("pro", "Pro", "Pro", 0, null, null, 0, 1),
                new UsageWindow("lite", "Flash Lite", "Lite", 0.2, null, null, 1, 0),
                new UsageWindow("preview", "Preview", "Prev", 0.8, null, null, 2, 0)
            ],
            null,
            ProviderDiagnostics.Ok("loaded"));

        var summary = snapshot.GetSummaryWindows();

        CollectionAssert.AreEqual(
            new[] { "pro", "lite", "flash" },
            summary.Select(window => window.Key).ToArray());
    }

    [TestMethod]
    public void PercentText_FormatsWithOneDecimalPlace()
    {
        var window = new UsageWindow("primary", "Primary 5h", "5h", 40, null, null, 0, 0);

        Assert.AreEqual("40.0%", window.PercentText);
    }
}
