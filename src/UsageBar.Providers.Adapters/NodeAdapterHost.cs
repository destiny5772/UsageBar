using System.Text.Json;
using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;
using UsageBar.Infrastructure.Process;
using UsageBar.Providers.Adapters.AdapterContracts;

namespace UsageBar.Providers.Adapters;

public sealed class NodeAdapterHost
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IProcessRunner _processRunner;
    private readonly string _repoRoot;

    public NodeAdapterHost(IProcessRunner? processRunner = null, string? repoRoot = null)
    {
        _processRunner = processRunner ?? new ProcessRunner();
        _repoRoot = repoRoot ?? ResolveRepositoryRoot();
    }

    public string ResolveEntryPath(string packageName)
    {
        var copiedPath = Path.Combine(AppContext.BaseDirectory, "Adapters", packageName, "index.js");
        if (File.Exists(copiedPath))
        {
            return copiedPath;
        }

        return Path.Combine(_repoRoot, "adapters", "packages", packageName, "dist", "index.js");
    }

    public async Task<ProviderDiagnostics> CheckAsync(string providerId, string packageName, CancellationToken cancellationToken)
    {
        var entryPath = ResolveEntryPath(packageName);
        if (!File.Exists(entryPath))
        {
            return ProviderDiagnostics.Error(
                $"{providerId} adapter output not found",
                new DiagnosticAction("Build adapters", "Run npm run build in adapters workspace", "npm run build"));
        }

        var result = await _processRunner.RunAsync(
            "node",
            $"\"{entryPath}\" --self-test",
            workingDirectory: _repoRoot,
            timeout: TimeSpan.FromSeconds(20),
            cancellationToken: cancellationToken);

        if (!result.IsSuccess)
        {
            return ProviderDiagnostics.Error(
                $"{providerId} adapter self-test failed",
                new DiagnosticAction("Check stderr", result.StandardError));
        }

        return ProviderDiagnostics.Ok($"{providerId} adapter is available");
    }

    public async Task<UsageSnapshot> FetchAsync(string providerId, string packageName, CancellationToken cancellationToken)
    {
        var entryPath = ResolveEntryPath(packageName);
        var result = await _processRunner.RunAsync(
            "node",
            $"\"{entryPath}\" --json",
            workingDirectory: _repoRoot,
            timeout: TimeSpan.FromSeconds(30),
            cancellationToken: cancellationToken);

        if (!result.IsSuccess)
        {
            return UsageSnapshot.Empty(
                providerId,
                ProviderDiagnostics.Error($"{providerId} adapter execution failed"),
                string.IsNullOrWhiteSpace(result.StandardError) ? result.StandardOutput : result.StandardError);
        }

        AdapterResponseDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<AdapterResponseDto>(result.StandardOutput, JsonOptions);
        }
        catch (JsonException)
        {
            return UsageSnapshot.Empty(
                providerId,
                ProviderDiagnostics.Error($"{providerId} adapter returned invalid JSON"),
                result.StandardOutput);
        }

        if (dto is null)
        {
            return UsageSnapshot.Empty(
                providerId,
                ProviderDiagnostics.Error($"{providerId} adapter returned invalid JSON"),
                result.StandardOutput);
        }

        return new UsageSnapshot(
            dto.Provider,
            dto.Identity,
            dto.Source,
            dto.FetchedAt,
            dto.Windows
                .Select(window => new UsageWindow(
                    window.Key,
                    window.Label,
                    window.ShortLabel,
                    window.UsedPercent,
                    window.ResetsAt,
                    window.ResetDescription,
                    window.SummaryPriority,
                    window.DetailOrder))
                .ToArray(),
            dto.Error,
            MapDiagnostics(dto.Diagnostics));
    }

    private static ProviderDiagnostics MapDiagnostics(AdapterDiagnosticsDto diagnostics)
    {
        var severity = diagnostics.Severity.ToLowerInvariant() switch
        {
            "fatal" => DiagnosticSeverity.Fatal,
            "error" => DiagnosticSeverity.Error,
            "warning" => DiagnosticSeverity.Warning,
            _ => DiagnosticSeverity.Info
        };

        return new ProviderDiagnostics(
            diagnostics.IsAvailable,
            severity,
            diagnostics.Message,
            diagnostics.Actions
                .Select(action => new DiagnosticAction(action.Label, action.Description, action.Command))
                .ToArray());
    }

    private static string ResolveRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "UsageBar.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return Environment.CurrentDirectory;
    }
}
