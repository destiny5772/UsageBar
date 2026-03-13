using UsageBar.Core.Diagnostics;
using UsageBar.Infrastructure.Process;
using UsageBar.Providers.Adapters;

namespace UsageBar.Providers.Adapters.Tests;

[TestClass]
public sealed class NodeAdapterHostTests
{
    [TestMethod]
    public async Task CheckAsync_ReturnsErrorWhenBuiltAdapterIsMissing()
    {
        var root = CreateTempDirectory();
        try
        {
            var host = new NodeAdapterHost(new FakeProcessRunner(), root);

            var diagnostics = await host.CheckAsync("gemini", "gemini", CancellationToken.None);

            Assert.IsFalse(diagnostics.IsAvailable);
            Assert.AreEqual(DiagnosticSeverity.Error, diagnostics.Severity);
            Assert.AreEqual("Build adapters", diagnostics.Actions![0].Label);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public async Task FetchAsync_MapsAdapterJsonIntoUsageSnapshot()
    {
        var root = CreateTempDirectory();
        try
        {
            var distDirectory = Path.Combine(root, "adapters", "packages", "gemini", "dist");
            Directory.CreateDirectory(distDirectory);
            File.WriteAllText(Path.Combine(distDirectory, "index.js"), string.Empty);

            const string json = """
            {
              "provider": "gemini",
              "identity": "Gemini Code Assist in Google One AI Pro",
              "source": "gemini-cli quota",
              "fetchedAt": "2026-03-13T15:34:13+08:00",
              "windows": [
                {
                  "key": "gemini-2.5-flash",
                  "label": "gemini-2.5-flash",
                  "shortLabel": "Flash",
                  "usedPercent": 0.8,
                  "resetsAt": "2026-03-14T10:34:13+08:00",
                  "resetDescription": "2026-03-14 10:34:13 +08:00",
                  "summaryPriority": 1,
                  "detailOrder": 1
                }
              ],
              "error": null,
              "diagnostics": {
                "isAvailable": true,
                "severity": "Info",
                "message": "Gemini quota loaded",
                "actions": []
              }
            }
            """;

            var host = new NodeAdapterHost(new FakeProcessRunner(new ProcessResult(0, json, string.Empty)), root);
            var snapshot = await host.FetchAsync("gemini", "gemini", CancellationToken.None);

            Assert.AreEqual("gemini", snapshot.ProviderId);
            Assert.AreEqual("Gemini Code Assist in Google One AI Pro", snapshot.Identity);
            Assert.AreEqual(1, snapshot.Windows.Count);
            Assert.AreEqual(0.8d, snapshot.Windows[0].UsedPercent);
            Assert.AreEqual(DiagnosticSeverity.Info, snapshot.Diagnostics.Severity);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public async Task FetchAsync_ReturnsEmptySnapshotWhenJsonIsInvalid()
    {
        var root = CreateTempDirectory();
        try
        {
            var host = new NodeAdapterHost(new FakeProcessRunner(new ProcessResult(0, "{invalid", string.Empty)), root);

            var snapshot = await host.FetchAsync("claude-zhipu", "claude-zhipu", CancellationToken.None);

            Assert.AreEqual("claude-zhipu", snapshot.ProviderId);
            Assert.AreEqual(0, snapshot.Windows.Count);
            Assert.IsFalse(snapshot.Diagnostics.IsAvailable);
            Assert.IsTrue(snapshot.Error!.Contains("{invalid", StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "UsageBar.Adapter.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private sealed class FakeProcessRunner : IProcessRunner
    {
        private readonly ProcessResult _result;

        public FakeProcessRunner(ProcessResult? result = null)
        {
            _result = result ?? new ProcessResult(0, string.Empty, string.Empty);
        }

        public Task<ProcessResult> RunAsync(
            string fileName,
            string arguments,
            string? workingDirectory = null,
            IReadOnlyDictionary<string, string?>? environmentVariables = null,
            TimeSpan? timeout = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_result);
    }
}
