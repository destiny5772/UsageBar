$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  dotnet run --project .\src\UsageBar.App\UsageBar.App.csproj -p:Platform=x64
}
finally {
  Pop-Location
}
