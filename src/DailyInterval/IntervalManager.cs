using System;
using System.Windows.Threading;

namespace DailyInterval;

public enum IntervalState
{
    Working,
    OnBreak,
    Paused
}

public enum BreakType
{
    MicroEyeBreak,
    LongMovementBreak
}

public class IntervalManager
{
    private readonly DispatcherTimer _timer;
    private readonly AppSettings _settings;

    public IntervalState State { get; private set; } = IntervalState.Working;
    public BreakType ActiveBreakType { get; private set; } = BreakType.MicroEyeBreak;
    public TimeSpan MicroTimeRemaining { get; private set; }
    public TimeSpan LongTimeRemaining { get; private set; }
    public TimeSpan BreakTimeRemaining { get; private set; }
    public DateTime? PauseUntil { get; private set; }

    public event Action<TimeSpan, BreakType>? Tick;
    public event Action<BreakType>? BreakStarted;
    public event Action? BreakEnded;
    public event Action<IntervalState>? StateChanged;

    public IntervalManager(AppSettings settings)
    {
        _settings = settings;
        MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        LongTimeRemaining = TimeSpan.FromMinutes(_settings.LongIntervalMinutes);

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void TriggerBreakNow(BreakType type = BreakType.MicroEyeBreak)
    {
        if (State == IntervalState.OnBreak) return;

        ActiveBreakType = type;
        BreakTimeRemaining = type == BreakType.MicroEyeBreak
            ? TimeSpan.FromSeconds(_settings.BreakSeconds)
            : TimeSpan.FromMinutes(_settings.LongBreakMinutes);

        SetState(IntervalState.OnBreak);
        BreakStarted?.Invoke(ActiveBreakType);
    }

    public void SkipBreak()
    {
        if (State != IntervalState.OnBreak) return;

        BreakEnded?.Invoke();
        SetState(IntervalState.Working);
        ResetAfterBreak(ActiveBreakType);
    }

    public void CompleteBreak()
    {
        if (State != IntervalState.OnBreak) return;

        BreakEnded?.Invoke();
        SetState(IntervalState.Working);
        ResetAfterBreak(ActiveBreakType);
    }

    public void SnoozeBreak(BreakType breakType, TimeSpan snoozeDuration)
    {
        if (State != IntervalState.OnBreak) return;

        BreakEnded?.Invoke();
        SetState(IntervalState.Working);

        if (breakType == BreakType.LongMovementBreak)
        {
            LongTimeRemaining = snoozeDuration;
            if (MicroTimeRemaining <= TimeSpan.Zero)
            {
                MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
            }
        }
        else
        {
            MicroTimeRemaining = snoozeDuration;
        }
    }

    private void ResetAfterBreak(BreakType completedBreak)
    {
        if (completedBreak == BreakType.LongMovementBreak)
        {
            LongTimeRemaining = TimeSpan.FromMinutes(_settings.LongIntervalMinutes);
            MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        }
        else
        {
            MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        }
    }

    public void Pause(TimeSpan? duration = null)
    {
        PauseUntil = duration.HasValue ? DateTime.Now.Add(duration.Value) : null;
        SetState(IntervalState.Paused);
    }

    public void Resume()
    {
        PauseUntil = null;
        SetState(IntervalState.Working);
        MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
    }

    public void ResetIntervals()
    {
        MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        LongTimeRemaining = TimeSpan.FromMinutes(_settings.LongIntervalMinutes);
        if (State != IntervalState.Paused)
        {
            SetState(IntervalState.Working);
        }
    }

    public void StartStudySession()
    {
        if (State == IntervalState.OnBreak)
        {
            BreakEnded?.Invoke();
        }

        PauseUntil = null;
        MicroTimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        LongTimeRemaining = TimeSpan.FromMinutes(_settings.LongIntervalMinutes);
        SetState(IntervalState.Working);

        if (_settings.LongBreakEnabled && LongTimeRemaining < MicroTimeRemaining)
        {
            Tick?.Invoke(LongTimeRemaining, BreakType.LongMovementBreak);
        }
        else
        {
            Tick?.Invoke(MicroTimeRemaining, BreakType.MicroEyeBreak);
        }
    }

    private void SetState(IntervalState newState)
    {
        if (State != newState)
        {
            State = newState;
            StateChanged?.Invoke(State);
        }
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (State == IntervalState.Paused)
        {
            if (PauseUntil.HasValue && DateTime.Now >= PauseUntil.Value)
            {
                Resume();
            }
            return;
        }

        if (State == IntervalState.Working)
        {
            if (_settings.IdleDetectionEnabled)
            {
                var idleTime = IdleDetector.GetIdleTime();
                if (idleTime.TotalMinutes >= _settings.IdleThresholdMinutes)
                {
                    return; // User is idle away from keyboard
                }
            }

            // Decrement long interval first if enabled
            if (_settings.LongBreakEnabled)
            {
                LongTimeRemaining = LongTimeRemaining.Subtract(TimeSpan.FromSeconds(1));
                if (LongTimeRemaining <= TimeSpan.Zero)
                {
                    TriggerBreakNow(BreakType.LongMovementBreak);
                    return;
                }
            }

            // Decrement micro interval
            MicroTimeRemaining = MicroTimeRemaining.Subtract(TimeSpan.FromSeconds(1));
            if (MicroTimeRemaining <= TimeSpan.Zero)
            {
                TriggerBreakNow(BreakType.MicroEyeBreak);
                return;
            }

            // Emit tick with the nearest upcoming break
            if (_settings.LongBreakEnabled && LongTimeRemaining < MicroTimeRemaining)
            {
                Tick?.Invoke(LongTimeRemaining, BreakType.LongMovementBreak);
            }
            else
            {
                Tick?.Invoke(MicroTimeRemaining, BreakType.MicroEyeBreak);
            }
        }
    }
}
