$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  dotnet restore UsageBar.sln
  Push-Location adapters
  try {
    npm install
  }
  finally {
    Pop-Location
  }
}
finally {
  Pop-Location
}
