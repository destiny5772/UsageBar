import { failureResponse } from "../../common/dist/errors.js";
import { parseArgs, writeJson } from "../../common/dist/io.js";
import { fetchGeminiQuota, verifyGeminiInstall } from "./geminiQuotaClient.js";
import { mapGeminiQuota } from "./geminiMapper.js";

async function main(): Promise<void> {
  const options = parseArgs(process.argv.slice(2));
  verifyGeminiInstall();

  if (options.selfTest) {
    const response = {
      provider: "gemini",
      fetchedAt: new Date().toISOString(),
      windows: [],
      diagnostics: {
        isAvailable: true,
        severity: "Info" as const,
        message: "Gemini adapter self-test passed",
      },
    };
    writeJson(response);
    return;
  }

  const { identity, quota } = await fetchGeminiQuota();
  writeJson(mapGeminiQuota(identity, quota.buckets ?? []));
}

main().catch((error) => {
  writeJson(failureResponse("gemini", "Gemini adapter failed", error));
  process.exitCode = 1;
});
