using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using WpfMessageBox = System.Windows.MessageBox;

namespace DailyInterval;

public partial class SettingsWindow : Window
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_BORDER_COLOR = 34;
    private const int DWMWA_CAPTION_COLOR = 35;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static readonly Dictionary<MascotMood, string> MoodCaptions = new()
    {
        [MascotMood.Happy] = "Yay!",
        [MascotMood.Love] = "Ily <3",
        [MascotMood.Starstruck] = "Wow wow WOW",
        [MascotMood.Cool] = "Deal with it.",
        [MascotMood.Party] = "Party time!",
        [MascotMood.Shocked] = "WHAT",
        [MascotMood.Nervous] = "Uh oh...",
        [MascotMood.Pleading] = "Pwease take a break?",
        [MascotMood.Crying] = "Nooooo...",
        [MascotMood.Judging] = "...really?",
        [MascotMood.Angry] = "Grrr!",
        [MascotMood.Sleepy] = "Zzz...",
        [MascotMood.Dizzy] = "@_@",
        [MascotMood.Bloodshot] = "Need... rest... (yawn)",
        [MascotMood.Overworked] = "TURBO MODE ACTIVATED!",
        [MascotMood.Caffeinated] = "I CAN SEE SOUNDS! ☕",
        [MascotMood.Gamer] = "GG WP, time for a break!",
        [MascotMood.Detective] = "Elementary: You need a stretch.",
        [MascotMood.Zen] = "Breathe in... Breathe out... 🧘",
        [MascotMood.Smug] = "Posture check. You're slouching.",
        [MascotMood.Melting] = "Brain = Scrambled eggs 🫠"
    };

    private readonly AppSettings _settings;
    private readonly IntervalManager _intervalManager;

    public SettingsWindow(AppSettings settings, IntervalManager intervalManager)
    {
        InitializeComponent();
        _settings = settings;
        _intervalManager = intervalManager;

        SettingsMascot.ReactionOccurred += OnMascotReaction;
        SourceInitialized += OnSourceInitialized;

        LoadValues();
    }

    /// <summary>Matches the Windows 11 title bar to the dark theme. Silently ignored on older builds.</summary>
    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        IntPtr hwnd = new WindowInteropHelper(this).Handle;
        int enabled = 1;
        int caption = 0x0017110F; // COLORREF (0x00BBGGRR) for #0F1117
        int border = 0x00382721;  // #212738
        DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref enabled, sizeof(int));
        DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref caption, sizeof(int));
        DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref border, sizeof(int));
    }

    private void OnMascotReaction(string message)
    {
        MascotBubbleText.Text = message;
        var pop = new DoubleAnimation
        {
            From = 0.7,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(260),
            EasingFunction = new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut }
        };
        MascotBubbleScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        MascotBubbleScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
    }

    private void OnToggleMoodStudioClicked(object sender, RoutedEventArgs e)
    {
        if (MoodStudioPanel.Visibility == Visibility.Visible)
        {
            MoodStudioPanel.Visibility = Visibility.Collapsed;
            TxtMoodChevron.Text = "▾";
        }
        else
        {
            MoodStudioPanel.Visibility = Visibility.Visible;
            TxtMoodChevron.Text = "▴";
            var fadeIn = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(200)
            };
            MoodStudioPanel.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }
    }

    private async void OnStartStudySessionClicked(object sender, RoutedEventArgs e)
    {
        if (!SaveValuesIfValid())
        {
            return;
        }

        _intervalManager.StartStudySession();

        if (_settings.SoundEnabled)
        {
            SoundService.PlayBreakEnd();
        }

        SettingsMascot.PlayMood(MascotMood.Starstruck, "Study session started! Timers reset. Let's focus! 🎯");

        BtnStartStudySession.Content = "✓ Started!";
        await Task.Delay(1800);
        BtnStartStudySession.Content = "▶ Start study session";
    }

    private void OnMoodChipClicked(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string tag } && Enum.TryParse(tag, out MascotMood mood))
        {
            SettingsMascot.PlayMood(mood, MoodCaptions.GetValueOrDefault(mood));
        }
    }

    private void LoadValues()
    {
        TxtIntervalMinutes.Text = _settings.IntervalMinutes.ToString();
        TxtBreakSeconds.Text = _settings.BreakSeconds.ToString();
        ChkStrictModeMicroBreaks.IsChecked = _settings.StrictModeMicroBreaks;

        ChkLongBreakEnabled.IsChecked = _settings.LongBreakEnabled;
        ChkLongBreakManualStart.IsChecked = _settings.LongBreakManualStart;
        ChkLongBreakRequireChecklist.IsChecked = _settings.LongBreakRequireChecklistCompletion;
        TxtLongIntervalMinutes.Text = _settings.LongIntervalMinutes.ToString();
        TxtLongBreakMinutes.Text = _settings.LongBreakMinutes.ToString();

        TxtChecklistItems.Text = string.Join(Environment.NewLine, _settings.ChecklistItems);

        ChkIdleDetection.IsChecked = _settings.IdleDetectionEnabled;
        ChkSoundEnabled.IsChecked = _settings.SoundEnabled;
        ChkStartWithWindows.IsChecked = _settings.StartWithWindows;
    }

    private void OnPreviewChimeClicked(object sender, RoutedEventArgs e)
    {
        SoundService.PlayBreakEnd();
    }

    private bool SaveValuesIfValid()
    {
        // Validate Micro Break
        if (int.TryParse(TxtIntervalMinutes.Text, out int interval) && interval >= 1 && interval <= 180)
        {
            _settings.IntervalMinutes = interval;
        }
        else
        {
            WpfMessageBox.Show("Please enter an eye break interval between 1 and 180 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (int.TryParse(TxtBreakSeconds.Text, out int breakSec) && breakSec >= 5 && breakSec <= 300)
        {
            _settings.BreakSeconds = breakSec;
        }
        else
        {
            WpfMessageBox.Show("Please enter an eye break length between 5 and 300 seconds.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        _settings.StrictModeMicroBreaks = ChkStrictModeMicroBreaks.IsChecked == true;

        // Validate Long Break
        _settings.LongBreakEnabled = ChkLongBreakEnabled.IsChecked == true;
        _settings.LongBreakManualStart = ChkLongBreakManualStart.IsChecked == true;
        _settings.LongBreakRequireChecklistCompletion = ChkLongBreakRequireChecklist.IsChecked == true;

        if (int.TryParse(TxtLongIntervalMinutes.Text, out int longInterval) && longInterval >= 10 && longInterval <= 360)
        {
            _settings.LongIntervalMinutes = longInterval;
        }
        else
        {
            WpfMessageBox.Show("Please enter a stretch interval between 10 and 360 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (int.TryParse(TxtLongBreakMinutes.Text, out int longBreakMins) && longBreakMins >= 1 && longBreakMins <= 30)
        {
            _settings.LongBreakMinutes = longBreakMins;
        }
        else
        {
            WpfMessageBox.Show("Please enter a stretch duration between 1 and 30 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Checklist items
        var rawLines = TxtChecklistItems.Text
            .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .Take(6) // keep it clean and minimal
            .ToList();

        if (rawLines.Count > 0)
        {
            _settings.ChecklistItems = rawLines;
        }

        _settings.IdleDetectionEnabled = ChkIdleDetection.IsChecked == true;
        _settings.SoundEnabled = ChkSoundEnabled.IsChecked == true;
        _settings.StartWithWindows = ChkStartWithWindows.IsChecked == true;

        _settings.Save();
        return true;
    }

    private void OnSaveClicked(object sender, RoutedEventArgs e)
    {
        if (!SaveValuesIfValid())
        {
            return;
        }

        _intervalManager.ResetIntervals();
        Close();
    }

    private void OnCancelClicked(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
