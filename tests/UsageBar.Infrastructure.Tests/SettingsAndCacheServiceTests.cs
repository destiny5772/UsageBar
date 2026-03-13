using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;
using UsageBar.Infrastructure.Cache;
using UsageBar.Infrastructure.Settings;

namespace UsageBar.Infrastructure.Tests;

[TestClass]
public sealed class SettingsAndCacheServiceTests
{
    [TestMethod]
    public async Task LoadAsync_CreatesDefaultSettingsFile()
    {
        var root = CreateTempDirectory();
        try
        {
            var service = new SettingsService(root);

            await service.LoadAsync();

            Assert.AreEqual(300, service.Settings.RefreshIntervalSeconds);
            Assert.AreEqual(3, service.Settings.Providers.Count);
            Assert.IsTrue(File.Exists(Path.Combine(root, "settings.json")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public async Task SaveAsync_AndLoadAsync_RoundTripsSnapshots()
    {
        var root = CreateTempDirectory();
        try
        {
            var snapshot = new UsageSnapshot(
                "codex",
                "plus",
                "local sessions",
                DateTimeOffset.Parse("2026-03-13T18:42:16+08:00"),
                [
                    new UsageWindow("primary", "Primary 5h", "5h", 0, DateTimeOffset.Parse("2026-03-13T18:42:16+08:00"), "2026-03-13 18:42:16 +08:00", 0, 0)
                ],
                null,
                ProviderDiagnostics.Ok("cached"));

            var writer = new CacheService(root);
            await writer.SaveAsync([snapshot]);

            var reader = new CacheService(root);
            await reader.LoadAsync();

            Assert.AreEqual(1, reader.Items.Count);
            Assert.IsTrue(reader.Items.TryGetValue("codex", out var restored));
            Assert.AreEqual("plus", restored!.Identity);
            Assert.AreEqual(0d, restored.Windows[0].UsedPercent);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "UsageBar.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
