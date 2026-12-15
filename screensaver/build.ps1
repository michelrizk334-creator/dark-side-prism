$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
dotnet build DarkSidePrism.csproj -c Release -o "$PSScriptRoot\out"
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Copy-Item "$PSScriptRoot\out\DarkSidePrism.exe" "$PSScriptRoot\out\DarkSidePrism.scr" -Force
if (Test-Path "$PSScriptRoot\out\DarkSidePrism.exe.config") {
  Copy-Item "$PSScriptRoot\out\DarkSidePrism.exe.config" "$PSScriptRoot\out\DarkSidePrism.scr.config" -Force
}
Write-Host "Screensaver: $PSScriptRoot\out\DarkSidePrism.scr"
