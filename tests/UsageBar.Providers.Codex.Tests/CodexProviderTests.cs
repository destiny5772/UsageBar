using UsageBar.Providers.Codex;

namespace UsageBar.Providers.Codex.Tests;

[TestClass]
public sealed class CodexProviderTests
{
    [TestMethod]
    public void ReadLatest_ParsesMostRecentRateLimitRecord()
    {
        var root = CreateTempDirectory();
        try
        {
            var sessionDirectory = Path.Combine(root, "2026", "03", "13");
            Directory.CreateDirectory(sessionDirectory);
            var sessionFile = Path.Combine(sessionDirectory, "session.jsonl");

            File.WriteAllLines(sessionFile,
            [
                "{\"timestamp\":\"2026-03-13T10:40:00+08:00\",\"payload\":{\"message\":\"ignore\"}}",
                "{\"timestamp\":\"2026-03-13T10:42:16+08:00\",\"payload\":{\"rate_limits\":{\"plan_type\":\"plus\",\"primary\":{\"used_percent\":0,\"window_minutes\":300,\"resets_at\":1773408136},\"secondary\":{\"used_percent\":40,\"window_minutes\":10080,\"resets_at\":1773852421}}}}"
            ]);

            var reader = new CodexSessionReader(root);
            var record = reader.ReadLatest();

            Assert.IsNotNull(record);
            Assert.AreEqual("plus", record!.PlanType);
            Assert.AreEqual(0d, record.Primary!.UsedPercent);
            Assert.AreEqual(300, record.Primary.WindowMinutes);
            Assert.AreEqual(40d, record.Secondary!.UsedPercent);
            Assert.AreEqual(10080, record.Secondary.WindowMinutes);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public void Map_BuildsUnifiedSnapshot()
    {
        var record = new CodexRateLimitRecord(
            new CodexRateLimitWindow(1, 300, DateTimeOffset.Parse("2026-03-13T14:14:59+08:00")),
            new CodexRateLimitWindow(40, 10080, DateTimeOffset.Parse("2026-03-19T00:47:01+08:00")),
            "plus",
            DateTimeOffset.Parse("2026-03-13T10:42:16+08:00"));

        var snapshot = CodexSnapshotMapper.Map(record);

        Assert.AreEqual("codex", snapshot.ProviderId);
        Assert.AreEqual("plus", snapshot.Identity);
        Assert.AreEqual(2, snapshot.Windows.Count);
        Assert.AreEqual("5h", snapshot.Windows[0].ShortLabel);
        Assert.AreEqual("7d", snapshot.Windows[1].ShortLabel);
    }

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "UsageBar.Codex.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
