$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot\..
try {
  dotnet publish .\src\UsageBar.App\UsageBar.App.csproj -c Release -r win-x64
}
finally {
  Pop-Location
}
