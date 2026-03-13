import fs from "node:fs";
import https from "node:https";
import os from "node:os";
import path from "node:path";

interface ClaudeSettings {
  env?: Record<string, string>;
}

interface LimitRecord {
  type: string;
  percentage?: number;
  currentValue?: number;
  usage?: number;
  unit?: number;
  number?: number;
  nextResetTime?: number;
}

interface QuotaLimitResponse {
  data?: {
    level?: string;
    limits?: LimitRecord[];
  };
}

function getSettingsPath(): string {
  return path.join(os.homedir(), ".claude", "settings.json");
}

export function loadClaudeEnv(): Record<string, string> {
  const settingsPath = getSettingsPath();
  if (!fs.existsSync(settingsPath)) {
    throw new Error(`Claude settings file not found: ${settingsPath}`);
  }

  const settings = JSON.parse(fs.readFileSync(settingsPath, "utf8")) as ClaudeSettings;
  if (!settings.env?.ANTHROPIC_BASE_URL || !settings.env.ANTHROPIC_AUTH_TOKEN) {
    throw new Error("Claude(GLM/Zhipu) env settings are incomplete");
  }

  return settings.env;
}

export async function fetchClaudeQuota(): Promise<{ identity?: string; limits: LimitRecord[] }> {
  const env = loadClaudeEnv();
  const baseUrl = new URL(env.ANTHROPIC_BASE_URL);

  const body = await new Promise<string>((resolve, reject) => {
    const request = https.request(
      {
        hostname: baseUrl.hostname,
        path: "/api/monitor/usage/quota/limit",
        method: "GET",
        headers: {
          Authorization: env.ANTHROPIC_AUTH_TOKEN,
          "Content-Type": "application/json",
          "Accept-Language": "en-US,en",
        },
      },
      (response) => {
        let data = "";
        response.on("data", (chunk) => {
          data += chunk;
        });
        response.on("end", () => {
          if (response.statusCode !== 200) {
            reject(new Error(`HTTP ${response.statusCode}: ${data}`));
            return;
          }

          resolve(data);
        });
      },
    );

    request.on("error", reject);
    request.end();
  });

  const parsed = JSON.parse(body) as QuotaLimitResponse;
  return {
    identity: parsed.data?.level,
    limits: parsed.data?.limits ?? [],
  };
}
