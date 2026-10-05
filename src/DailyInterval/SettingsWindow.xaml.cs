using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfMessageBox = System.Windows.MessageBox;

namespace DailyInterval;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly IntervalManager _intervalManager;

    public SettingsWindow(AppSettings settings, IntervalManager intervalManager)
    {
        InitializeComponent();
        _settings = settings;
        _intervalManager = intervalManager;

        LoadValues();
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
        SoundService.PlayBreakStart();
    }

    private void OnSaveClicked(object sender, RoutedEventArgs e)
    {
        // Validate Micro Break
        if (int.TryParse(TxtIntervalMinutes.Text, out int interval) && interval >= 1 && interval <= 180)
        {
            _settings.IntervalMinutes = interval;
        }
        else
        {
            WpfMessageBox.Show("Please enter an eye break interval between 1 and 180 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (int.TryParse(TxtBreakSeconds.Text, out int breakSec) && breakSec >= 5 && breakSec <= 300)
        {
            _settings.BreakSeconds = breakSec;
        }
        else
        {
            WpfMessageBox.Show("Please enter an eye break length between 5 and 300 seconds.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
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
            return;
        }

        if (int.TryParse(TxtLongBreakMinutes.Text, out int longBreakMins) && longBreakMins >= 1 && longBreakMins <= 30)
        {
            _settings.LongBreakMinutes = longBreakMins;
        }
        else
        {
            WpfMessageBox.Show("Please enter a stretch duration between 1 and 30 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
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
        _intervalManager.ResetIntervals();

        Close();
    }

    private void OnCancelClicked(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
