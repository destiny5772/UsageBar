# UsageBar

UsageBar is a Windows 11 system tray application for tracking current usage percent and reset times across:

- `codex`
- `claude (GLM/Zhipu)`
- `gemini`

The app uses a WinUI 3 shell inspired by `CodexBarWin`, with a non-blocking diagnostics flow and local provider integrations.

## Requirements

- Windows 11
- .NET SDK `9.0.100`
- Node.js `24.x`
- npm `11.x`

## Solution Layout

- `src/UsageBar.App` WinUI 3 tray shell
- `src/UsageBar.Core` shared contracts and domain models
- `src/UsageBar.Infrastructure` settings, cache, process, diagnostics infrastructure
- `src/UsageBar.Providers.Codex` local Codex provider
- `src/UsageBar.Providers.Adapters` adapter-backed providers for Gemini and Claude(GLM/Zhipu)
- `adapters/` Node.js workspace for provider adapters

## Quick Start

```powershell
./scripts/bootstrap.ps1
./scripts/build.ps1
./scripts/run.ps1
```

Or run the app directly with the x64 platform selected:

```powershell
dotnet run --project .\src\UsageBar.App\UsageBar.App.csproj -p:Platform=x64
```
