using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using WpfColor = System.Windows.Media.Color;
using WpfPoint = System.Windows.Point;
using WpfSize = System.Windows.Size;
using WpfMouseEventArgs = System.Windows.Input.MouseEventArgs;
using WpfMouseButtonEventArgs = System.Windows.Input.MouseButtonEventArgs;

namespace DailyInterval;

public class ChecklistViewModelItem
{
    public string Text { get; set; } = "";
    public bool IsChecked { get; set; }
}

public partial class PillOverlayWindow : Window
{
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_NOACTIVATE = 0x08000000;
    private const int WS_EX_TOOLWINDOW = 0x00000080;

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    private readonly IntervalManager _intervalManager;
    private readonly AppSettings _settings;
    private readonly BreakType _breakType;
    private readonly DispatcherTimer _countdownTimer;
    private readonly int _totalSeconds;
    private int _remainingSeconds;
    private bool _isClosing;
    private bool _isWaitingToStart;
    private ObservableCollection<ChecklistViewModelItem>? _checklistItems;

    private DispatcherTimer? _skipHoldTimer;
    private DateTime _skipHoldStartTime;
    private const double SkipHoldDurationMs = 2000.0;
    private static readonly Random _guiltRandom = new();

    public MascotControl MascotControl => Mascot;
    public FrameworkElement SkipContainerControl => SkipContainer;

    public PillOverlayWindow(IntervalManager intervalManager, AppSettings settings, BreakType breakType)
    {
        InitializeComponent();
        _intervalManager = intervalManager;
        _settings = settings;
        _breakType = breakType;

        Mascot.ReactionOccurred += OnMascotReaction;

        if (_breakType == BreakType.MicroEyeBreak)
        {
            _totalSeconds = _settings.BreakSeconds;
            RunTitle.Text = "Rest eyes";
            RunSubtitle.Text = "20ft away";
            ChecklistContainer.Visibility = Visibility.Collapsed;
            ActionButtonsContainer.Visibility = Visibility.Collapsed;

            if (_settings.StrictModeMicroBreaks)
            {
                SkipContainer.Visibility = Visibility.Collapsed;
            }
        }
        else
        {
            _totalSeconds = _settings.LongBreakMinutes * 60;
            RunTitle.Text = "Move & stretch";
            ChecklistContainer.Visibility = Visibility.Visible;

            if (_settings.LongBreakManualStart)
            {
                _isWaitingToStart = true;
                RunSubtitle.Text = "Press start";
                ActionButtonsContainer.Visibility = Visibility.Visible;
            }
            else
            {
                _isWaitingToStart = false;
                RunSubtitle.Text = "Step away";
                ActionButtonsContainer.Visibility = Visibility.Collapsed;
            }

            var items = new ObservableCollection<ChecklistViewModelItem>();
            foreach (var itemText in _settings.ChecklistItems)
            {
                items.Add(new ChecklistViewModelItem { Text = itemText, IsChecked = false });
            }
            _checklistItems = items;
            ChecklistItemsView.ItemsSource = _checklistItems;
        }

        _remainingSeconds = _totalSeconds;
        UpdateCountdownLabel();

        _countdownTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _countdownTimer.Tick += OnCountdownTick;

        SourceInitialized += OnSourceInitialized;
        Loaded += OnLoaded;
    }

    private void OnMascotReaction(string message)
    {
        ReactionLabel.Text = message;
        ReactionBadge.Visibility = Visibility.Visible;
        ReactionBadge.Opacity = 1.0;

        var fadeAnim = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            BeginTime = TimeSpan.FromMilliseconds(1400),
            Duration = TimeSpan.FromMilliseconds(400)
        };
        fadeAnim.Completed += (s, e) =>
        {
            if (ReactionBadge.Opacity <= 0.05)
            {
                ReactionBadge.Visibility = Visibility.Collapsed;
            }
        };
        ReactionBadge.BeginAnimation(OpacityProperty, fadeAnim);
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        var helper = new WindowInteropHelper(this);
        int currentExStyle = GetWindowLong(helper.Handle, GWL_EXSTYLE);
        SetWindowLong(helper.Handle, GWL_EXSTYLE, currentExStyle | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW);

        PositionAtTopCenter();
    }

    private void PositionAtTopCenter()
    {
        double screenWidth = SystemParameters.PrimaryScreenWidth;
        Left = (screenWidth - Width) / 2;
        Top = 14;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PositionAtTopCenter();
        UpdateProgressArc(1.0);
        AnimateEntrance();

        if (_settings.SoundEnabled)
        {
            SoundService.PlayBreakStart();
        }

        if (!_isWaitingToStart)
        {
            _countdownTimer.Start();
        }
    }

    private void AnimateEntrance()
    {
        var slideAnimation = new DoubleAnimation
        {
            From = -80,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(400),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        var fadeAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(350)
        };

        ContainerTranslate.BeginAnimation(TranslateTransform.YProperty, slideAnimation);
        RootContainer.BeginAnimation(OpacityProperty, fadeAnimation);
    }

    private async void OnCountdownTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        UpdateCountdownLabel();

        double fraction = (double)_remainingSeconds / _totalSeconds;
        UpdateProgressArc(Math.Max(0.0, fraction));

        if (_remainingSeconds <= 0)
        {
            if (_breakType == BreakType.LongMovementBreak &&
                _settings.LongBreakRequireChecklistCompletion &&
                !AreAllChecklistItemsCompleted())
            {
                _countdownTimer.Stop();
                _remainingSeconds = 0;
                UpdateCountdownLabel();
                UpdateProgressArc(0.0);
                ShowWaitingForChecklistUI();
                return;
            }

            _countdownTimer.Stop();
            _remainingSeconds = 0;
            UpdateCountdownLabel();
            UpdateProgressArc(0.0);

            // Celebrate completion!
            if (_breakType == BreakType.MicroEyeBreak)
            {
                RunTitle.Text = "Eyes refreshed!";
                RunSubtitle.Text = "Great job!";
                RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x34, 0xD3, 0x99));
                Mascot.CelebrateLookingDone();
            }
            else
            {
                RunTitle.Text = "All done!";
                RunSubtitle.Text = "Great work!";
                RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x34, 0xD3, 0x99));
                Mascot.CelebrateAllDone();
            }

            if (_settings.SoundEnabled)
            {
                SoundService.PlayBreakEnd();
            }

            // Allow the user to enjoy the mascot victory animation before sailing away
            await Task.Delay(2300);
            if (!_isClosing)
            {
                SailAway(completedNaturally: true);
            }
        }
    }

    private bool AreAllChecklistItemsCompleted()
    {
        if (_checklistItems == null || _checklistItems.Count == 0) return true;
        return _checklistItems.All(i => i.IsChecked);
    }

    private void ShowWaitingForChecklistUI()
    {
        RunSubtitle.Text = "Complete checklist";
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x38, 0xBD, 0xF8));
    }

    private void UpdateCountdownLabel()
    {
        int sec = Math.Max(0, _remainingSeconds);
        if (_breakType == BreakType.LongMovementBreak && sec >= 60)
        {
            int mins = (int)Math.Ceiling(sec / 60.0);
            CountdownLabel.Text = $"{mins}m";
            CountdownLabel.FontSize = 11.5;
        }
        else
        {
            CountdownLabel.Text = sec.ToString();
            CountdownLabel.FontSize = 13.5;
        }
    }

    private async void OnCheckItemClicked(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.CheckBox cb)
        {
            if (cb.DataContext is ChecklistViewModelItem item)
            {
                item.IsChecked = cb.IsChecked == true;
            }

            if (cb.IsChecked == true)
            {
                // Cheer with mascot reaction when ticking boxes!
                Mascot.CelebrateCheckItem();

                if (_settings.SoundEnabled)
                {
                    SoundService.PlayCheckmark();
                }
            }
        }

        if (_breakType == BreakType.LongMovementBreak &&
            _settings.LongBreakRequireChecklistCompletion)
        {
            if (AreAllChecklistItemsCompleted())
            {
                BtnSkip.ToolTip = "Finish break";
                Mascot.CelebrateAllDone();

                if (_remainingSeconds <= 0 && !_isWaitingToStart && !_isClosing)
                {
                    RunTitle.Text = "All done!";
                    RunSubtitle.Text = "Great work!";
                    RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x34, 0xD3, 0x99));
                    await Task.Delay(2200);
                    if (!_isClosing && AreAllChecklistItemsCompleted())
                    {
                        SailAway(completedNaturally: true);
                    }
                }
                else if (_remainingSeconds > 0)
                {
                    RunSubtitle.Text = "All done • Resting";
                    RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x94, 0xA3, 0xB8));
                }
            }
            else
            {
                BtnSkip.ToolTip = "Hold 2s to skip break";
                if (_remainingSeconds <= 0)
                {
                    ShowWaitingForChecklistUI();
                }
                else
                {
                    RunSubtitle.Text = "Step away";
                    RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x94, 0xA3, 0xB8));
                }
            }
        }
    }

    private void OnSkipPreviewMouseDown(object sender, WpfMouseButtonEventArgs e)
    {
        if (_isClosing) return;

        // If break was already naturally completed (e.g. all checklist items ticked), allow immediate finish
        bool completed = _breakType == BreakType.LongMovementBreak && AreAllChecklistItemsCompleted();
        if (completed)
        {
            SailAway(completedNaturally: true);
            return;
        }

        e.Handled = true;
        _skipHoldStartTime = DateTime.UtcNow;
        SkipHoldTrack.Visibility = Visibility.Visible;
        UpdateSkipHoldArc(0.02);

        _skipHoldTimer?.Stop();
        _skipHoldTimer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(20)
        };
        _skipHoldTimer.Tick += OnSkipHoldTimerTick;
        _skipHoldTimer.Start();
    }

    private void OnSkipHoldTimerTick(object? sender, EventArgs e)
    {
        if (_isClosing)
        {
            CancelSkipHold();
            return;
        }

        double elapsed = (DateTime.UtcNow - _skipHoldStartTime).TotalMilliseconds;
        double fraction = Math.Clamp(elapsed / SkipHoldDurationMs, 0.0, 1.0);
        UpdateSkipHoldArc(fraction);

        if (elapsed >= SkipHoldDurationMs)
        {
            CancelSkipHold();
            TriggerGuiltSkip();
        }
    }

    private void OnSkipPreviewMouseUp(object sender, WpfMouseButtonEventArgs e)
    {
        if (_isClosing) return;
        double elapsed = (DateTime.UtcNow - _skipHoldStartTime).TotalMilliseconds;
        CancelSkipHold();

        if (elapsed > 40 && elapsed < SkipHoldDurationMs)
        {
            FlashHoldRequirementHint();
        }
    }

    private void OnSkipMouseLeave(object sender, WpfMouseEventArgs e)
    {
        if (_isClosing) return;
        CancelSkipHold();
    }

    private void CancelSkipHold()
    {
        if (_skipHoldTimer != null)
        {
            _skipHoldTimer.Stop();
            _skipHoldTimer.Tick -= OnSkipHoldTimerTick;
            _skipHoldTimer = null;
        }
        SkipHoldTrack.Visibility = Visibility.Collapsed;
        UpdateSkipHoldArc(0.0);
    }

    private void FlashHoldRequirementHint()
    {
        ReactionLabel.Text = "Hold 2s to skip";
        ReactionBadge.Background = new SolidColorBrush(WpfColor.FromArgb(0xF0, 0x2A, 0x12, 0x15));
        ReactionBadge.BorderBrush = new SolidColorBrush(WpfColor.FromRgb(0xEF, 0x44, 0x44));
        ReactionLabel.Foreground = new SolidColorBrush(WpfColor.FromRgb(0xFC, 0xA5, 0xA5));
        ReactionIcon.Fill = new SolidColorBrush(WpfColor.FromRgb(0xEF, 0x44, 0x44));

        ReactionBadge.Visibility = Visibility.Visible;
        ReactionBadge.Opacity = 1.0;

        var fadeAnim = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            BeginTime = TimeSpan.FromMilliseconds(1200),
            Duration = TimeSpan.FromMilliseconds(400)
        };
        fadeAnim.Completed += (s, e) =>
        {
            if (ReactionBadge.Opacity <= 0.05)
            {
                ReactionBadge.Visibility = Visibility.Collapsed;
            }
        };
        ReactionBadge.BeginAnimation(OpacityProperty, fadeAnim);
    }

    private async void TriggerGuiltSkip()
    {
        if (_isClosing) return;
        _isClosing = true;
        _countdownTimer.Stop();

        ApplyGuiltVisuals();

        string guiltMsg = GetGuiltSkipMessage();
        Mascot.Disappoint(guiltMsg);

        RunTitle.Text = "Skipped break";
        RunSubtitle.Text = guiltMsg;
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0xEF, 0x44, 0x44));

        await Task.Delay(1800);
        ExecuteSailAway(completedNaturally: false);
    }

    private void OnSkipClicked(object sender, RoutedEventArgs e)
    {
        if (_isClosing) return;
        bool completed = _breakType == BreakType.LongMovementBreak && AreAllChecklistItemsCompleted();
        if (completed)
        {
            SailAway(completedNaturally: true);
        }
        else
        {
            TriggerGuiltSkip();
        }
    }

    private void OnStartBreakClicked(object sender, RoutedEventArgs e)
    {
        if (!_isWaitingToStart || _isClosing) return;

        _isWaitingToStart = false;
        ActionButtonsContainer.Visibility = Visibility.Collapsed;
        RunSubtitle.Text = "Step away";
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x94, 0xA3, 0xB8));

        Mascot.Cheer("Let's stretch!");

        if (_settings.SoundEnabled)
        {
            SoundService.PlayCheckmark();
        }

        _countdownTimer.Start();
    }

    private void OnSnoozeDropdownClicked(object sender, RoutedEventArgs e)
    {
        if (_isClosing) return;

        bool isCurrentlyOpen = SnoozePanel.Visibility == Visibility.Visible;
        if (isCurrentlyOpen)
        {
            SnoozePanel.Visibility = Visibility.Collapsed;
            CaretIcon.Data = Geometry.Parse("M 2.5,7 L 6,3.5 L 9.5,7");
        }
        else
        {
            SnoozePanel.Visibility = Visibility.Visible;
            CaretIcon.Data = Geometry.Parse("M 2.5,4.5 L 6,8 L 9.5,4.5");
        }
    }

    private void OnSnooze5MinClicked(object sender, RoutedEventArgs e) => Snooze(TimeSpan.FromMinutes(5));
    private void OnSnooze10MinClicked(object sender, RoutedEventArgs e) => Snooze(TimeSpan.FromMinutes(10));
    private void OnSnooze15MinClicked(object sender, RoutedEventArgs e) => Snooze(TimeSpan.FromMinutes(15));
    private void OnSnooze30MinClicked(object sender, RoutedEventArgs e) => Snooze(TimeSpan.FromMinutes(30));

    private async void Snooze(TimeSpan duration)
    {
        if (_isClosing) return;
        _isClosing = true;
        _countdownTimer.Stop();

        ApplyGuiltVisuals();

        string guiltMsg = GetGuiltSnoozeMessage(duration);
        Mascot.Disappoint(guiltMsg);

        RunTitle.Text = $"Snoozed {(int)duration.TotalMinutes}m";
        RunSubtitle.Text = guiltMsg;
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0xF5, 0x9E, 0x0B));

        await Task.Delay(1800);
        ExecuteSailAwaySnooze(duration);
    }

    private void ApplyGuiltVisuals()
    {
        var guiltRed = new SolidColorBrush(WpfColor.FromRgb(0xEF, 0x44, 0x44));
        var guiltBg = new SolidColorBrush(WpfColor.FromArgb(0xF0, 0x2A, 0x12, 0x15));
        var guiltText = new SolidColorBrush(WpfColor.FromRgb(0xFC, 0xA5, 0xA5));

        var borderAnim = new ColorAnimation
        {
            To = WpfColor.FromRgb(0xEF, 0x44, 0x44),
            Duration = TimeSpan.FromMilliseconds(350)
        };
        var currentBrush = new SolidColorBrush(WpfColor.FromRgb(0x25, 0x29, 0x38));
        PillCardBorder.BorderBrush = currentBrush;
        currentBrush.BeginAnimation(SolidColorBrush.ColorProperty, borderAnim);

        ProgressArc.Stroke = guiltRed;
        CountdownLabel.Foreground = guiltRed;

        ReactionBadge.Background = guiltBg;
        ReactionBadge.BorderBrush = guiltRed;
        ReactionLabel.Foreground = guiltText;
        ReactionIcon.Fill = guiltRed;
    }

    private string GetGuiltSkipMessage()
    {
        if (_breakType == BreakType.LongMovementBreak)
        {
            string[] longSkipPhrases = new[]
            {
                "Your spine will remember this... 🦐",
                "Blinky is disappointed 🦉💔",
                "Posture status: hunched :(",
                "Another break skipped...",
                "Blinky sighs... 🦉💨"
            };
            return longSkipPhrases[_guiltRandom.Next(longSkipPhrases.Length)];
        }
        else
        {
            string[] microSkipPhrases = new[]
            {
                "Blinky is sad... 🥺",
                "Eye strain +1 👓",
                "Your eyes needed that rest...",
                "Blinky will miss you 🦉",
                "Don't forget to blink! 🥺"
            };
            return microSkipPhrases[_guiltRandom.Next(microSkipPhrases.Length)];
        }
    }

    private string GetGuiltSnoozeMessage(TimeSpan duration)
    {
        string[] snoozePhrases = new[]
        {
            "Another 5m hunched over...",
            "Your spine will remember this... 🦐",
            "Blinky sighs... 🦉💨",
            "Posture status: compressed :(",
            "Blinky will wait for you... 🥺"
        };
        return snoozePhrases[_guiltRandom.Next(snoozePhrases.Length)];
    }

    private void ExecuteSailAwaySnooze(TimeSpan duration)
    {
        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = -90,
            Duration = TimeSpan.FromMilliseconds(350),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        var fadeOut = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(300)
        };

        slideOut.Completed += (s, e) =>
        {
            Close();
            _intervalManager.SnoozeBreak(_breakType, duration);
        };

        ContainerTranslate.BeginAnimation(TranslateTransform.YProperty, slideOut);
        RootContainer.BeginAnimation(OpacityProperty, fadeOut);
    }

    private void SailAway(bool completedNaturally)
    {
        if (_isClosing) return;
        _isClosing = true;
        ExecuteSailAway(completedNaturally);
    }

    private void ExecuteSailAway(bool completedNaturally)
    {
        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = -90,
            Duration = TimeSpan.FromMilliseconds(350),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        var fadeOut = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(300)
        };

        slideOut.Completed += (s, e) =>
        {
            Close();
            if (completedNaturally)
            {
                _intervalManager.CompleteBreak();
            }
            else
            {
                _intervalManager.SkipBreak();
            }
        };

        ContainerTranslate.BeginAnimation(TranslateTransform.YProperty, slideOut);
        RootContainer.BeginAnimation(OpacityProperty, fadeOut);
    }

    private void UpdateSkipHoldArc(double fraction)
    {
        double cx = 16;
        double cy = 16;
        double r = 13;

        if (fraction <= 0.001)
        {
            SkipHoldArc.Data = null;
            return;
        }

        if (fraction >= 0.999)
        {
            var fullGeom = new StreamGeometry();
            using (var ctx = fullGeom.Open())
            {
                ctx.BeginFigure(new WpfPoint(cx, cy - r), true, false);
                ctx.ArcTo(new WpfPoint(cx, cy + r), new WpfSize(r, r), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new WpfPoint(cx, cy - r), new WpfSize(r, r), 0, false, SweepDirection.Clockwise, true, false);
            }
            fullGeom.Freeze();
            SkipHoldArc.Data = fullGeom;
            return;
        }

        double angle = 360.0 * fraction;
        double angleRad = (angle - 90) * Math.PI / 180.0;

        double endX = cx + r * Math.Cos(angleRad);
        double endY = cy + r * Math.Sin(angleRad);
        bool isLargeArc = angle > 180.0;

        var geom = new StreamGeometry();
        using (var ctx = geom.Open())
        {
            ctx.BeginFigure(new WpfPoint(cx, cy - r), false, false);
            ctx.ArcTo(new WpfPoint(endX, endY), new WpfSize(r, r), 0, isLargeArc, SweepDirection.Clockwise, true, false);
        }
        geom.Freeze();
        SkipHoldArc.Data = geom;
    }

    private void UpdateProgressArc(double fraction)
    {
        double cx = 19;
        double cy = 19;
        double r = 16;

        if (fraction <= 0.001)
        {
            ProgressArc.Data = null;
            return;
        }

        if (fraction >= 0.999)
        {
            var fullGeom = new StreamGeometry();
            using (var ctx = fullGeom.Open())
            {
                ctx.BeginFigure(new WpfPoint(cx, cy - r), true, false);
                ctx.ArcTo(new WpfPoint(cx, cy + r), new WpfSize(r, r), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new WpfPoint(cx, cy - r), new WpfSize(r, r), 0, false, SweepDirection.Clockwise, true, false);
            }
            fullGeom.Freeze();
            ProgressArc.Data = fullGeom;
            return;
        }

        double angle = 360.0 * fraction;
        double angleRad = (angle - 90) * Math.PI / 180.0;

        double endX = cx + r * Math.Cos(angleRad);
        double endY = cy + r * Math.Sin(angleRad);
        bool isLargeArc = angle > 180.0;

        var geom = new StreamGeometry();
        using (var ctx = geom.Open())
        {
            ctx.BeginFigure(new WpfPoint(cx, cy - r), false, false);
            ctx.ArcTo(new WpfPoint(endX, endY), new WpfSize(r, r), 0, isLargeArc, SweepDirection.Clockwise, true, false);
        }
        geom.Freeze();
        ProgressArc.Data = geom;
    }
}
