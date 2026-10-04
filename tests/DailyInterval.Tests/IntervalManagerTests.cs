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
        Assert.Equal(TimeSpan.FromMinutes(20), manager.MicroTimeRemaining);
        Assert.Equal(TimeSpan.FromMinutes(60), manager.LongTimeRemaining);
    }

    [Fact]
    public void IntervalManager_TriggerMicroBreak_TransitionsToOnBreak()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);
        BreakType? triggeredType = null;
        manager.BreakStarted += type => triggeredType = type;

        manager.TriggerBreakNow(BreakType.MicroEyeBreak);

        Assert.Equal(IntervalState.OnBreak, manager.State);
        Assert.Equal(BreakType.MicroEyeBreak, manager.ActiveBreakType);
        Assert.Equal(TimeSpan.FromSeconds(20), manager.BreakTimeRemaining);
        Assert.Equal(BreakType.MicroEyeBreak, triggeredType);
    }

    [Fact]
    public void IntervalManager_TriggerLongBreak_TransitionsToOnBreakWith5Mins()
    {
        var settings = new AppSettings { LongIntervalMinutes = 60, LongBreakMinutes = 5 };
        var manager = new IntervalManager(settings);
        BreakType? triggeredType = null;
        manager.BreakStarted += type => triggeredType = type;

        manager.TriggerBreakNow(BreakType.LongMovementBreak);

        Assert.Equal(IntervalState.OnBreak, manager.State);
        Assert.Equal(BreakType.LongMovementBreak, manager.ActiveBreakType);
        Assert.Equal(TimeSpan.FromMinutes(5), manager.BreakTimeRemaining);
        Assert.Equal(BreakType.LongMovementBreak, triggeredType);
    }

    [Fact]
    public void IntervalManager_SkipBreak_ResetsToWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, BreakSeconds = 20 };
        var manager = new IntervalManager(settings);
        bool breakEndedEventFired = false;
        manager.BreakEnded += () => breakEndedEventFired = true;

        manager.TriggerBreakNow(BreakType.MicroEyeBreak);
        Assert.Equal(IntervalState.OnBreak, manager.State);

        manager.SkipBreak();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.MicroTimeRemaining);
        Assert.True(breakEndedEventFired);
    }

    [Fact]
    public void IntervalManager_CompleteLongBreak_ResetsBothIntervals()
    {
        var settings = new AppSettings { IntervalMinutes = 20, LongIntervalMinutes = 60 };
        var manager = new IntervalManager(settings);

        manager.TriggerBreakNow(BreakType.LongMovementBreak);
        manager.CompleteBreak();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.MicroTimeRemaining);
        Assert.Equal(TimeSpan.FromMinutes(60), manager.LongTimeRemaining);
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

    [Fact]
    public void IntervalManager_SnoozeLongBreak_SetsLongTimeRemainingAndTransitionsToWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, LongIntervalMinutes = 60 };
        var manager = new IntervalManager(settings);
        bool breakEndedFired = false;
        manager.BreakEnded += () => breakEndedFired = true;

        manager.TriggerBreakNow(BreakType.LongMovementBreak);
        Assert.Equal(IntervalState.OnBreak, manager.State);

        manager.SnoozeBreak(BreakType.LongMovementBreak, TimeSpan.FromMinutes(10));

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(10), manager.LongTimeRemaining);
        Assert.True(breakEndedFired);
    }

    [Fact]
    public void IntervalManager_SnoozeMicroBreak_SetsMicroTimeRemainingAndTransitionsToWorking()
    {
        var settings = new AppSettings { IntervalMinutes = 20, LongIntervalMinutes = 60 };
        var manager = new IntervalManager(settings);
        bool breakEndedFired = false;
        manager.BreakEnded += () => breakEndedFired = true;

        manager.TriggerBreakNow(BreakType.MicroEyeBreak);
        Assert.Equal(IntervalState.OnBreak, manager.State);

        manager.SnoozeBreak(BreakType.MicroEyeBreak, TimeSpan.FromMinutes(5));

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(5), manager.MicroTimeRemaining);
        Assert.True(breakEndedFired);
    }
}
