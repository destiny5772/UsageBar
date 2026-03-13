# Startup Diagnostics

UsageBar does not hard-block startup when a provider is unavailable.

Diagnostics classify issues as:

- `Info`
- `Warning`
- `Error`
- `Fatal`

Fatal conditions are limited to app-shell or configuration corruption issues. Provider-specific failures only disable the affected provider and surface remediation steps in the Setup window.
