using UsageBar.Core.Abstractions;
using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;

namespace UsageBar.Providers.Codex;

public sealed class CodexProvider : IUsageProvider, IProviderDiagnostics
{
    private readonly CodexSessionReader _reader;

    public CodexProvider(CodexSessionReader? reader = null)
    {
        _reader = reader ?? new CodexSessionReader();
    }

    public string ProviderId => "codex";

    public Task<ProviderDiagnostics> CheckAsync(CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_reader.SessionsRoot))
        {
            return Task.FromResult(ProviderDiagnostics.Warning(
                "Codex session directory not found",
                new DiagnosticAction("Open path", _reader.SessionsRoot)));
        }

        return Task.FromResult(ProviderDiagnostics.Ok("Codex session directory found"));
    }

    public Task<UsageSnapshot> FetchAsync(CancellationToken cancellationToken)
    {
        var record = _reader.ReadLatest();
        if (record is null)
        {
            return Task.FromResult(UsageSnapshot.Empty(
                ProviderId,
                ProviderDiagnostics.Warning("No Codex rate limit records found"),
                "No rate limit record found"));
        }

        return Task.FromResult(CodexSnapshotMapper.Map(record));
    }
}
