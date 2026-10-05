using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

using WpfUserControl = System.Windows.Controls.UserControl;

namespace DailyInterval;

public partial class MascotControl : WpfUserControl
{
    public event Action<string>? ReactionOccurred;

    private readonly DispatcherTimer _blinkTimer;
    private readonly Random _random = new();
    private bool _isCheering;
    private int _cheerIndex;

    private static readonly string[] CheckPhrases = new[]
    {
        "Nice stretch!",
        "Great form!",
        "Feeling refreshed!",
        "Keep going!",
        "Deep breath!",
        "Awesome work!"
    };

    public MascotControl()
    {
        InitializeComponent();

        _blinkTimer = new DispatcherTimer();
        _blinkTimer.Interval = TimeSpan.FromSeconds(3);
        _blinkTimer.Tick += OnBlinkTimerTick;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        StartIdleAnimation();
        _blinkTimer.Start();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _blinkTimer.Stop();
    }

    public void StartIdleAnimation()
    {
        if (_isCheering) return;

        // Subtle gentle breathing / floating bob
        var bobAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = -2.8,
            Duration = TimeSpan.FromMilliseconds(1800),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };

        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, bobAnimation);
    }

    private void OnBlinkTimerTick(object? sender, EventArgs e)
    {
        if (_isCheering) return;

        // Quick natural eyelid blink
        var blinkAnim = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(160)
        };
        blinkAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.0)));
        blinkAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.1, KeyTime.FromPercent(0.5)));
        blinkAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        LeftPupilScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, blinkAnim);
        RightPupilScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, blinkAnim);

        // Schedule next blink with gentle jitter
        _blinkTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(2500, 5000));
    }

    public void Cheer(string message = "Nice!")
    {
        _ = TriggerCheerAsync(message, isBigCelebration: false);
    }

    public void CelebrateCheckItem(string? customMessage = null)
    {
        string message = customMessage ?? CheckPhrases[_cheerIndex % CheckPhrases.Length];
        _cheerIndex++;
        _ = TriggerCheerAsync(message, isBigCelebration: false);
    }

    public void CelebrateLookingDone()
    {
        _ = TriggerCheerAsync("Eyes rested!", isBigCelebration: true);
    }

    public void CelebrateAllDone()
    {
        _ = TriggerCheerAsync("All done!", isBigCelebration: true);
    }

    public void Disappoint(string message = "Blinky is sad...")
    {
        _ = TriggerDisappointmentAsync(message);
    }

    public async Task TriggerDisappointmentAsync(string message)
    {
        if (_isCheering) return;
        _isCheering = true;
        ReactionOccurred?.Invoke(message);

        // Switch to sad eyes
        NormalEyes.Visibility = Visibility.Collapsed;
        HappyEyes.Visibility = Visibility.Collapsed;
        SadEyes.Visibility = Visibility.Visible;
        LeftBlush.Opacity = 0.15;
        RightBlush.Opacity = 0.15;

        // Stop idle bob & sparkles
        SparklesLayer.Visibility = Visibility.Collapsed;
        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, null);

        // Droop wings downwards and slump body down
        var droopWingLeft = new DoubleAnimation
        {
            To = 24.0,
            Duration = TimeSpan.FromMilliseconds(320),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var droopWingRight = new DoubleAnimation
        {
            To = -24.0,
            Duration = TimeSpan.FromMilliseconds(320),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var slumpBody = new DoubleAnimation
        {
            To = 3.5,
            Duration = TimeSpan.FromMilliseconds(350),
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        };
        var slumpScale = new DoubleAnimation
        {
            To = 0.92,
            Duration = TimeSpan.FromMilliseconds(350),
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        };

        LeftWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, droopWingLeft);
        RightWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, droopWingRight);
        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, slumpBody);
        MascotScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, slumpScale);

        // Subtle sad tremble
        await Task.Delay(350);
        var shudder = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(350)
        };
        shudder.KeyFrames.Add(new LinearDoubleKeyFrame(-1.5, KeyTime.FromPercent(0.25)));
        shudder.KeyFrames.Add(new LinearDoubleKeyFrame(1.5, KeyTime.FromPercent(0.5)));
        shudder.KeyFrames.Add(new LinearDoubleKeyFrame(-0.8, KeyTime.FromPercent(0.75)));
        shudder.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
        MascotRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, shudder);

        await Task.Delay(1300);

        // Smoothly restore normal appearance
        SadEyes.Visibility = Visibility.Collapsed;
        NormalEyes.Visibility = Visibility.Visible;
        LeftBlush.Opacity = 0.4;
        RightBlush.Opacity = 0.4;

        var resetWing = new DoubleAnimation { To = 0.0, Duration = TimeSpan.FromMilliseconds(300) };
        LeftWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, resetWing);
        RightWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, resetWing);
        MascotScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, new DoubleAnimation { To = 1.0, Duration = TimeSpan.FromMilliseconds(300) });
        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, new DoubleAnimation { To = 0.0, Duration = TimeSpan.FromMilliseconds(300) });

        _isCheering = false;
        StartIdleAnimation();
    }

    private async Task TriggerCheerAsync(string message, bool isBigCelebration)
    {
        _isCheering = true;
        ReactionOccurred?.Invoke(message);

        // Switch to happy crescent eyes ^_^ and rosy blush
        NormalEyes.Visibility = Visibility.Collapsed;
        HappyEyes.Visibility = Visibility.Visible;
        LeftBlush.Opacity = 0.85;
        RightBlush.Opacity = 0.85;

        // Stop idle bob
        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, null);

        // Show celebration sparkles
        SparklesLayer.Visibility = Visibility.Visible;
        AnimateSparkles();

        if (isBigCelebration)
        {
            // Two joyful jumps with happy wiggle and wing flutters
            await AnimateBigCelebrationJumpsAsync();
        }
        else
        {
            // Single spring jump and wing flap
            await AnimateSingleCheerJumpAsync();
        }

        // Keep happy expression for a moment
        await Task.Delay(isBigCelebration ? 1200 : 700);

        // Smoothly restore normal appearance
        HappyEyes.Visibility = Visibility.Collapsed;
        NormalEyes.Visibility = Visibility.Visible;
        LeftBlush.Opacity = 0.4;
        RightBlush.Opacity = 0.4;
        SparklesLayer.Visibility = Visibility.Collapsed;

        _isCheering = false;
        StartIdleAnimation();
    }

    private async Task AnimateSingleCheerJumpAsync()
    {
        // Jump Y
        var jumpAnim = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(450)
        };
        jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
        jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(-9.0, KeyTime.FromPercent(0.35), new KeySpline(0.2, 0.8, 0.4, 1.0)));
        jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0), new KeySpline(0.6, 0.0, 0.9, 0.6)));

        // Squash and stretch scale
        var scaleYAnim = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(450)
        };
        scaleYAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.0)));
        scaleYAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.15, KeyTime.FromPercent(0.35)));
        scaleYAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.92, KeyTime.FromPercent(0.75)));
        scaleYAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        // Wings flap up
        var wingLeftAnim = new DoubleAnimation
        {
            From = 0.0,
            To = -28.0,
            Duration = TimeSpan.FromMilliseconds(200),
            AutoReverse = true,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        };
        var wingRightAnim = new DoubleAnimation
        {
            From = 0.0,
            To = 28.0,
            Duration = TimeSpan.FromMilliseconds(200),
            AutoReverse = true,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        };

        MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, jumpAnim);
        MascotScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, scaleYAnim);
        LeftWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, wingLeftAnim);
        RightWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, wingRightAnim);

        await Task.Delay(450);
    }

    private async Task AnimateBigCelebrationJumpsAsync()
    {
        // Two consecutive jumps with slight rotation wiggle
        for (int i = 0; i < 2; i++)
        {
            var jumpAnim = new DoubleAnimationUsingKeyFrames
            {
                Duration = TimeSpan.FromMilliseconds(400)
            };
            jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
            jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(-12.0, KeyTime.FromPercent(0.35), new KeySpline(0.2, 0.8, 0.4, 1.0)));
            jumpAnim.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0), new KeySpline(0.6, 0.0, 0.9, 0.6)));

            var wiggleAnim = new DoubleAnimation
            {
                From = i == 0 ? -6.0 : 6.0,
                To = 0.0,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
            };

            var wingLeftAnim = new DoubleAnimation
            {
                From = 0.0,
                To = -35.0,
                Duration = TimeSpan.FromMilliseconds(180),
                AutoReverse = true
            };
            var wingRightAnim = new DoubleAnimation
            {
                From = 0.0,
                To = 35.0,
                Duration = TimeSpan.FromMilliseconds(180),
                AutoReverse = true
            };

            MascotTranslate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, jumpAnim);
            MascotRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, wiggleAnim);
            LeftWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, wingLeftAnim);
            RightWingRotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, wingRightAnim);

            await Task.Delay(380);
        }
    }

    private void AnimateSparkles()
    {
        void AnimateStar(System.Windows.Media.ScaleTransform scale, System.Windows.Media.RotateTransform rotate, int delayMs)
        {
            var scaleAnim = new DoubleAnimationUsingKeyFrames
            {
                BeginTime = TimeSpan.FromMilliseconds(delayMs),
                Duration = TimeSpan.FromMilliseconds(650)
            };
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.2, KeyTime.FromPercent(0.4)));
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));

            var rotateAnim = new DoubleAnimation
            {
                BeginTime = TimeSpan.FromMilliseconds(delayMs),
                From = 0.0,
                To = 90.0,
                Duration = TimeSpan.FromMilliseconds(650)
            };

            scale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, scaleAnim);
            scale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, scaleAnim);
            rotate.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, rotateAnim);
        }

        AnimateStar(Star1Scale, Star1Rotate, 0);
        AnimateStar(Star2Scale, Star2Rotate, 100);
        AnimateStar(Star3Scale, Star3Rotate, 50);
    }

    private void OnMascotClicked(object sender, MouseButtonEventArgs e)
    {
        if (_isCheering) return;
        Cheer("Hoo-ray!");
    }
}
