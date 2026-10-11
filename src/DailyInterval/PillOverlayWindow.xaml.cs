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
using System.Windows.Media.Effects;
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
    private double _skipHoldFraction;
    private const double SkipHoldDurationMs = 2000.0;
    private const double RelievedHoldFraction = 0.3;
    private static readonly Random _guiltRandom = new();

    private bool _showingGuilt;
    private int _bubbleVersion;

    private static readonly SolidColorBrush AccentBrush = Frozen(WpfColor.FromRgb(0x38, 0xBD, 0xF8));
    private static readonly SolidColorBrush AccentBubbleBg = Frozen(WpfColor.FromRgb(0x1A, 0x2A, 0x3D));
    private static readonly SolidColorBrush AccentBubbleText = Frozen(WpfColor.FromRgb(0xBA, 0xE6, 0xFD));
    private static readonly SolidColorBrush GuiltRed = Frozen(WpfColor.FromRgb(0xEF, 0x44, 0x44));
    private static readonly SolidColorBrush GuiltBubbleBg = Frozen(WpfColor.FromArgb(0xF0, 0x2A, 0x12, 0x15));
    private static readonly SolidColorBrush GuiltBubbleText = Frozen(WpfColor.FromRgb(0xFC, 0xA5, 0xA5));
    private static readonly SolidColorBrush SuccessGreen = Frozen(WpfColor.FromRgb(0x34, 0xD3, 0x99));
    private static readonly SolidColorBrush MutedText = Frozen(WpfColor.FromRgb(0x94, 0xA3, 0xB8));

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
            UpdateChecklistProgress();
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
        TriggerAmbientGreeting();
    }

    private static SolidColorBrush Frozen(WpfColor color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private void OnMascotReaction(string message)
    {
        ShowBubble(message, warning: _showingGuilt);
    }

    /// <summary>Pops Blinky's speech bubble over the subtitle, then fades it out.</summary>
    private void ShowBubble(string message, bool warning, int visibleMs = 1500)
    {
        int version = ++_bubbleVersion;

        SolidColorBrush accent = warning ? GuiltRed : AccentBrush;
        ReactionLabel.Text = message;
        ReactionBadge.Background = warning ? GuiltBubbleBg : AccentBubbleBg;
        ReactionBadge.BorderBrush = accent;
        ReactionTail.Fill = accent;
        ReactionIcon.Fill = accent;
        ReactionLabel.Foreground = warning ? GuiltBubbleText : AccentBubbleText;

        ReactionBubble.Visibility = Visibility.Visible;

        var pop = new DoubleAnimation
        {
            From = 0.6,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(260),
            EasingFunction = new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut }
        };
        ReactionBubbleScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        ReactionBubbleScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);

        var bubbleFade = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(visibleMs + 400)
        };
        bubbleFade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        bubbleFade.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(120))));
        bubbleFade.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(visibleMs))));
        bubbleFade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(visibleMs + 400))));
        bubbleFade.Completed += (s, e) =>
        {
            if (version == _bubbleVersion)
            {
                ReactionBubble.Visibility = Visibility.Collapsed;
            }
        };
        ReactionBubble.BeginAnimation(OpacityProperty, bubbleFade);

        // The subtitle steps aside while the bubble is up
        var subtitleFade = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(visibleMs + 500)
        };
        subtitleFade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(100))));
        subtitleFade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(visibleMs + 300))));
        subtitleFade.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(visibleMs + 500))));
        SubtitleText.BeginAnimation(OpacityProperty, subtitleFade);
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

    private void TriggerAmbientGreeting()
    {
        var context = SystemContextDetector.GetSnapshot();
        if (context.IsLateNight)
        {
            Mascot.PlayMood(MascotMood.Bloodshot, "It's late! Rest those eyes.");
        }
        else if (context.IsHeavyWorkload)
        {
            Mascot.PlayMood(MascotMood.Overworked, "Heavy workload today! Deep breath.");
        }
        else
        {
            switch (context.Period)
            {
                case TimePeriod.Morning:
                    Mascot.PlayMood(MascotMood.Happy, "Good morning! Fresh stretch?");
                    break;
                case TimePeriod.Afternoon:
                    Mascot.PlayMood(MascotMood.Starstruck, "Afternoon boost time!");
                    break;
                case TimePeriod.Evening:
                    Mascot.PlayMood(MascotMood.Cool, "Great progress today!");
                    break;
                default:
                    Mascot.PlayMood(MascotMood.Neutral, "Breathe in, breathe out.");
                    break;
            }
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

        if (_remainingSeconds > 0 && _settings.SoundEnabled)
        {
            SoundService.PlayTick();
        }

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

            // Celebrate completion with premium emerald green theme!
            ApplyCompletionGreenTheme();

            if (_breakType == BreakType.MicroEyeBreak)
            {
                RunTitle.Text = "Eyes refreshed!";
                RunSubtitle.Text = "Great job!";
                Mascot.CelebrateLookingDone();
            }
            else
            {
                RunTitle.Text = "All done!";
                RunSubtitle.Text = "Great work!";
                Mascot.CelebrateAllDone();
            }

            if (_settings.SoundEnabled)
            {
                SoundService.PlayBreakEnd();
            }

            // Allow the user to enjoy the mascot victory animation before sailing away
            await Task.Delay(2600);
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
        RunSubtitle.Foreground = AccentBrush;
    }

    private void UpdateChecklistProgress()
    {
        if (_checklistItems == null) return;

        int done = _checklistItems.Count(i => i.IsChecked);
        int total = _checklistItems.Count;
        ChecklistProgressLabel.Text = $"{done} / {total}";

        double fraction = total == 0 ? 1.0 : (double)done / total;
        ChecklistProgressScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation
        {
            To = fraction,
            Duration = TimeSpan.FromMilliseconds(320),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private void UpdateCountdownLabel()
    {
        int sec = Math.Max(0, _remainingSeconds);
        if (_breakType == BreakType.LongMovementBreak && sec >= 60)
        {
            int mins = (int)Math.Ceiling(sec / 60.0);
            CountdownLabel.Text = $"{mins}m";
            CountdownLabel.FontSize = 13;
        }
        else
        {
            CountdownLabel.Text = sec.ToString();
            CountdownLabel.FontSize = 15;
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

        UpdateChecklistProgress();

        if (_breakType == BreakType.LongMovementBreak &&
            _settings.LongBreakRequireChecklistCompletion)
        {
            if (AreAllChecklistItemsCompleted())
            {
                BtnSkip.ToolTip = "Finish break";
                Mascot.PlayMood(MascotMood.Smug, "Checklist done! Absolute unit!");

                if (_remainingSeconds <= 0 && !_isWaitingToStart && !_isClosing)
                {
                    ApplyCompletionGreenTheme();
                    RunTitle.Text = "All done!";
                    RunSubtitle.Text = "Great work!";
                    if (_settings.SoundEnabled)
                    {
                        SoundService.PlayBreakEnd();
                    }
                    await Task.Delay(2600);
                    if (!_isClosing && AreAllChecklistItemsCompleted())
                    {
                        SailAway(completedNaturally: true);
                    }
                }
                else if (_remainingSeconds > 0)
                {
                    RunSubtitle.Text = "All done • Resting";
                    RunSubtitle.Foreground = MutedText;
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
                    RunSubtitle.Foreground = MutedText;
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
        _skipHoldFraction = fraction;
        UpdateSkipHoldArc(fraction);

        // Blinky panics more the longer you hold
        Mascot.ReactToSkipHold(fraction);

        if (elapsed >= SkipHoldDurationMs)
        {
            CancelSkipHold();
            TriggerGuiltSkip();
        }
    }

    private void OnSkipPreviewMouseUp(object sender, WpfMouseButtonEventArgs e)
    {
        if (_isClosing) return;
        EndSkipHold(showHint: true);
    }

    private void OnSkipMouseLeave(object sender, WpfMouseEventArgs e)
    {
        if (_isClosing) return;
        EndSkipHold(showHint: false);
    }

    /// <summary>The user let go before the hold completed.</summary>
    private void EndSkipHold(bool showHint)
    {
        if (_skipHoldTimer == null) return;

        double fraction = _skipHoldFraction;
        CancelSkipHold();

        if (fraction >= RelievedHoldFraction)
        {
            Mascot.Relieved();
        }
        else
        {
            Mascot.ReleaseMood();
            if (showHint)
            {
                FlashHoldRequirementHint();
            }
        }
    }

    private void CancelSkipHold()
    {
        if (_skipHoldTimer != null)
        {
            _skipHoldTimer.Stop();
            _skipHoldTimer.Tick -= OnSkipHoldTimerTick;
            _skipHoldTimer = null;
        }
        _skipHoldFraction = 0.0;
        SkipHoldTrack.Visibility = Visibility.Collapsed;
        UpdateSkipHoldArc(0.0);
    }

    private void FlashHoldRequirementHint()
    {
        ShowBubble("Hold 2s to skip", warning: true, visibleMs: 1200);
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
        RunSubtitle.Foreground = GuiltRed;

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
        RunSubtitle.Foreground = MutedText;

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
            Mascot.ReleaseMood();
        }
        else
        {
            SnoozePanel.Visibility = Visibility.Visible;
            CaretIcon.Data = Geometry.Parse("M 2.5,4.5 L 6,8 L 9.5,4.5");

            // Blinky side-eyes you for even considering it
            Mascot.HoldMood(MascotMood.Judging);
            ShowBubble("Oh, we're snoozing?", warning: false);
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
        Mascot.FallAsleep(guiltMsg);

        RunTitle.Text = $"Snoozed {(int)duration.TotalMinutes}m";
        RunSubtitle.Text = guiltMsg;
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0xF5, 0x9E, 0x0B));

        await Task.Delay(1800);
        ExecuteSailAwaySnooze(duration);
    }

    private void ApplyGuiltVisuals()
    {
        _showingGuilt = true;

        var borderAnim = new ColorAnimation
        {
            To = WpfColor.FromRgb(0xEF, 0x44, 0x44),
            Duration = TimeSpan.FromMilliseconds(350)
        };
        var currentBrush = new SolidColorBrush(WpfColor.FromRgb(0x25, 0x29, 0x38));
        PillCardBorder.BorderBrush = currentBrush;
        currentBrush.BeginAnimation(SolidColorBrush.ColorProperty, borderAnim);

        GlowStop.BeginAnimation(GradientStop.ColorProperty, new ColorAnimation
        {
            To = WpfColor.FromArgb(0x40, 0xEF, 0x44, 0x44),
            Duration = TimeSpan.FromMilliseconds(350)
        });

        ProgressArc.Stroke = GuiltRed;
        CountdownLabel.Foreground = GuiltRed;
    }

    private string GetGuiltSkipMessage()
    {
        if (_breakType == BreakType.LongMovementBreak)
        {
            string[] longSkipPhrases = new[]
            {
                "Your spine filed a complaint",
                "Shrimp posture: unlocked",
                "Blinky saw that.",
                "Skipping leg day AND back day?",
                "Your chair misses you less",
                "Bold choice. Wrong, but bold."
            };
            return longSkipPhrases[_guiltRandom.Next(longSkipPhrases.Length)];
        }
        else
        {
            string[] microSkipPhrases = new[]
            {
                "Eye strain +1",
                "Blinky will remember this.",
                "Your eyes wanted 20 seconds...",
                "Squint mode: activated",
                "Fine. Stare at pixels.",
                "Who needs eyes anyway"
            };
            return microSkipPhrases[_guiltRandom.Next(microSkipPhrases.Length)];
        }
    }

    private string GetGuiltSnoozeMessage(TimeSpan duration)
    {
        int minutes = (int)duration.TotalMinutes;
        string[] snoozePhrases = new[]
        {
            $"Another {minutes}m hunched over...",
            "Shrimp posture: extended",
            "Fine. Blinky naps too.",
            "Posture status: compressed",
            "Blinky will wait. Forever."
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
        double cx = 23;
        double cy = 23;
        double r = 20;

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

    private void ApplyCompletionGreenTheme()
    {
        // 1. Premium Emerald Glass Background
        var greenBg = new LinearGradientBrush(
            WpfColor.FromArgb(0xFA, 0x06, 0x24, 0x18), // Deep obsidian emerald
            WpfColor.FromArgb(0xF8, 0x03, 0x14, 0x0D), // Dark forest glass
            new WpfPoint(0, 0),
            new WpfPoint(0, 1)
        );
        greenBg.Freeze();
        PillCardBorder.Background = greenBg;

        // 2. Glowing Emerald Border
        var greenBorder = new LinearGradientBrush(
            new GradientStopCollection
            {
                new GradientStop(WpfColor.FromArgb(0xEE, 0x34, 0xD3, 0x99), 0.0), // Bright mint highlight
                new GradientStop(WpfColor.FromArgb(0x99, 0x10, 0xB9, 0x81), 0.35), // Emerald
                new GradientStop(WpfColor.FromArgb(0x44, 0x05, 0x96, 0x69), 1.0)   // Deep emerald
            },
            new WpfPoint(0, 0),
            new WpfPoint(0.8, 1)
        );
        greenBorder.Freeze();
        PillCardBorder.BorderBrush = greenBorder;

        // 3. Ambient Emerald Bloom Drop Shadow
        PillCardBorder.Effect = new DropShadowEffect
        {
            BlurRadius = 46,
            ShadowDepth = 6,
            Direction = 270,
            Color = WpfColor.FromRgb(0x10, 0xB9, 0x81),
            Opacity = 0.55
        };

        // 4. Background Radial Glow aura behind Blinky
        GlowStop.Color = WpfColor.FromArgb(0x55, 0x34, 0xD3, 0x99);

        // 5. Success Checkmark in Countdown Circle
        CountdownLabel.Text = "✓";
        CountdownLabel.FontSize = 19;
        CountdownLabel.Foreground = SuccessGreen;

        // 6. Complete Emerald Ring
        ProgressArc.Stroke = SuccessGreen;
        UpdateProgressArc(1.0);

        // 7. High-legibility text colors
        RunTitle.Foreground = Frozen(WpfColor.FromRgb(0xF0, 0xFD, 0xF4));
        RunSubtitle.Foreground = SuccessGreen;
    }
}
