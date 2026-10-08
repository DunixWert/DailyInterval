using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

using WpfPoint = System.Windows.Point;
using WpfUserControl = System.Windows.Controls.UserControl;

namespace DailyInterval;

/// <summary>Every face Blinky can pull.</summary>
public enum MascotMood
{
    Neutral,
    Happy,
    Love,
    Starstruck,
    Cool,
    Party,
    Shocked,
    Nervous,
    Pleading,
    Crying,
    Judging,
    Angry,
    Sleepy,
    Dizzy,
    Bloodshot,
    Overworked,
    Caffeinated,
    Gamer,
    Detective,
    Zen,
    Smug,
    Melting
}

public partial class MascotControl : WpfUserControl
{
    public event Action<string>? ReactionOccurred;

    private enum Motion { None, Hop, DoubleHop, Slump, Shake, Wobble, Nod }

    private readonly DispatcherTimer _blinkTimer;
    private readonly DispatcherTimer _fidgetTimer;
    private readonly DispatcherTimer _gazeTimer;
    private readonly Random _random = new();

    private MascotMood _mood = MascotMood.Neutral;
    private int _reactionVersion;
    private bool _isReacting;
    private bool _isHoldingMood;
    private int _cheerIndex;
    private int _pokeStreak;
    private DateTime _lastPokeUtc = DateTime.MinValue;

    private const double MaxPupilOffset = 3.6;
    private const int PokeStreakWindowMs = 1400;
    private const int AngryPokeThreshold = 5;
    private const int DizzyPokeThreshold = 8;

    private static readonly string[] CheckPhrases =
    {
        "Nice stretch!",
        "Great form!",
        "Feeling refreshed!",
        "Keep going!",
        "Deep breath!",
        "Awesome work!",
        "Spine says thanks!",
        "Absolute unit!"
    };

    private static readonly (MascotMood Mood, string Phrase)[] PokeReactions =
    {
        (MascotMood.Happy, "Hoo-ray!"),
        (MascotMood.Love, "Hehe, that tickles!"),
        (MascotMood.Shocked, "Boop?!"),
        (MascotMood.Starstruck, "You noticed me!"),
        (MascotMood.Love, "*happy owl noises*"),
        (MascotMood.Happy, "Hoo hoo!"),
        (MascotMood.Caffeinated, "BZZZT! ☕"),
        (MascotMood.Smug, "Posture check!"),
        (MascotMood.Gamer, "GG!"),
        (MascotMood.Detective, "Aha! A clue!"),
        (MascotMood.Zen, "Om... inner peace.")
    };

    private static readonly string[] AngryPhrases =
    {
        "Hey! Personal space!",
        "One more poke...",
        "I bite. Gently.",
        "Not the feathers!"
    };

    private static readonly string[] DizzyPhrases =
    {
        "Too many pokes...",
        "I see stars...",
        "Who spun the room?",
        "Blinky.exe stopped working"
    };

    private static readonly string[] BloodshotPhrases =
    {
        "Bro, go to sleep...",
        "My retinas are burning...",
        "Way past bedtime!",
        "Just 5 more min? No."
    };

    private static readonly string[] OverworkedPhrases =
    {
        "CPU is melting!",
        "So many apps open!",
        "Turbo mode engaged!",
        "We're locked in!"
    };

    private static readonly string[] RelievedPhrases =
    {
        "Phew!",
        "Oh thank goodness",
        "Good choice!",
        "Knew you'd stay!"
    };

    public MascotControl()
    {
        InitializeComponent();

        _blinkTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _blinkTimer.Tick += OnBlinkTimerTick;

        _fidgetTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
        _fidgetTimer.Tick += OnFidgetTimerTick;

        _gazeTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(50) };
        _gazeTimer.Tick += OnGazeTimerTick;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    public MascotMood Mood => _mood;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        StartIdleAnimation();
        _blinkTimer.Start();
        _fidgetTimer.Start();
        _gazeTimer.Start();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _blinkTimer.Stop();
        _fidgetTimer.Stop();
        _gazeTimer.Stop();
    }

    public void Cheer(string message = "Nice!")
    {
        _ = PlayReactionAsync(MascotMood.Happy, message, 700, Motion.Hop, sparkles: true);
    }

    public void CelebrateCheckItem(string? customMessage = null)
    {
        string message = customMessage ?? CheckPhrases[_cheerIndex % CheckPhrases.Length];
        MascotMood mood = (_cheerIndex % 3) switch
        {
            0 => MascotMood.Happy,
            1 => MascotMood.Starstruck,
            _ => MascotMood.Love
        };
        _cheerIndex++;
        _ = PlayReactionAsync(mood, message, 700, Motion.Hop, sparkles: true);
    }

    public void CelebrateLookingDone()
    {
        _ = PlayReactionAsync(MascotMood.Cool, "Eyes rested!", 1500, Motion.Nod, sparkles: true);
    }

    public void CelebrateAllDone()
    {
        _ = PlayReactionAsync(MascotMood.Party, "All done!", 1200, Motion.DoubleHop, sparkles: true);
    }

    public void Disappoint(string message = "Blinky is sad...")
    {
        _ = PlayReactionAsync(MascotMood.Crying, message, 1300, Motion.Slump);
    }

    public void FallAsleep(string message = "Fine. Nap time.")
    {
        _ = PlayReactionAsync(MascotMood.Sleepy, message, 1800, Motion.Slump);
    }

    public void Relieved()
    {
        _ = PlayReactionAsync(MascotMood.Happy, Pick(RelievedPhrases), 700, Motion.Hop);
    }

    /// <summary>Plays any mood once, then returns to neutral. Used by the settings mood board.</summary>
    public void PlayMood(MascotMood mood, string? message = null)
    {
        Motion motion = mood switch
        {
            MascotMood.Happy or MascotMood.Love or MascotMood.Starstruck or MascotMood.Zen => Motion.Hop,
            MascotMood.Party or MascotMood.Gamer => Motion.DoubleHop,
            MascotMood.Cool or MascotMood.Smug or MascotMood.Detective => Motion.Nod,
            MascotMood.Crying or MascotMood.Sleepy or MascotMood.Bloodshot or MascotMood.Melting => Motion.Slump,
            MascotMood.Angry or MascotMood.Shocked or MascotMood.Overworked => Motion.Shake,
            MascotMood.Dizzy or MascotMood.Pleading or MascotMood.Nervous or MascotMood.Caffeinated => Motion.Wobble,
            _ => Motion.None
        };
        bool sparkles = mood is MascotMood.Party or MascotMood.Starstruck or MascotMood.Cool or MascotMood.Smug or MascotMood.Gamer or MascotMood.Zen;
        _ = PlayReactionAsync(mood, message, 1600, motion, sparkles);
    }

    /// <summary>Keeps a mood on screen until <see cref="ReleaseMood"/> or another reaction replaces it.</summary>
    public void HoldMood(MascotMood mood)
    {
        if (_isHoldingMood && _mood == mood) return;

        _reactionVersion++;
        _isHoldingMood = true;
        _isReacting = true;
        StopIdleBob();
        ApplyMood(mood);

        if (mood is MascotMood.Pleading or MascotMood.Nervous)
        {
            Loop(MascotRotate, RotateTransform.AngleProperty, -1.6, 1.6, mood == MascotMood.Pleading ? 70 : 110);
        }
    }

    public void ReleaseMood()
    {
        if (!_isHoldingMood) return;
        _isHoldingMood = false;
        _reactionVersion++;
        ReturnToNeutral();
    }

    /// <summary>Blinky gets increasingly distressed the longer the skip button is held.</summary>
    public void ReactToSkipHold(double progress)
    {
        if (progress <= 0.0)
        {
            ReleaseMood();
            return;
        }

        HoldMood(progress < 0.5 ? MascotMood.Nervous : MascotMood.Pleading);
    }

    /// <summary>Handles a poke. Gentle pokes are cute; poke spam has consequences.</summary>
    public void Poke()
    {
        DateTime now = DateTime.UtcNow;
        _pokeStreak = (now - _lastPokeUtc).TotalMilliseconds < PokeStreakWindowMs ? _pokeStreak + 1 : 1;
        _lastPokeUtc = now;

        if (_pokeStreak >= DizzyPokeThreshold)
        {
            _pokeStreak = 0;
            _ = PlayReactionAsync(MascotMood.Dizzy, Pick(DizzyPhrases), 2000, Motion.Wobble);
        }
        else if (_pokeStreak >= AngryPokeThreshold)
        {
            _ = PlayReactionAsync(MascotMood.Angry, Pick(AngryPhrases), 1000, Motion.Shake);
        }
        else
        {
            var (mood, phrase) = PokeReactions[_random.Next(PokeReactions.Length)];
            _ = PlayReactionAsync(mood, phrase, 700, mood == MascotMood.Shocked ? Motion.Shake : Motion.Hop, sparkles: mood == MascotMood.Starstruck);
        }
    }

    private void OnMascotClicked(object sender, MouseButtonEventArgs e)
    {
        Poke();
    }

    private async Task PlayReactionAsync(MascotMood mood, string? message, int holdMs, Motion motion, bool sparkles = false)
    {
        int version = ++_reactionVersion;
        _isReacting = true;
        _isHoldingMood = false;

        // Raised synchronously so hosts can show the speech bubble immediately
        if (message != null)
        {
            ReactionOccurred?.Invoke(message);
        }

        StopIdleBob();
        ApplyMood(mood);

        if (sparkles)
        {
            SparklesLayer.Visibility = Visibility.Visible;
            AnimateSparkles();
        }

        await PlayMotionAsync(motion);
        await Task.Delay(holdMs);

        if (version != _reactionVersion) return;
        ReturnToNeutral();
    }

    private void ReturnToNeutral()
    {
        _isReacting = false;
        ApplyMood(MascotMood.Neutral);
        ResetPose();
        StartIdleAnimation();
    }

    private void ApplyMood(MascotMood mood)
    {
        _mood = mood;
        ResetFace();

        switch (mood)
        {
            case MascotMood.Neutral:
                break;

            case MascotMood.Happy:
                ShowOnly(HappyEyes);
                BeakSwap(open: true);
                SetBlush(0.85);
                break;

            case MascotMood.Love:
                ShowOnly(LoveEyes);
                SetBlush(0.95);
                Loop(LoveEyesScale, ScaleTransform.ScaleXProperty, 1.0, 1.14, 260);
                Loop(LoveEyesScale, ScaleTransform.ScaleYProperty, 1.0, 1.14, 260);
                HeartsLayer.Visibility = Visibility.Visible;
                FloatUp(Heart1Translate, Heart1, 0);
                FloatUp(Heart2Translate, Heart2, 350);
                FloatUp(Heart3Translate, Heart3, 700);
                break;

            case MascotMood.Starstruck:
                ShowOnly(StarEyes);
                BeakSwap(open: true);
                SetBlush(0.8);
                Loop(StarEyesScale, ScaleTransform.ScaleXProperty, 0.92, 1.12, 220);
                Loop(StarEyesScale, ScaleTransform.ScaleYProperty, 0.92, 1.12, 220);
                break;

            case MascotMood.Cool:
                Sunglasses.Visibility = Visibility.Visible;
                SetBlush(0.2);
                var drop = new DoubleAnimation
                {
                    From = -60,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(520),
                    EasingFunction = new BounceEase { Bounces = 2, Bounciness = 3, EasingMode = EasingMode.EaseOut }
                };
                SunglassesTranslate.BeginAnimation(TranslateTransform.YProperty, drop);
                break;

            case MascotMood.Party:
                ShowOnly(HappyEyes);
                BeakSwap(open: true);
                SetBlush(0.9);
                PartyHat.Visibility = Visibility.Visible;
                var pop = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(380),
                    EasingFunction = new BackEase { Amplitude = 0.6, EasingMode = EasingMode.EaseOut }
                };
                PartyHatScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
                PartyHatScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
                break;

            case MascotMood.Shocked:
                SetPupils(0.42);
                BeakSwap(open: true);
                SetBrows(1, -12, 12, -4, -4);
                SetEars(-14);
                ShowEmote("!", "#FBBF24");
                break;

            case MascotMood.Nervous:
                SetPupils(0.75);
                SetBrows(1, -16, 16, 0, 0);
                SetBlush(0.2);
                SweatDrop.Visibility = Visibility.Visible;
                Loop(SweatDropTranslate, TranslateTransform.YProperty, 0, 4, 420);
                Loop(PupilsTranslate, TranslateTransform.XProperty, -0.9, 0.9, 60);
                break;

            case MascotMood.Pleading:
                SetPupils(1.32);
                PleadingShine.Visibility = Visibility.Visible;
                SetBrows(1, -20, 20, 1, 1);
                SetBlush(0.7);
                SetEars(10);
                Loop(PupilsTranslate, TranslateTransform.YProperty, 0.6, 1.4, 140);
                break;

            case MascotMood.Crying:
                ShowOnly(SadEyes);
                BeakSwap(open: true);
                SetBrows(1, -18, 18, 1, 1);
                SetBlush(0.25);
                SetEars(16);
                TearStreams.Visibility = Visibility.Visible;
                Loop(TearStreams, OpacityProperty, 0.6, 1.0, 180);
                Loop(TearStreamsScale, ScaleTransform.ScaleYProperty, 0.92, 1.06, 180);
                break;

            case MascotMood.Judging:
                HalfLids.Visibility = Visibility.Visible;
                SetBrows(1, 0, -10, 3, -4);
                SetBlush(0.15);
                Animate(PupilsTranslate, TranslateTransform.XProperty, -MaxPupilOffset, 220);
                Animate(PupilsTranslate, TranslateTransform.YProperty, 1.5, 220);
                break;

            case MascotMood.Angry:
                SetPupils(0.8);
                SetBrows(1, 22, -22, 2, 2);
                SetBlush(0.9);
                AngerMark.Visibility = Visibility.Visible;
                Loop(AngerMarkScale, ScaleTransform.ScaleXProperty, 0.85, 1.2, 160);
                Loop(AngerMarkScale, ScaleTransform.ScaleYProperty, 0.85, 1.2, 160);
                break;

            case MascotMood.Sleepy:
                ShowOnly(ClosedEyes);
                SetBlush(0.5);
                SetEars(12);
                SleepZs.Visibility = Visibility.Visible;
                FadeLoop(SleepZ1, 0);
                FadeLoop(SleepZ2, 300);
                FadeLoop(SleepZ3, 600);
                SnotBubble.Visibility = Visibility.Visible;
                Loop(SnotBubbleScale, ScaleTransform.ScaleXProperty, 0.5, 1.7, 900);
                Loop(SnotBubbleScale, ScaleTransform.ScaleYProperty, 0.5, 1.7, 900);
                break;

            case MascotMood.Dizzy:
                ShowOnly(DizzyEyes);
                BeakSwap(open: true);
                SetBlush(0.3);
                DizzyOrbit.Visibility = Visibility.Visible;
                DizzyOrbitRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                {
                    From = 0,
                    To = 360,
                    Duration = TimeSpan.FromMilliseconds(900),
                    RepeatBehavior = RepeatBehavior.Forever
                });
                break;

            case MascotMood.Bloodshot:
                BloodshotLayer.Visibility = Visibility.Visible;
                HalfLids.Visibility = Visibility.Visible;
                BeakSwap(open: true);
                SetBlush(0.2);
                SetEars(10);
                SetBrows(1, -10, 10, 2, 2);
                break;

            case MascotMood.Overworked:
                TurboModeLayer.Visibility = Visibility.Visible;
                BeakSwap(open: true);
                SetBlush(0.35);
                SetPupils(0.85);
                SetBrows(1, 18, -18, 1, 1);
                ShowEmote("!", "#EF4444");
                Loop(RibbonFlutter, RotateTransform.AngleProperty, -8.0, 8.0, 90);
                Loop(SweatFlyLeft, TranslateTransform.XProperty, -2.0, 2.0, 150);
                Loop(SweatFlyRight, TranslateTransform.XProperty, -2.0, 2.0, 150);
                Loop(SteamPuffLeft, TranslateTransform.YProperty, 0, -4, 250);
                Loop(SteamPuffRight, TranslateTransform.YProperty, 0, -4, 250);
                break;

            case MascotMood.Caffeinated:
                CaffeinatedLayer.Visibility = Visibility.Visible;
                BeakSwap(open: true);
                SetBlush(0.65);
                SetPupils(1.2);
                Loop(PupilsTranslate, TranslateTransform.XProperty, -1.2, 1.2, 40);
                Loop(PupilsTranslate, TranslateTransform.YProperty, -1.0, 1.0, 40);
                Loop(Steam1Translate, TranslateTransform.YProperty, 0, -10, 400);
                Loop(Steam2Translate, TranslateTransform.YProperty, 0, -10, 500);
                break;

            case MascotMood.Gamer:
                GamerLayer.Visibility = Visibility.Visible;
                SetBlush(0.35);
                SetBrows(1, -8, 8, -1, -1);
                break;

            case MascotMood.Detective:
                DetectiveLayer.Visibility = Visibility.Visible;
                HalfLids.Visibility = Visibility.Visible;
                SetBrows(1, 4, -14, 2, -3);
                SetBlush(0.2);
                Animate(PupilsTranslate, TranslateTransform.XProperty, -MaxPupilOffset, 200);
                break;

            case MascotMood.Zen:
                ZenLayer.Visibility = Visibility.Visible;
                ShowOnly(ZenEyes);
                SetBlush(0.5);
                Loop(HaloHover, TranslateTransform.YProperty, -3.5, 1.5, 750);
                Loop(ZenAuraScale, ScaleTransform.ScaleXProperty, 0.95, 1.15, 950);
                Loop(ZenAuraScale, ScaleTransform.ScaleYProperty, 0.95, 1.15, 950);
                break;

            case MascotMood.Smug:
                SmugLayer.Visibility = Visibility.Visible;
                SetBlush(0.35);
                Animate(PupilsTranslate, TranslateTransform.XProperty, MaxPupilOffset * 0.6, 200);
                Loop(GlintScale, ScaleTransform.ScaleXProperty, 0.2, 1.3, 300);
                Loop(GlintScale, ScaleTransform.ScaleYProperty, 0.2, 1.3, 300);
                Loop(GlintRotate, RotateTransform.AngleProperty, 0, 180, 600);
                break;

            case MascotMood.Melting:
                MeltingLayer.Visibility = Visibility.Visible;
                SetBlush(0.2);
                SetEars(14);
                Loop(ZapScale, ScaleTransform.ScaleXProperty, 0.8, 1.25, 120);
                Loop(ZapScale, ScaleTransform.ScaleYProperty, 0.8, 1.25, 120);
                break;
        }
    }

    /// <summary>Hides every prop and stops every looping face animation.</summary>
    private void ResetFace()
    {
        EyesOpen.Visibility = Visibility.Visible;
        HappyEyes.Visibility = Visibility.Collapsed;
        ClosedEyes.Visibility = Visibility.Collapsed;
        SadEyes.Visibility = Visibility.Collapsed;
        DizzyEyes.Visibility = Visibility.Collapsed;
        LoveEyes.Visibility = Visibility.Collapsed;
        StarEyes.Visibility = Visibility.Collapsed;
        HalfLids.Visibility = Visibility.Collapsed;
        PleadingShine.Visibility = Visibility.Collapsed;
        TearStreams.Visibility = Visibility.Collapsed;
        Sunglasses.Visibility = Visibility.Collapsed;
        PartyHat.Visibility = Visibility.Collapsed;
        SweatDrop.Visibility = Visibility.Collapsed;
        AngerMark.Visibility = Visibility.Collapsed;
        EmoteText.Visibility = Visibility.Collapsed;
        SleepZs.Visibility = Visibility.Collapsed;
        SnotBubble.Visibility = Visibility.Collapsed;
        HeartsLayer.Visibility = Visibility.Collapsed;
        DizzyOrbit.Visibility = Visibility.Collapsed;
        SparklesLayer.Visibility = Visibility.Collapsed;
        BloodshotLayer.Visibility = Visibility.Collapsed;
        TurboModeLayer.Visibility = Visibility.Collapsed;
        CaffeinatedLayer.Visibility = Visibility.Collapsed;
        GamerLayer.Visibility = Visibility.Collapsed;
        DetectiveLayer.Visibility = Visibility.Collapsed;
        ZenLayer.Visibility = Visibility.Collapsed;
        ZenEyes.Visibility = Visibility.Collapsed;
        SmugLayer.Visibility = Visibility.Collapsed;
        MeltingLayer.Visibility = Visibility.Collapsed;
        BeakSwap(open: false);

        Stop(LoveEyesScale, ScaleTransform.ScaleXProperty);
        Stop(LoveEyesScale, ScaleTransform.ScaleYProperty);
        Stop(StarEyesScale, ScaleTransform.ScaleXProperty);
        Stop(StarEyesScale, ScaleTransform.ScaleYProperty);
        Stop(TearStreams, OpacityProperty);
        Stop(TearStreamsScale, ScaleTransform.ScaleYProperty);
        Stop(SweatDropTranslate, TranslateTransform.YProperty);
        Stop(AngerMarkScale, ScaleTransform.ScaleXProperty);
        Stop(AngerMarkScale, ScaleTransform.ScaleYProperty);
        Stop(SnotBubbleScale, ScaleTransform.ScaleXProperty);
        Stop(SnotBubbleScale, ScaleTransform.ScaleYProperty);
        Stop(DizzyOrbitRotate, RotateTransform.AngleProperty);
        Stop(PupilsTranslate, TranslateTransform.XProperty);
        Stop(PupilsTranslate, TranslateTransform.YProperty);
        Stop(EyesBlinkScale, ScaleTransform.ScaleYProperty);
        Stop(EmoteScale, ScaleTransform.ScaleXProperty);
        Stop(EmoteScale, ScaleTransform.ScaleYProperty);
        Stop(MascotRotate, RotateTransform.AngleProperty);
        Stop(RibbonFlutter, RotateTransform.AngleProperty);
        Stop(SweatFlyLeft, TranslateTransform.XProperty);
        Stop(SweatFlyRight, TranslateTransform.XProperty);
        Stop(SteamPuffLeft, TranslateTransform.YProperty);
        Stop(SteamPuffRight, TranslateTransform.YProperty);
        Stop(Steam1Translate, TranslateTransform.YProperty);
        Stop(Steam2Translate, TranslateTransform.YProperty);
        Stop(HaloHover, TranslateTransform.YProperty);
        Stop(ZenAuraScale, ScaleTransform.ScaleXProperty);
        Stop(ZenAuraScale, ScaleTransform.ScaleYProperty);
        Stop(GlintScale, ScaleTransform.ScaleXProperty);
        Stop(GlintScale, ScaleTransform.ScaleYProperty);
        Stop(GlintRotate, RotateTransform.AngleProperty);
        Stop(ZapScale, ScaleTransform.ScaleXProperty);
        Stop(ZapScale, ScaleTransform.ScaleYProperty);
        foreach (var heart in new[] { Heart1Translate, Heart2Translate, Heart3Translate })
        {
            Stop(heart, TranslateTransform.YProperty);
        }
        foreach (var z in new UIElement[] { SleepZ1, SleepZ2, SleepZ3, Heart1, Heart2, Heart3 })
        {
            Stop(z, OpacityProperty);
        }

        SetPupils(1.0);
        SetBrows(0, 0, 0, 0, 0);
        SetEars(0);
        SetBlush(0.45);
    }

    private void ShowOnly(UIElement eyes)
    {
        EyesOpen.Visibility = Visibility.Collapsed;
        eyes.Visibility = Visibility.Visible;
    }

    private void BeakSwap(bool open)
    {
        BeakOpen.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        BeakClosed.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
    }

    private void SetBlush(double opacity)
    {
        Animate(LeftBlush, OpacityProperty, opacity, 200);
        Animate(RightBlush, OpacityProperty, opacity, 200);
    }

    private void SetPupils(double scale)
    {
        Animate(LeftPupilScale, ScaleTransform.ScaleXProperty, scale, 160);
        Animate(LeftPupilScale, ScaleTransform.ScaleYProperty, scale, 160);
        Animate(RightPupilScale, ScaleTransform.ScaleXProperty, scale, 160);
        Animate(RightPupilScale, ScaleTransform.ScaleYProperty, scale, 160);
    }

    private void SetBrows(double opacity, double leftAngle, double rightAngle, double leftY, double rightY)
    {
        Animate(Brows, OpacityProperty, opacity, 140);
        Animate(LeftBrowRotate, RotateTransform.AngleProperty, leftAngle, 160);
        Animate(RightBrowRotate, RotateTransform.AngleProperty, rightAngle, 160);
        Animate(LeftBrowTranslate, TranslateTransform.YProperty, leftY, 160);
        Animate(RightBrowTranslate, TranslateTransform.YProperty, rightY, 160);
    }

    /// <summary>Negative perks the ears up and out, positive droops them.</summary>
    private void SetEars(double droop)
    {
        Animate(LeftEarRotate, RotateTransform.AngleProperty, -droop, 180);
        Animate(RightEarRotate, RotateTransform.AngleProperty, droop, 180);
    }

    private void ShowEmote(string glyph, string hexColor)
    {
        EmoteText.Text = glyph;
        EmoteText.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString(hexColor)!;
        EmoteText.Visibility = Visibility.Visible;
        var pop = new DoubleAnimation
        {
            From = 0.2,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(260),
            EasingFunction = new BackEase { Amplitude = 0.8, EasingMode = EasingMode.EaseOut }
        };
        EmoteScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        EmoteScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
    }

    private async Task PlayMotionAsync(Motion motion)
    {
        switch (motion)
        {
            case Motion.Hop:
                await HopAsync(height: 10, durationMs: 450, wingFlap: 30);
                break;

            case Motion.DoubleHop:
                for (int i = 0; i < 2; i++)
                {
                    MascotRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                    {
                        From = i == 0 ? -7.0 : 7.0,
                        To = 0.0,
                        Duration = TimeSpan.FromMilliseconds(400),
                        EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
                    });
                    await HopAsync(height: 14, durationMs: 400, wingFlap: 40);
                }
                break;

            case Motion.Nod:
                await HopAsync(height: 4, durationMs: 320, wingFlap: 0);
                Animate(MascotRotate, RotateTransform.AngleProperty, -5, 220);
                FlapWings(raise: 18, durationMs: 220, autoReverse: false);
                break;

            case Motion.Slump:
                Animate(LeftWingRotate, RotateTransform.AngleProperty, -12, 320);
                Animate(RightWingRotate, RotateTransform.AngleProperty, 12, 320);
                Animate(MascotTranslate, TranslateTransform.YProperty, 3.5, 360);
                Animate(MascotScale, ScaleTransform.ScaleYProperty, 0.92, 360);
                Animate(MascotScale, ScaleTransform.ScaleXProperty, 1.04, 360);
                await Task.Delay(360);
                var shudder = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(360) };
                shudder.KeyFrames.Add(new LinearDoubleKeyFrame(-2.0, KeyTime.FromPercent(0.25)));
                shudder.KeyFrames.Add(new LinearDoubleKeyFrame(2.0, KeyTime.FromPercent(0.5)));
                shudder.KeyFrames.Add(new LinearDoubleKeyFrame(-1.0, KeyTime.FromPercent(0.75)));
                shudder.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
                MascotRotate.BeginAnimation(RotateTransform.AngleProperty, shudder);
                break;

            case Motion.Shake:
                var shake = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(420) };
                double[] offsets = { -3, 3, -3, 2.5, -2, 1.5, 0 };
                for (int i = 0; i < offsets.Length; i++)
                {
                    shake.KeyFrames.Add(new LinearDoubleKeyFrame(offsets[i], KeyTime.FromPercent((i + 1) / (double)offsets.Length)));
                }
                MascotTranslate.BeginAnimation(TranslateTransform.XProperty, shake);
                FlapWings(raise: 35, durationMs: 120, autoReverse: true);
                await Task.Delay(420);
                break;

            case Motion.Wobble:
                Loop(MascotRotate, RotateTransform.AngleProperty, -8, 8, 260);
                await Task.Delay(260);
                break;
        }
    }

    private async Task HopAsync(double height, int durationMs, double wingFlap)
    {
        var jump = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(durationMs) };
        jump.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
        jump.KeyFrames.Add(new SplineDoubleKeyFrame(-height, KeyTime.FromPercent(0.38), new KeySpline(0.2, 0.8, 0.4, 1.0)));
        jump.KeyFrames.Add(new SplineDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0), new KeySpline(0.6, 0.0, 0.9, 0.6)));

        // Squash before take-off, stretch in the air, squash on landing
        var squashY = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(durationMs) };
        squashY.KeyFrames.Add(new LinearDoubleKeyFrame(0.9, KeyTime.FromPercent(0.08)));
        squashY.KeyFrames.Add(new LinearDoubleKeyFrame(1.12, KeyTime.FromPercent(0.38)));
        squashY.KeyFrames.Add(new LinearDoubleKeyFrame(0.88, KeyTime.FromPercent(0.85)));
        squashY.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        var squashX = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(durationMs) };
        squashX.KeyFrames.Add(new LinearDoubleKeyFrame(1.08, KeyTime.FromPercent(0.08)));
        squashX.KeyFrames.Add(new LinearDoubleKeyFrame(0.94, KeyTime.FromPercent(0.38)));
        squashX.KeyFrames.Add(new LinearDoubleKeyFrame(1.1, KeyTime.FromPercent(0.85)));
        squashX.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        // Shadow shrinks while airborne
        var shadow = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(durationMs) };
        shadow.KeyFrames.Add(new LinearDoubleKeyFrame(1.0 - height / 30.0, KeyTime.FromPercent(0.38)));
        shadow.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        MascotTranslate.BeginAnimation(TranslateTransform.YProperty, jump);
        MascotScale.BeginAnimation(ScaleTransform.ScaleYProperty, squashY);
        MascotScale.BeginAnimation(ScaleTransform.ScaleXProperty, squashX);
        ShadowScale.BeginAnimation(ScaleTransform.ScaleXProperty, shadow);

        if (wingFlap > 0)
        {
            FlapWings(wingFlap, durationMs / 2, autoReverse: true);
        }

        await Task.Delay(durationMs);
    }

    /// <summary>Positive raise lifts both wings outward.</summary>
    private void FlapWings(double raise, int durationMs, bool autoReverse)
    {
        LeftWingRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
        {
            To = raise,
            Duration = TimeSpan.FromMilliseconds(durationMs),
            AutoReverse = autoReverse,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        });
        RightWingRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
        {
            To = -raise,
            Duration = TimeSpan.FromMilliseconds(durationMs),
            AutoReverse = autoReverse,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private void ResetPose()
    {
        Animate(LeftWingRotate, RotateTransform.AngleProperty, 0, 260);
        Animate(RightWingRotate, RotateTransform.AngleProperty, 0, 260);
        Animate(MascotRotate, RotateTransform.AngleProperty, 0, 260);
        Animate(MascotScale, ScaleTransform.ScaleXProperty, 1, 260);
        Animate(MascotScale, ScaleTransform.ScaleYProperty, 1, 260);
        Animate(MascotTranslate, TranslateTransform.XProperty, 0, 260);
        Stop(ShadowScale, ScaleTransform.ScaleXProperty);
    }

    public void StartIdleAnimation()
    {
        if (_isReacting) return;

        // Gentle floating bob
        MascotTranslate.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation
        {
            From = 0.0,
            To = -3.0,
            Duration = TimeSpan.FromMilliseconds(1800),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        });
    }

    private void StopIdleBob()
    {
        MascotTranslate.BeginAnimation(TranslateTransform.YProperty, null);
    }

    private void OnBlinkTimerTick(object? sender, EventArgs e)
    {
        _blinkTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(2400, 5200));
        if (_isReacting || EyesOpen.Visibility != Visibility.Visible) return;

        var blink = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(170) };
        blink.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.0)));
        blink.KeyFrames.Add(new LinearDoubleKeyFrame(0.08, KeyTime.FromPercent(0.5)));
        blink.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));

        // Occasionally a cheeky double blink
        if (_random.Next(5) == 0)
        {
            blink.RepeatBehavior = new RepeatBehavior(2);
        }

        EyesBlinkScale.BeginAnimation(ScaleTransform.ScaleYProperty, blink);
    }

    private void OnFidgetTimerTick(object? sender, EventArgs e)
    {
        _fidgetTimer.Interval = TimeSpan.FromMilliseconds(_random.Next(5000, 11000));
        if (_isReacting || _mood != MascotMood.Neutral || _isHoldingMood) return;

        var context = SystemContextDetector.GetSnapshot();
        if (context.IsLateNight && _random.Next(3) == 0)
        {
            _ = PlayReactionAsync(MascotMood.Bloodshot, Pick(BloodshotPhrases), 1400, Motion.Slump);
            return;
        }

        if (context.IsHeavyWorkload && _random.Next(3) == 0)
        {
            _ = PlayReactionAsync(MascotMood.Overworked, Pick(OverworkedPhrases), 1300, Motion.Shake);
            return;
        }

        switch (_random.Next(5))
        {
            case 0: // curious head tilt
                MascotRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                {
                    To = _random.Next(2) == 0 ? -9 : 9,
                    Duration = TimeSpan.FromMilliseconds(260),
                    AutoReverse = true,
                    BeginTime = TimeSpan.Zero,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                });
                break;

            case 1: // little wave
                RightWingRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                {
                    From = 0,
                    To = -55,
                    Duration = TimeSpan.FromMilliseconds(150),
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(3)
                });
                break;

            case 2: // ear wiggle
                LeftEarRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                {
                    From = 0,
                    To = -12,
                    Duration = TimeSpan.FromMilliseconds(90),
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(2)
                });
                RightEarRotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
                {
                    From = 0,
                    To = 12,
                    BeginTime = TimeSpan.FromMilliseconds(90),
                    Duration = TimeSpan.FromMilliseconds(90),
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(2)
                });
                break;

            case 3: // tiny happy hop
                _ = HopAsync(height: 5, durationMs: 340, wingFlap: 14);
                break;

            case 4:
                _ = YawnAsync();
                break;
        }
    }

    private async Task YawnAsync()
    {
        int version = ++_reactionVersion;
        _isReacting = true;

        ShowOnly(ClosedEyes);
        BeakSwap(open: true);
        FlapWings(raise: 26, durationMs: 380, autoReverse: false);
        Animate(MascotScale, ScaleTransform.ScaleYProperty, 1.06, 380);

        await Task.Delay(1100);
        if (version != _reactionVersion) return;
        ReturnToNeutral();
    }

    /// <summary>Blinky's eyes follow the mouse cursor around the screen.</summary>
    private void OnGazeTimerTick(object? sender, EventArgs e)
    {
        if (_isReacting || _mood != MascotMood.Neutral || !IsVisible) return;
        if (PresentationSource.FromVisual(this) == null) return;

        WpfPoint eyes;
        try
        {
            eyes = PointToScreen(new WpfPoint(ActualWidth / 2, ActualHeight * 0.44));
        }
        catch (InvalidOperationException)
        {
            return;
        }

        var cursor = System.Windows.Forms.Cursor.Position;
        double dx = cursor.X - eyes.X;
        double dy = cursor.Y - eyes.Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);

        double targetX = 0, targetY = 0;
        if (distance > 1)
        {
            double reach = Math.Min(1.0, distance / 140.0) * MaxPupilOffset;
            targetX = dx / distance * reach;
            targetY = dy / distance * reach * 0.8;
        }

        // Ease toward the target so the eyes glide instead of snapping
        PupilsTranslate.X += (targetX - PupilsTranslate.X) * 0.35;
        PupilsTranslate.Y += (targetY - PupilsTranslate.Y) * 0.35;
    }

    private void AnimateSparkles()
    {
        void AnimateStar(ScaleTransform scale, RotateTransform rotate, int delayMs)
        {
            var scaleAnim = new DoubleAnimationUsingKeyFrames
            {
                BeginTime = TimeSpan.FromMilliseconds(delayMs),
                Duration = TimeSpan.FromMilliseconds(700),
                RepeatBehavior = new RepeatBehavior(2)
            };
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(1.25, KeyTime.FromPercent(0.4)));
            scaleAnim.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));

            var rotateAnim = new DoubleAnimation
            {
                BeginTime = TimeSpan.FromMilliseconds(delayMs),
                From = 0.0,
                To = 120.0,
                Duration = TimeSpan.FromMilliseconds(700),
                RepeatBehavior = new RepeatBehavior(2)
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            rotate.BeginAnimation(RotateTransform.AngleProperty, rotateAnim);
        }

        AnimateStar(Star1Scale, Star1Rotate, 0);
        AnimateStar(Star2Scale, Star2Rotate, 120);
        AnimateStar(Star3Scale, Star3Rotate, 60);
    }

    private static void FloatUp(TranslateTransform translate, UIElement element, int delayMs)
    {
        var rise = new DoubleAnimation
        {
            From = 0,
            To = -16,
            BeginTime = TimeSpan.FromMilliseconds(delayMs),
            Duration = TimeSpan.FromMilliseconds(1000),
            RepeatBehavior = RepeatBehavior.Forever
        };
        var fade = new DoubleAnimationUsingKeyFrames
        {
            BeginTime = TimeSpan.FromMilliseconds(delayMs),
            Duration = TimeSpan.FromMilliseconds(1000),
            RepeatBehavior = RepeatBehavior.Forever
        };
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.2)));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));

        element.Opacity = 0;
        translate.BeginAnimation(TranslateTransform.YProperty, rise);
        element.BeginAnimation(OpacityProperty, fade);
    }

    private static void FadeLoop(UIElement element, int delayMs)
    {
        var fade = new DoubleAnimationUsingKeyFrames
        {
            BeginTime = TimeSpan.FromMilliseconds(delayMs),
            Duration = TimeSpan.FromMilliseconds(1200),
            RepeatBehavior = RepeatBehavior.Forever
        };
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.3)));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
        element.Opacity = 0;
        element.BeginAnimation(OpacityProperty, fade);
    }

    private static void Animate(IAnimatable target, DependencyProperty property, double to, int durationMs)
    {
        target.BeginAnimation(property, new DoubleAnimation
        {
            To = to,
            Duration = TimeSpan.FromMilliseconds(durationMs),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private static void Loop(IAnimatable target, DependencyProperty property, double from, double to, int durationMs)
    {
        target.BeginAnimation(property, new DoubleAnimation
        {
            From = from,
            To = to,
            Duration = TimeSpan.FromMilliseconds(durationMs),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        });
    }

    private static void Stop(IAnimatable target, DependencyProperty property)
    {
        target.BeginAnimation(property, null);
    }

    private string Pick(string[] options) => options[_random.Next(options.Length)];
}
