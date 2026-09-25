$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$projectRoot = Split-Path -Parent $scriptDir
$exePath = Join-Path $projectRoot "publish\DailyInterval.exe"

if (-not (Test-Path $exePath)) {
    Write-Host "Publishing release executable..." -ForegroundColor Cyan
    dotnet publish "$projectRoot\src\DailyInterval" -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "$projectRoot\publish"
}

if (-not (Test-Path $exePath)) {
    Write-Error "Could not find DailyInterval.exe at $exePath"
    exit 1
}

# 1. Register in Windows CurrentVersion\Run Registry
$runKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
Set-ItemProperty -Path $runKey -Name "DailyInterval" -Value "`"$exePath`""

# 2. Place shortcut in Windows Startup Folder
$startupFolder = [Environment]::GetFolderPath("Startup")
$shortcutPath = Join-Path $startupFolder "DailyInterval.lnk"

$wshShell = New-Object -ComObject WScript.Shell
$shortcut = $wshShell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $exePath
$shortcut.WorkingDirectory = Split-Path -Parent $exePath
$shortcut.Description = "DailyInterval Eye & Stretch Timer"
$shortcut.Save()

Write-Host "✅ DailyInterval registered for Windows startup!" -ForegroundColor Green
Write-Host "   Registry Key: $runKey\DailyInterval" -ForegroundColor Gray
Write-Host "   Startup Shortcut: $shortcutPath" -ForegroundColor Gray
Write-Host "   Target: $exePath" -ForegroundColor Gray
