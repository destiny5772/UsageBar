export type DiagnosticSeverity = "Info" | "Warning" | "Error" | "Fatal";

export interface AdapterAction {
  label: string;
  description?: string;
  command?: string;
}

export interface AdapterDiagnostics {
  isAvailable: boolean;
  severity: DiagnosticSeverity;
  message: string;
  actions?: AdapterAction[];
}

export interface AdapterWindow {
  key: string;
  label: string;
  shortLabel: string;
  usedPercent: number;
  resetsAt?: string;
  resetDescription?: string;
  summaryPriority: number;
  detailOrder: number;
}

export interface AdapterResponse {
  provider: string;
  identity?: string;
  source?: string;
  fetchedAt: string;
  windows: AdapterWindow[];
  error?: string;
  diagnostics: AdapterDiagnostics;
}
