import process from "node:process";
import type { AdapterResponse } from "./contract.js";

export interface CliOptions {
  selfTest: boolean;
  json: boolean;
}

export function parseArgs(argv: string[]): CliOptions {
  return {
    selfTest: argv.includes("--self-test"),
    json: argv.includes("--json"),
  };
}

export function writeJson(response: AdapterResponse): void {
  process.stdout.write(`${JSON.stringify(response)}\n`);
}
