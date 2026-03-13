# Provider Contract

All providers return a normalized `UsageSnapshot`:

- `providerId`
- `identity`
- `source`
- `fetchedAt`
- `windows[]`
- `error`
- `diagnostics`

Each `UsageWindow` contains:

- `key`
- `label`
- `shortLabel`
- `usedPercent`
- `resetsAt`
- `resetDescription`
- `summaryPriority`
- `detailOrder`

Node adapters must print a single JSON document to stdout that matches the same shape.
