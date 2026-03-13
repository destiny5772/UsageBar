import type { AdapterResponse, AdapterWindow } from "../../common/dist/contract.js";

interface GeminiBucket {
  modelId?: string;
  remainingFraction?: number;
  resetTime?: string;
}

function getCanonicalModelId(modelId: string): string {
  return modelId.toLowerCase();
}

function getPriority(modelId: string): number {
  const lower = getCanonicalModelId(modelId);
  if (lower === "gemini-3.1-pro-preview") {
    return 0;
  }

  if (lower === "gemini-3-pro-preview") {
    return 1;
  }

  if (lower === "gemini-3-flash-preview") {
    return 2;
  }

  if (lower.includes("pro")) {
    return 10;
  }

  if (lower.includes("flash-lite")) {
    return 11;
  }

  if (lower.includes("flash")) {
    return 12;
  }

  return 99;
}

function getShortLabel(modelId: string): string {
  const lower = getCanonicalModelId(modelId);
  if (lower === "gemini-3.1-pro-preview") {
    return "3.1 pro";
  }

  if (lower === "gemini-3-pro-preview") {
    return "3.0 pro";
  }

  if (lower === "gemini-3-flash-preview") {
    return "3.0 flash";
  }

  if (lower.includes("flash-lite")) {
    return "Flash Lite";
  }

  if (lower.includes("flash")) {
    return "Flash";
  }

  if (lower.includes("pro")) {
    return "Pro";
  }

  return modelId;
}

function getDisplayLabel(modelId: string): string {
  const shortLabel = getShortLabel(modelId);
  return shortLabel === modelId ? modelId : shortLabel;
}

export function mapGeminiQuota(identity: string | undefined, buckets: GeminiBucket[]): AdapterResponse {
  const windows: AdapterWindow[] = buckets
    .filter((bucket) => bucket.modelId)
    .map((bucket, index) => {
      const modelId = bucket.modelId!;
      const remainingFraction = bucket.remainingFraction ?? 0;
      return {
        key: modelId,
        label: getDisplayLabel(modelId),
        shortLabel: getShortLabel(modelId),
        usedPercent: Number(((1 - remainingFraction) * 100).toFixed(1)),
        resetsAt: bucket.resetTime,
        resetDescription: bucket.resetTime,
        summaryPriority: getPriority(modelId),
        detailOrder: index,
      };
    })
    .sort((left, right) => {
      if (left.summaryPriority !== right.summaryPriority) {
        return left.summaryPriority - right.summaryPriority;
      }

      return left.label.localeCompare(right.label);
    })
    .map((window, index) => ({
      ...window,
      detailOrder: index,
    }));

  return {
    provider: "gemini",
    identity,
    source: "Gemini CLI Code Assist",
    fetchedAt: new Date().toISOString(),
    windows,
    diagnostics: {
      isAvailable: true,
      severity: "Info",
      message: "Gemini quota loaded",
    },
  };
}
