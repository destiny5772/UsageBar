# UsageBar

[简体中文](README.zh-CN.md)

UsageBar is a Windows 11 system tray app for tracking usage percentages and reset times across multiple AI coding and assistant services from a single place.

Currently supported providers:

- `Codex`
- `Claude (GLM / Zhipu)`
- `Gemini`

The app provides a lightweight tray panel that highlights the most important usage windows first, while keeping provider failures non-blocking through a diagnostics flow instead of failing the entire app startup.

## Screenshots

Store screenshots under:

```text
docs/images/
```

Current screenshot:

### Main Panel

![UsageBar main panel](docs/images/main-panel.png)

Recommended additional filenames:

- `docs/images/provider-detail.png`
- `docs/images/diagnostics.png`

Suggested additional captures:

- Provider detail view showing detailed quota windows
- Diagnostics window with one unavailable provider

## Features

- Runs in the system tray and opens with a single click
- Shows normalized usage percentages and reset times across different providers
- Supports provider detail views for more granular quota windows
- Loads cached snapshots first, then refreshes in the background
- Keeps provider diagnostics isolated so one broken provider does not break the UI
- Supports configurable refresh interval, provider enable/disable, and display order
- Reads `Codex` usage from local session data
- Integrates `Gemini` and `Claude (GLM / Zhipu)` through Node-based adapters

## Tech Stack

- `.NET 9`
- `WinUI 3`
- `Windows App SDK`
- `Node.js` adapters
- `MSTest`

## Requirements

- Windows 11
- .NET SDK `9.0.100`
- Node.js `24.x`
- npm `11.x`

## Quick Start

```powershell
./scripts/bootstrap.ps1
./scripts/build.ps1
./scripts/run.ps1
```

You can also run the app directly:

```powershell
dotnet run --project .\src\UsageBar.App\UsageBar.App.csproj -p:Platform=x64
```

## Provider Prerequisites

### Codex

No extra setup is required. UsageBar reads Codex session data from:

```text
%USERPROFILE%\.codex\sessions
```

If the directory does not exist, the app marks `Codex` as unavailable and surfaces a remediation hint in the diagnostics view.

### Gemini

The Gemini adapter depends on a locally installed and usable `@google/gemini-cli`. It loads internal Gemini CLI modules from:

```text
%APPDATA%\npm\node_modules\@google\gemini-cli\...
```

Before using it, make sure:

- Gemini CLI is installed
- Gemini / Google account login has been completed locally
- `node` is available in the current environment

### Claude (GLM / Zhipu)

The adapter reads:

```text
%USERPROFILE%\.claude\settings.json
```

It expects the following environment values in that file:

- `ANTHROPIC_BASE_URL`
- `ANTHROPIC_AUTH_TOKEN`

If the file is missing or incomplete, the provider is marked unavailable and the reason is shown in the Diagnostics window.

## Configuration

Application settings are stored at:

```text
%LOCALAPPDATA%\UsageBar\settings.json
```

The default configuration includes:

- Refresh interval: `300` seconds
- Theme: `System`
- Automatically launch diagnostics when all providers are unavailable
- Default provider order: `codex` -> `claude-zhipu` -> `gemini`

The app also keeps a local snapshot cache so it can render the most recent known state immediately on startup.

## Development Commands

Install dependencies:

```powershell
./scripts/bootstrap.ps1
```

Build:

```powershell
./scripts/build.ps1
```

Run tests:

```powershell
./scripts/test.ps1
```

Publish x64:

```powershell
./scripts/package.ps1
```

## Project Structure

```text
src/
  UsageBar.App                WinUI 3 tray app and UI
  UsageBar.Core               Domain models, formatting, and provider abstractions
  UsageBar.Infrastructure     Settings, cache, process execution, and startup diagnostics
  UsageBar.Providers.Codex    Local Codex data reader
  UsageBar.Providers.Adapters Adapter-backed Gemini and Claude providers

adapters/
  packages/common             Shared adapter contracts and utilities
  packages/gemini             Gemini quota adapter
  packages/claude-zhipu       Claude (GLM / Zhipu) quota adapter

tests/
  *.Tests                     Core logic and adapter tests
```

## Architecture Overview

UsageBar normalizes different quota sources into a shared `UsageSnapshot` model:

- The app loads local settings and cached snapshots on startup
- The main window becomes available immediately
- Provider diagnostics run in the background
- Enabled providers refresh concurrently
- The UI renders normalized `UsageSnapshot` and `UsageWindow` data

This keeps each provider implementation independent while avoiding tight coupling between the UI and external integrations.

## Adapter Contract

Each Node adapter must print a single JSON document to stdout and match the app's normalized snapshot shape. The standard fields include:

- `provider`
- `identity`
- `source`
- `fetchedAt`
- `windows`
- `error`
- `diagnostics`

For the full contract, see [docs/provider-contract.md](docs/provider-contract.md).

## Additional Docs

- [docs/architecture.md](docs/architecture.md)
- [docs/provider-contract.md](docs/provider-contract.md)
- [docs/startup-diagnostics.md](docs/startup-diagnostics.md)
- [docs/ui-replication-notes.md](docs/ui-replication-notes.md)

## FAQ

### Does UsageBar work on macOS or Linux?

No. The current app is built for Windows 11 with WinUI 3.

### Why does a provider show as unavailable?

The most common reasons are missing local login state, missing config files, missing adapter build output, or unavailable local dependencies such as `node` or Gemini CLI.

### Does the app require cloud sync or a backend service?

No. The current implementation is local-first and reads provider state from local sessions, local config, or direct adapter calls.

### Where are settings stored?

Settings are stored in `%LOCALAPPDATA%\UsageBar\settings.json`.

## Contributing

Contributions are welcome, especially in these areas:

- new provider integrations
- adapter hardening and diagnostics
- UI polish and accessibility
- packaging and distribution improvements
- tests for provider edge cases

Typical local workflow:

1. Run `./scripts/bootstrap.ps1`
2. Run `./scripts/build.ps1`
3. Run `./scripts/test.ps1`
4. Keep adapter output compatible with `docs/provider-contract.md`

When adding a provider, prefer following the existing adapter structure under `adapters/packages` and emit the same normalized `UsageSnapshot` shape.

## Status

This repository is currently closer to a local power-user utility than a polished end-user product. It already includes working build, test, and multi-provider integration paths, but it still assumes you have valid local login state or environment setup for the providers you want to track.

If you want to add another provider, start from the existing implementations under `adapters/packages` and emit the same normalized `UsageSnapshot` structure.

## License

This project is licensed under the MIT License.

See [LICENSE](LICENSE) for details.
