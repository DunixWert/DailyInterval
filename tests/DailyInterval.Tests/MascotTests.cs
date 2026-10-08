using System;
using System.Threading;
using DailyInterval;
using Xunit;

namespace DailyInterval.Tests;

public class MascotTests
{
    private static void RunOnSta(Action action)
    {
        Exception? exception = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                exception = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (exception != null)
        {
            throw new Exception("STA thread failed: " + exception.Message, exception);
        }
    }

    [Fact]
    public void MascotControl_CanInstantiateOnSta()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            Assert.NotNull(mascot);
        });
    }

    [Fact]
    public void MascotControl_CelebrateCheckItem_RaisesReaction()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.CelebrateCheckItem("Nice stretch!");
            Assert.Equal("Nice stretch!", captured);
        });
    }

    [Fact]
    public void MascotControl_CelebrateLookingDone_RaisesReaction()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.CelebrateLookingDone();
            Assert.Equal("Eyes rested!", captured);
        });
    }

    [Fact]
    public void MascotControl_CelebrateAllDone_RaisesReaction()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.CelebrateAllDone();
            Assert.Equal("All done!", captured);
        });
    }

    [Fact]
    public void MascotControl_Disappoint_RaisesReaction()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.Disappoint("Blinky is sad...");
            Assert.Equal("Blinky is sad...", captured);
        });
    }

    [Fact]
    public void MascotControl_StartsNeutral()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            Assert.Equal(MascotMood.Neutral, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_HoldMood_AppliesEveryMood()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            foreach (MascotMood mood in Enum.GetValues(typeof(MascotMood)))
            {
                mascot.HoldMood(mood);
                Assert.Equal(mood, mascot.Mood);
            }
        });
    }

    [Fact]
    public void MascotControl_ReleaseMood_ReturnsToNeutral()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            mascot.HoldMood(MascotMood.Judging);
            mascot.ReleaseMood();
            Assert.Equal(MascotMood.Neutral, mascot.Mood);
        });
    }

    [Theory]
    [InlineData(0.1, MascotMood.Nervous)]
    [InlineData(0.49, MascotMood.Nervous)]
    [InlineData(0.5, MascotMood.Pleading)]
    [InlineData(0.95, MascotMood.Pleading)]
    public void MascotControl_ReactToSkipHold_EscalatesWithProgress(double progress, MascotMood expected)
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            mascot.ReactToSkipHold(progress);
            Assert.Equal(expected, mascot.Mood);

            mascot.ReactToSkipHold(0.0);
            Assert.Equal(MascotMood.Neutral, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_Disappoint_Cries()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            mascot.Disappoint("Eye strain +1");
            Assert.Equal(MascotMood.Crying, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_FallAsleep_RaisesReactionAndSleeps()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.FallAsleep("Fine. Blinky naps too.");
            Assert.Equal("Fine. Blinky naps too.", captured);
            Assert.Equal(MascotMood.Sleepy, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_PlayMood_RaisesCaption()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.PlayMood(MascotMood.Cool, "Deal with it.");
            Assert.Equal("Deal with it.", captured);
            Assert.Equal(MascotMood.Cool, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_PokeSpam_GetsAngryThenDizzy()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            for (int i = 0; i < 5; i++) mascot.Poke();
            Assert.Equal(MascotMood.Angry, mascot.Mood);

            for (int i = 0; i < 3; i++) mascot.Poke();
            Assert.Equal(MascotMood.Dizzy, mascot.Mood);
        });
    }

    [Fact]
    public void MascotControl_SinglePoke_IsFriendly()
    {
        RunOnSta(() =>
        {
            var mascot = new MascotControl();
            string? captured = null;
            mascot.ReactionOccurred += msg => captured = msg;

            mascot.Poke();
            Assert.NotNull(captured);
            Assert.DoesNotContain(mascot.Mood, new[] { MascotMood.Angry, MascotMood.Dizzy, MascotMood.Crying });
        });
    }

    [Fact]
    public void SettingsWindow_InstantiatesWithMascot()
    {
        RunOnSta(() =>
        {
            var settings = new AppSettings();
            var manager = new IntervalManager(settings);
            var window = new SettingsWindow(settings, manager);

            Assert.IsType<MascotControl>(window.FindName("SettingsMascot"));
            window.Close();
        });
    }

    [Fact]
    public void PillOverlayWindow_InstantiatesMicroBreakWithMascot()
    {
        RunOnSta(() =>
        {
            var settings = new AppSettings();
            var manager = new IntervalManager(settings);
            var window = new PillOverlayWindow(manager, settings, BreakType.MicroEyeBreak);

            Assert.NotNull(window);
            Assert.NotNull(window.MascotControl);
            Assert.Equal(440, window.Width);
            window.Close();
        });
    }

    [Fact]
    public void PillOverlayWindow_InstantiatesLongBreakWithMascotAndChecklist()
    {
        RunOnSta(() =>
        {
            var settings = new AppSettings();
            var manager = new IntervalManager(settings);
            var window = new PillOverlayWindow(manager, settings, BreakType.LongMovementBreak);

            Assert.NotNull(window);
            Assert.NotNull(window.MascotControl);
            Assert.Equal(440, window.Width);
            window.Close();
        });
    }

    [Fact]
    public void PillOverlayWindow_StrictModeHidesSkipOnMicroBreak()
    {
        RunOnSta(() =>
        {
            var settings = new AppSettings { StrictModeMicroBreaks = true };
            var manager = new IntervalManager(settings);
            var microWindow = new PillOverlayWindow(manager, settings, BreakType.MicroEyeBreak);

            Assert.Equal(System.Windows.Visibility.Collapsed, microWindow.SkipContainerControl.Visibility);
            microWindow.Close();

            var longWindow = new PillOverlayWindow(manager, settings, BreakType.LongMovementBreak);
            Assert.Equal(System.Windows.Visibility.Visible, longWindow.SkipContainerControl.Visibility);
            longWindow.Close();
        });
    }

    [Fact]
    public void PillOverlayWindow_NonStrictModeShowsSkipOnMicroBreak()
    {
        RunOnSta(() =>
        {
            var settings = new AppSettings { StrictModeMicroBreaks = false };
            var manager = new IntervalManager(settings);
            var microWindow = new PillOverlayWindow(manager, settings, BreakType.MicroEyeBreak);

            Assert.Equal(System.Windows.Visibility.Visible, microWindow.SkipContainerControl.Visibility);
            microWindow.Close();
        });
    }
}
