using System;
using System.Windows.Threading;

namespace DailyInterval;

public enum IntervalState
{
    Working,
    OnBreak,
    Paused
}

public class IntervalManager
{
    private readonly DispatcherTimer _timer;
    private readonly AppSettings _settings;

    public IntervalState State { get; private set; } = IntervalState.Working;
    public TimeSpan TimeRemaining { get; private set; }
    public DateTime? PauseUntil { get; private set; }

    public event Action<TimeSpan>? Tick;
    public event Action? BreakStarted;
    public event Action? BreakEnded;
    public event Action<IntervalState>? StateChanged;

    public IntervalManager(AppSettings settings)
    {
        _settings = settings;
        TimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void TriggerBreakNow()
    {
        if (State == IntervalState.OnBreak) return;

        SetState(IntervalState.OnBreak);
        TimeRemaining = TimeSpan.FromSeconds(_settings.BreakSeconds);
        BreakStarted?.Invoke();
    }

    public void SkipBreak()
    {
        if (State != IntervalState.OnBreak) return;

        BreakEnded?.Invoke();
        SetState(IntervalState.Working);
        TimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
    }

    public void CompleteBreak()
    {
        if (State != IntervalState.OnBreak) return;

        BreakEnded?.Invoke();
        SetState(IntervalState.Working);
        TimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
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
        TimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
    }

    public void ResetInterval()
    {
        TimeRemaining = TimeSpan.FromMinutes(_settings.IntervalMinutes);
        if (State != IntervalState.Paused)
        {
            SetState(IntervalState.Working);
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
            // Check idle detection
            if (_settings.IdleDetectionEnabled)
            {
                var idleTime = IdleDetector.GetIdleTime();
                if (idleTime.TotalMinutes >= _settings.IdleThresholdMinutes)
                {
                    // User has stepped away: pause countdown so they aren't greeted with a break right when returning
                    return;
                }
            }

            TimeRemaining = TimeRemaining.Subtract(TimeSpan.FromSeconds(1));
            if (TimeRemaining <= TimeSpan.Zero)
            {
                TriggerBreakNow();
            }
            else
            {
                Tick?.Invoke(TimeRemaining);
            }
        }
    }
}
