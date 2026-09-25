$ErrorActionPreference = "SilentlyContinue"

# 1. Remove from Windows CurrentVersion\Run Registry
Remove-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "DailyInterval" -ErrorAction SilentlyContinue

# 2. Remove shortcut from Windows Startup Folder
$startupFolder = [Environment]::GetFolderPath("Startup")
$shortcutPath = Join-Path $startupFolder "DailyInterval.lnk"
if (Test-Path $shortcutPath) {
    Remove-Item $shortcutPath -Force
}

Write-Host "✅ DailyInterval removed from Windows startup." -ForegroundColor Yellow
