using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using WpfColor = System.Windows.Media.Color;
using WpfPoint = System.Windows.Point;
using WpfSize = System.Windows.Size;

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

    public PillOverlayWindow(IntervalManager intervalManager, AppSettings settings, BreakType breakType)
    {
        InitializeComponent();
        _intervalManager = intervalManager;
        _settings = settings;
        _breakType = breakType;

        if (_breakType == BreakType.MicroEyeBreak)
        {
            _totalSeconds = _settings.BreakSeconds;
            RunTitle.Text = "Rest eyes";
            RunSubtitle.Text = "20ft away";
            ChecklistContainer.Visibility = Visibility.Collapsed;
            ActionButtonsContainer.Visibility = Visibility.Collapsed;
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

    private void OnCountdownTick(object? sender, EventArgs e)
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
            SailAway(completedNaturally: true);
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
            CountdownLabel.FontSize = 9.5;
        }
        else
        {
            CountdownLabel.Text = sec.ToString();
            CountdownLabel.FontSize = 10.5;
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

            if (cb.IsChecked == true && _settings.SoundEnabled)
            {
                SoundService.PlayCheckmark();
            }
        }

        if (_breakType == BreakType.LongMovementBreak &&
            _settings.LongBreakRequireChecklistCompletion)
        {
            if (AreAllChecklistItemsCompleted())
            {
                BtnSkip.ToolTip = "Finish break";
                if (_remainingSeconds <= 0 && !_isWaitingToStart && !_isClosing)
                {
                    RunSubtitle.Text = "All done!";
                    RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x34, 0xD3, 0x99));
                    await Task.Delay(400);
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
                BtnSkip.ToolTip = "Skip break";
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

    private void OnSkipClicked(object sender, RoutedEventArgs e)
    {
        if (_isClosing) return;
        _countdownTimer.Stop();
        bool completed = _breakType == BreakType.LongMovementBreak && AreAllChecklistItemsCompleted();
        SailAway(completedNaturally: completed);
    }

    private void OnStartBreakClicked(object sender, RoutedEventArgs e)
    {
        if (!_isWaitingToStart || _isClosing) return;

        _isWaitingToStart = false;
        ActionButtonsContainer.Visibility = Visibility.Collapsed;
        RunSubtitle.Text = "Step away";
        RunSubtitle.Foreground = new SolidColorBrush(WpfColor.FromRgb(0x94, 0xA3, 0xB8));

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

    private void Snooze(TimeSpan duration)
    {
        if (_isClosing) return;
        _countdownTimer.Stop();
        SailAwaySnooze(duration);
    }

    private void SailAwaySnooze(TimeSpan duration)
    {
        if (_isClosing) return;
        _isClosing = true;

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

        if (completedNaturally && _settings.SoundEnabled)
        {
            SoundService.PlayBreakEnd();
        }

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

    private void UpdateProgressArc(double fraction)
    {
        double cx = 14;
        double cy = 14;
        double r = 12;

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
