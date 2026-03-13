$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  dotnet run --project .\src\UsageBar.App\UsageBar.App.csproj
}
finally {
  Pop-Location
}
