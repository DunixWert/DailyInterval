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

    [Fact]
    public void IntervalManager_StartStudySession_ResetsIntervalsToFullAndSetsWorkingState()
    {
        var settings = new AppSettings { IntervalMinutes = 25, LongIntervalMinutes = 50 };
        var manager = new IntervalManager(settings);

        // Simulate some elapsed time by triggering a break and snoozing to 2 minutes
        manager.TriggerBreakNow(BreakType.MicroEyeBreak);
        manager.SnoozeBreak(BreakType.MicroEyeBreak, TimeSpan.FromMinutes(2));
        Assert.Equal(TimeSpan.FromMinutes(2), manager.MicroTimeRemaining);

        manager.StartStudySession();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(25), manager.MicroTimeRemaining);
        Assert.Equal(TimeSpan.FromMinutes(50), manager.LongTimeRemaining);
    }

    [Fact]
    public void IntervalManager_StartStudySession_WhenPaused_ResumesWorkingAndClearsPause()
    {
        var settings = new AppSettings { IntervalMinutes = 20, LongIntervalMinutes = 45 };
        var manager = new IntervalManager(settings);
        manager.Pause(TimeSpan.FromHours(1));
        Assert.Equal(IntervalState.Paused, manager.State);
        Assert.NotNull(manager.PauseUntil);

        manager.StartStudySession();

        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Null(manager.PauseUntil);
        Assert.Equal(TimeSpan.FromMinutes(20), manager.MicroTimeRemaining);
        Assert.Equal(TimeSpan.FromMinutes(45), manager.LongTimeRemaining);
    }

    [Fact]
    public void IntervalManager_StartStudySession_WhenOnBreak_EndsBreakAndResetsIntervals()
    {
        var settings = new AppSettings { IntervalMinutes = 15, LongIntervalMinutes = 45 };
        var manager = new IntervalManager(settings);
        bool breakEndedFired = false;
        manager.BreakEnded += () => breakEndedFired = true;

        manager.TriggerBreakNow(BreakType.MicroEyeBreak);
        Assert.Equal(IntervalState.OnBreak, manager.State);

        manager.StartStudySession();

        Assert.True(breakEndedFired);
        Assert.Equal(IntervalState.Working, manager.State);
        Assert.Equal(TimeSpan.FromMinutes(15), manager.MicroTimeRemaining);
        Assert.Equal(TimeSpan.FromMinutes(45), manager.LongTimeRemaining);
    }
}
