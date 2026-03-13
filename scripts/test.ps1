$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  Push-Location adapters
  try {
    npm test --if-present
  }
  finally {
    Pop-Location
  }

  dotnet test UsageBar.sln
}
finally {
  Pop-Location
}
