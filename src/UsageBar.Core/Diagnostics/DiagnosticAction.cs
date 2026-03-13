namespace UsageBar.Core.Diagnostics;

public sealed record DiagnosticAction(
    string Label,
    string? Description = null,
    string? Command = null);
