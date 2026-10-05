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
        Assert.True(settings.LongBreakEnabled);
        Assert.Equal(60, settings.LongIntervalMinutes);
        Assert.Equal(5, settings.LongBreakMinutes);
        Assert.NotEmpty(settings.ChecklistItems);
        Assert.False(settings.LongBreakManualStart);
        Assert.True(settings.LongBreakRequireChecklistCompletion);
        Assert.False(settings.StrictModeMicroBreaks);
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
            StrictModeMicroBreaks = true,
            LongBreakEnabled = true,
            LongIntervalMinutes = 45,
            LongBreakMinutes = 7,
            LongBreakManualStart = true,
            LongBreakRequireChecklistCompletion = false,
            ChecklistItems = new() { "Stretch legs", "Drink water" },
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
        Assert.True(restored.StrictModeMicroBreaks);
        Assert.True(restored.LongBreakEnabled);
        Assert.Equal(45, restored.LongIntervalMinutes);
        Assert.Equal(7, restored.LongBreakMinutes);
        Assert.True(restored.LongBreakManualStart);
        Assert.False(restored.LongBreakRequireChecklistCompletion);
        Assert.Equal(2, restored.ChecklistItems.Count);
        Assert.False(restored.IdleDetectionEnabled);
        Assert.Equal(10, restored.IdleThresholdMinutes);
        Assert.False(restored.SoundEnabled);
        Assert.True(restored.StartWithWindows);
    }
}
