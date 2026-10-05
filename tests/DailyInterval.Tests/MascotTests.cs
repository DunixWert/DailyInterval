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
