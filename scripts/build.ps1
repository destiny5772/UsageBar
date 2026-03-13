$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  Push-Location adapters
  try {
    npm run build
  }
  finally {
    Pop-Location
  }

  dotnet build UsageBar.sln
}
finally {
  Pop-Location
}
