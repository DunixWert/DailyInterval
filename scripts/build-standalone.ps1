# Standalone Build Script for DailyInterval
# Publishes a single-file, self-contained Windows x64 executable with embedded runtime and icon.

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Building DailyInterval Standalone EXE" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Gracefully close any running instance so the output file is not locked
$running = Get-Process -Name DailyInterval -ErrorAction SilentlyContinue
if ($running) {
    Write-Host "Stopping running DailyInterval instance (PID: $($running.Id))..." -ForegroundColor Yellow
    Stop-Process -Name DailyInterval -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 600
}

$projectPath = Join-Path $PSScriptRoot "..\src\DailyInterval\DailyInterval.csproj"
$outputDir = Join-Path $PSScriptRoot "..\publish"

Write-Host "Publishing self-contained single-file release..." -ForegroundColor Green
dotnet publish $projectPath -c Release -o $outputDir

$exePath = Join-Path $outputDir "DailyInterval.exe"
if (Test-Path $exePath) {
    $sizeMb = [Math]::Round(((Get-Item $exePath).Length / 1MB), 2)
    Write-Host ""
    Write-Host "SUCCESS!" -ForegroundColor Green
    Write-Host "Standalone executable ready: $exePath ($sizeMb MB)" -ForegroundColor Cyan
    Write-Host "This EXE runs standalone on any 64-bit Windows PC with zero dependencies." -ForegroundColor Gray
} else {
    Write-Host "Build failed: $exePath not found." -ForegroundColor Red
    exit 1
}
