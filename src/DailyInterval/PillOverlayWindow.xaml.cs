using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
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
        }
        else
        {
            _totalSeconds = _settings.LongBreakMinutes * 60;
            RunTitle.Text = "Move & stretch";
            RunSubtitle.Text = "Step away";
            ChecklistContainer.Visibility = Visibility.Visible;

            var items = new ObservableCollection<ChecklistViewModelItem>();
            foreach (var itemText in _settings.ChecklistItems)
            {
                items.Add(new ChecklistViewModelItem { Text = itemText, IsChecked = false });
            }
            ChecklistItemsView.ItemsSource = items;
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

        _countdownTimer.Start();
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
            _countdownTimer.Stop();
            SailAway(completedNaturally: true);
        }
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

    private void OnCheckItemClicked(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.CheckBox cb && cb.IsChecked == true && _settings.SoundEnabled)
        {
            SoundService.PlayCheckmark();
        }
    }

    private void OnSkipClicked(object sender, RoutedEventArgs e)
    {
        if (_isClosing) return;
        _countdownTimer.Stop();
        SailAway(completedNaturally: false);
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
