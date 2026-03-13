# Architecture

UsageBar is split into a WinUI shell, shared domain contracts, infrastructure services, and provider integrations.

- `UsageBar.App` owns windows, controls, pages, view models, and shell behavior.
- `UsageBar.Core` defines the provider contract and normalized usage snapshot shape.
- `UsageBar.Infrastructure` provides settings, caching, process execution, and diagnostics orchestration.
- `UsageBar.Providers.Codex` reads local Codex session logs.
- `UsageBar.Providers.Adapters` invokes Node-based adapters for Gemini and Claude(GLM/Zhipu).

Data flow:

1. App loads settings and cached snapshots.
2. Main window starts immediately and shows cached state if available.
3. Startup diagnostics run in the background.
4. Providers refresh concurrently and update the shared state.
5. The UI renders the normalized `UsageSnapshot` model.
