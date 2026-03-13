import type { AdapterResponse } from "../../common/dist/contract.js";

interface LimitRecord {
  type: string;
  percentage?: number;
  currentValue?: number;
  usage?: number;
  unit?: number;
  number?: number;
  nextResetTime?: number;
}

function toIsoTime(value?: number): string | undefined {
  if (!value) {
    return undefined;
  }

  return new Date(value).toISOString();
}

function getRollingWindowDescription(limit: LimitRecord): string | undefined {
  if (limit.type !== "TOKENS_LIMIT" || !limit.number) {
    return undefined;
  }

  if (limit.unit === 3) {
    return `Rolling ${limit.number}h window`;
  }

  return undefined;
}

export function mapClaudeUsage(identity: string | undefined, limits: LimitRecord[]): AdapterResponse {
  const windows = limits
    .map((limit) => {
      if (limit.type === "TOKENS_LIMIT") {
        const resetTime = toIsoTime(limit.nextResetTime);
        return {
          key: "token-5h",
          label: "5h roll",
          shortLabel: "5h roll",
          usedPercent: limit.percentage ?? 0,
          resetsAt: resetTime,
          resetDescription: resetTime ?? getRollingWindowDescription(limit),
          summaryPriority: 0,
          detailOrder: 0,
        };
      }

      if (limit.type === "TIME_LIMIT") {
        const resetTime = toIsoTime(limit.nextResetTime);
        return {
          key: "mcp-1month",
          label: "MCP 1month",
          shortLabel: "1mo. MCP",
          usedPercent: limit.percentage ?? 0,
          resetsAt: resetTime,
          resetDescription: resetTime,
          summaryPriority: 1,
          detailOrder: 1,
        };
      }

      return undefined;
    })
    .filter((value): value is NonNullable<typeof value> => Boolean(value));

  return {
    provider: "claude-zhipu",
    identity,
    source: "GLM/Zhipu monitor API",
    fetchedAt: new Date().toISOString(),
    windows,
    diagnostics: {
      isAvailable: true,
      severity: "Info",
      message: "GLM/Zhipu usage loaded",
    },
  };
}
