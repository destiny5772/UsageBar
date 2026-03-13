import path from "node:path";
import process from "node:process";
import { pathToFileURL } from "node:url";

interface UserData {
  projectId: string;
  userTierName?: string;
  userTier?: string;
  paidTier?: { name?: string };
}

interface RetrieveUserQuotaResponse {
  buckets?: Array<{
    modelId?: string;
    remainingFraction?: number;
    resetTime?: string;
  }>;
}

function getCoreRoot(): string {
  const appData = process.env.APPDATA;
  if (!appData) {
    throw new Error("APPDATA is not set");
  }

  return path.join(
    appData,
    "npm",
    "node_modules",
    "@google",
    "gemini-cli",
    "node_modules",
    "@google",
    "gemini-cli-core",
    "dist",
    "src",
  );
}

async function importCoreModule(relativePath: string): Promise<any> {
  const fullPath = path.join(getCoreRoot(), relativePath);
  return import(pathToFileURL(fullPath).href);
}

function createConfig(ConfigCtor: new (args: Record<string, unknown>) => unknown): unknown {
  return new ConfigCtor({
    cwd: process.cwd(),
    targetDir: process.cwd(),
    debugMode: false,
    question: "",
    model: "gemini-2.5-pro",
    embeddingModel: "gemini-embedding",
    sandbox: false,
    userMemory: "",
    telemetry: { enabled: false },
    sessionId: "usagebar-adapter",
    usageStatisticsEnabled: false,
  });
}

async function suppressStdout<T>(callback: () => Promise<T>): Promise<T> {
  const originalWrite = process.stdout.write.bind(process.stdout);
  process.stdout.write = (() => true) as typeof process.stdout.write;
  try {
    return await callback();
  } finally {
    process.stdout.write = originalWrite;
  }
}

export async function fetchGeminiQuota(): Promise<{ identity?: string; quota: RetrieveUserQuotaResponse }> {
  const [{ Config }, { AuthType }, { getOauthClient }, { setupUser }, { CodeAssistServer }] =
    await Promise.all([
      importCoreModule(path.join("config", "config.js")),
      importCoreModule(path.join("core", "contentGenerator.js")),
      importCoreModule(path.join("code_assist", "oauth2.js")),
      importCoreModule(path.join("code_assist", "setup.js")),
      importCoreModule(path.join("code_assist", "server.js")),
    ]);

  const config = createConfig(Config as new (args: Record<string, unknown>) => unknown);

  return suppressStdout(async () => {
    const client = await getOauthClient((AuthType as Record<string, string>).LOGIN_WITH_GOOGLE, config);
    const user = (await setupUser(client, undefined, {})) as UserData;
    const server = new CodeAssistServer(
      client,
      user.projectId,
      {},
      "usagebar-adapter",
      user.userTier,
      user.userTierName,
      user.paidTier,
      config,
    );
    const quota = (await server.retrieveUserQuota({
      project: `projects/${user.projectId}`,
    })) as RetrieveUserQuotaResponse;

    return {
      identity: user.userTierName ?? user.paidTier?.name ?? user.userTier,
      quota,
    };
  });
}

export function verifyGeminiInstall(): void {
  getCoreRoot();
}
