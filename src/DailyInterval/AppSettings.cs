using System;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace DailyInterval;

public class AppSettings
{
    public int IntervalMinutes { get; set; } = 20;
    public int BreakSeconds { get; set; } = 20;
    public bool IdleDetectionEnabled { get; set; } = true;
    public int IdleThresholdMinutes { get; set; } = 5;
    public bool SoundEnabled { get; set; } = true;
    public bool StartWithWindows { get; set; } = false;

    private static readonly string AppDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "DailyInterval"
    );

    private static readonly string SettingsFilePath = Path.Combine(AppDataFolder, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                if (settings != null)
                {
                    return settings;
                }
            }
        }
        catch
        {
            // Fallback to defaults on corrupt settings
        }

        var defaultSettings = new AppSettings();
        defaultSettings.Save();
        return defaultSettings;
    }

    public void Save()
    {
        try
        {
            if (!Directory.Exists(AppDataFolder))
            {
                Directory.CreateDirectory(AppDataFolder);
            }

            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);

            ApplyWindowsStartup(StartWithWindows);
        }
        catch
        {
            // Best effort save
        }
    }

    private static void ApplyWindowsStartup(bool enable)
    {
        try
        {
            const string runKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
            const string appName = "DailyInterval";
            using var key = Registry.CurrentUser.OpenSubKey(runKeyPath, true);
            if (key == null) return;

            if (enable)
            {
                var exePath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exePath))
                {
                    key.SetValue(appName, $"\"{exePath}\"");
                }
            }
            else
            {
                key.DeleteValue(appName, false);
            }
        }
        catch
        {
            // Ignore registry permissions issues
        }
    }
}
