using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using WpfPoint = System.Windows.Point;
using WpfSize = System.Windows.Size;

namespace DailyInterval;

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
    private readonly DispatcherTimer _countdownTimer;
    private int _remainingSeconds;
    private bool _isClosing;

    public PillOverlayWindow(IntervalManager intervalManager, AppSettings settings)
    {
        InitializeComponent();
        _intervalManager = intervalManager;
        _settings = settings;

        _remainingSeconds = _settings.BreakSeconds;
        CountdownLabel.Text = _remainingSeconds.ToString();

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
        Top = 16;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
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
            Duration = TimeSpan.FromMilliseconds(450),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        var fadeAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(400)
        };

        ContainerTranslate.BeginAnimation(TranslateTransform.YProperty, slideAnimation);
        RootContainer.BeginAnimation(OpacityProperty, fadeAnimation);
    }

    private void OnCountdownTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        CountdownLabel.Text = Math.Max(0, _remainingSeconds).ToString();

        double fraction = (double)_remainingSeconds / _settings.BreakSeconds;
        UpdateProgressArc(Math.Max(0.0, fraction));

        if (_remainingSeconds <= 0)
        {
            _countdownTimer.Stop();
            SailAway(completedNaturally: true);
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
            Duration = TimeSpan.FromMilliseconds(380),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        var fadeOut = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(340)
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
        // 42x42 bounding box, center at (21, 21), radius 18
        double cx = 21;
        double cy = 21;
        double r = 18;

        if (fraction <= 0.001)
        {
            ProgressArc.Data = null;
            return;
        }

        if (fraction >= 0.999)
        {
            // Full circle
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
