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

  dotnet build UsageBar.sln -p:Platform=x64
}
finally {
  Pop-Location
}
