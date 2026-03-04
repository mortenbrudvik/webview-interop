# Dev script: launches Vite dev server and .NET app concurrently
# Usage: pwsh scripts/dev-windowlist.ps1

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "Starting Vite dev server..." -ForegroundColor Cyan
$viteJob = Start-Process -FilePath "npm" -ArgumentList "run", "dev" -WorkingDirectory "$root\frontend-windowlist" -PassThru -NoNewWindow

# Wait for Vite to be ready
Start-Sleep -Seconds 3

Write-Host "Starting .NET app in dev mode..." -ForegroundColor Cyan
$dotnetJob = Start-Process -FilePath "dotnet" -ArgumentList "run", "--project", "$root\src\WebViewInterop.WindowListApp", "--", "--dev" -PassThru -NoNewWindow

Write-Host "Press Ctrl+C to stop both processes." -ForegroundColor Yellow

try {
    $dotnetJob.WaitForExit()
} finally {
    Write-Host "Shutting down..." -ForegroundColor Red
    if (!$viteJob.HasExited) { $viteJob.Kill() }
    if (!$dotnetJob.HasExited) { $dotnetJob.Kill() }
}
