using System.Text.Json;
using DailyInterval;
using Xunit;

namespace DailyInterval.Tests;

public class AppSettingsTests
{
    [Fact]
    public void AppSettings_HasProperDefaults()
    {
        var settings = new AppSettings();

        Assert.Equal(20, settings.IntervalMinutes);
        Assert.Equal(20, settings.BreakSeconds);
        Assert.True(settings.IdleDetectionEnabled);
        Assert.Equal(5, settings.IdleThresholdMinutes);
        Assert.True(settings.SoundEnabled);
        Assert.False(settings.StartWithWindows);
    }

    [Fact]
    public void AppSettings_SerializesAndDeserializesCorrectly()
    {
        var settings = new AppSettings
        {
            IntervalMinutes = 25,
            BreakSeconds = 30,
            IdleDetectionEnabled = false,
            IdleThresholdMinutes = 10,
            SoundEnabled = false,
            StartWithWindows = true
        };

        var json = JsonSerializer.Serialize(settings);
        var restored = JsonSerializer.Deserialize<AppSettings>(json);

        Assert.NotNull(restored);
        Assert.Equal(25, restored.IntervalMinutes);
        Assert.Equal(30, restored.BreakSeconds);
        Assert.False(restored.IdleDetectionEnabled);
        Assert.Equal(10, restored.IdleThresholdMinutes);
        Assert.False(restored.SoundEnabled);
        Assert.True(restored.StartWithWindows);
    }
}
