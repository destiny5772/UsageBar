import { failureResponse } from "../../common/dist/errors.js";
import { parseArgs, writeJson } from "../../common/dist/io.js";
import { mapClaudeUsage } from "./claudeMapper.js";
import { fetchClaudeQuota, loadClaudeEnv } from "./zhipuQuotaClient.js";

async function main(): Promise<void> {
  const options = parseArgs(process.argv.slice(2));
  loadClaudeEnv();

  if (options.selfTest) {
    writeJson({
      provider: "claude-zhipu",
      fetchedAt: new Date().toISOString(),
      windows: [],
      diagnostics: {
        isAvailable: true,
        severity: "Info",
        message: "Claude(GLM/Zhipu) adapter self-test passed",
      },
    });
    return;
  }

  const { identity, limits } = await fetchClaudeQuota();
  writeJson(mapClaudeUsage(identity, limits));
}

main().catch((error) => {
  writeJson(failureResponse("claude-zhipu", "Claude(GLM/Zhipu) adapter failed", error));
  process.exitCode = 1;
});
