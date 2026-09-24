using System;
using DailyInterval;
using Xunit;

namespace DailyInterval.Tests;

public class IntervalManagerTests
{
    [Fact]
    public void IntervalManager_InitialState_IsWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.TimeRemaining);
    }

    [Fact]
    public void IntervalManager_TriggerBreakNow_TransitionsToOnBreak()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);
        bool breakStartedEventFired = false;
        manager.BreakStarted += () => breakStartedEventFired = true;

        manager.TriggerBreakNow();

        Assert.Equal(IntervalState.OnBreak, manager.State);
        Assert.Equal(TimeSpan.FromSeconds(20), manager.TimeRemaining);
        Assert.True(breakStartedEventFired);
    }

    [Fact]
    public void IntervalManager_SkipBreak_ResetsToWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);
        bool breakEndedEventFired = false;
        manager.BreakEnded += () => breakEndedEventFired = true;

        manager.TriggerBreakNow();
        Assert.Equal(IntervalState.OnBreak, manager.State);

        manager.SkipBreak();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.TimeRemaining);
        Assert.True(breakEndedEventFired);
    }

    [Fact]
    public void IntervalManager_CompleteBreak_ResetsToWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);

        manager.TriggerBreakNow();
        manager.CompleteBreak();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.TimeRemaining);
    }

    [Fact]
    public void IntervalManager_PauseAndResume_WorksProperly()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);

        manager.Pause(TimeSpan.FromMinutes(30));

        Assert.Equal(IntervalState.Paused, manager.State);
        Assert.NotNull(manager.PauseUntil);
        Assert.True(manager.PauseUntil > DateTime.Now);

        manager.Resume();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Null(manager.PauseUntil);
    }
}
