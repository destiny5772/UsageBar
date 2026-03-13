namespace UsageBar.Core.Diagnostics;

public sealed record ProviderDiagnostics(
    bool IsAvailable,
    DiagnosticSeverity Severity,
    string Message,
    IReadOnlyList<DiagnosticAction>? Actions = null)
{
    public static ProviderDiagnostics Ok(string message) =>
        new(true, DiagnosticSeverity.Info, message);

    public static ProviderDiagnostics Warning(string message, params DiagnosticAction[] actions) =>
        new(false, DiagnosticSeverity.Warning, message, actions);

    public static ProviderDiagnostics Error(string message, params DiagnosticAction[] actions) =>
        new(false, DiagnosticSeverity.Error, message, actions);
}
