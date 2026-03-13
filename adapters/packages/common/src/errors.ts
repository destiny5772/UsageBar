import type { AdapterDiagnostics, AdapterResponse } from "./contract.js";

export function failureResponse(
  provider: string,
  message: string,
  error?: unknown,
): AdapterResponse {
  const detail = error instanceof Error ? error.message : String(error ?? "");
  const diagnostics: AdapterDiagnostics = {
    isAvailable: false,
    severity: "Error",
    message,
  };

  return {
    provider,
    fetchedAt: new Date().toISOString(),
    windows: [],
    error: detail || message,
    diagnostics,
  };
}
