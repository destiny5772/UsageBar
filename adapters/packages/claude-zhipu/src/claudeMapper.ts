import type { AdapterResponse } from "../../common/dist/contract.js";

interface LimitRecord {
  type: string;
  percentage?: number;
  currentValue?: number;
  usage?: number;
  nextResetTime?: number;
}

function toIsoTime(value?: number): string | undefined {
  if (!value) {
    return undefined;
  }

  return new Date(value).toISOString();
}

export function mapClaudeUsage(identity: string | undefined, limits: LimitRecord[]): AdapterResponse {
  const windows = limits
    .map((limit) => {
      if (limit.type === "TOKENS_LIMIT") {
        return {
          key: "token-5h",
          label: "Token 5h",
          shortLabel: "5h token",
          usedPercent: limit.percentage ?? 0,
          resetsAt: toIsoTime(limit.nextResetTime),
          resetDescription: toIsoTime(limit.nextResetTime),
          summaryPriority: 0,
          detailOrder: 0,
        };
      }

      if (limit.type === "TIME_LIMIT") {
        return {
          key: "mcp-1month",
          label: "MCP 1month",
          shortLabel: "1month MCP",
          usedPercent: limit.percentage ?? 0,
          resetsAt: toIsoTime(limit.nextResetTime),
          resetDescription: toIsoTime(limit.nextResetTime),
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
