using DailyInterval;
using Xunit;

namespace DailyInterval.Tests;

public class SoundServiceTests
{
    [Fact]
    public void SoundService_MethodsExecuteWithoutThrowing()
    {
        // Ensure none of the public audio methods throw an exception
        SoundService.PlayBreakStart();
        SoundService.PlayTick();
        SoundService.PlayCheckmark();
        SoundService.PlayBreakEnd();
    }

    [Fact]
    public void EmbeddedSoundResources_ExistAndAreNonEmpty()
    {
        var assembly = typeof(SoundService).Assembly;
        var requiredResources = new[]
        {
            "DailyInterval.Assets.Sounds.wind_chime.wav",
            "DailyInterval.Assets.Sounds.pomodoro_tick.wav",
            "DailyInterval.Assets.Sounds.checklist_tick.wav"
        };

        foreach (var resource in requiredResources)
        {
            using var stream = assembly.GetManifestResourceStream(resource);
            Assert.True(stream != null, $"Resource '{resource}' should exist in assembly.");
            Assert.True(stream.Length > 0, $"Resource '{resource}' should not be empty.");
        }
    }
}
