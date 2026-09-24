using System;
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
        if (int.TryParse(TxtIntervalMinutes.Text, out int interval) && interval >= 1 && interval <= 180)
        {
            _settings.IntervalMinutes = interval;
        }
        else
        {
            WpfMessageBox.Show("Please enter a valid interval between 1 and 180 minutes.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (int.TryParse(TxtBreakSeconds.Text, out int breakSec) && breakSec >= 5 && breakSec <= 300)
        {
            _settings.BreakSeconds = breakSec;
        }
        else
        {
            WpfMessageBox.Show("Please enter a valid break duration between 5 and 300 seconds.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _settings.IdleDetectionEnabled = ChkIdleDetection.IsChecked == true;
        _settings.SoundEnabled = ChkSoundEnabled.IsChecked == true;
        _settings.StartWithWindows = ChkStartWithWindows.IsChecked == true;

        _settings.Save();
        _intervalManager.ResetInterval();

        Close();
    }

    private void OnCancelClicked(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
