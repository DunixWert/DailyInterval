using System;
using System.Threading;
using System.Windows;
using WpfMessageBox = System.Windows.MessageBox;

namespace DailyInterval;

public partial class App : System.Windows.Application
{
    private static Mutex? _mutex;
    private AppSettings _settings = null!;
    private IntervalManager _intervalManager = null!;
    private TrayIconManager _trayManager = null!;
    private PillOverlayWindow? _activePillWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        const string mutexName = "DailyInterval_SingleInstance_Mutex";
        _mutex = new Mutex(true, mutexName, out bool createdNew);

        if (!createdNew)
        {
            WpfMessageBox.Show("DailyInterval is already running in your system tray.", "DailyInterval", MessageBoxButton.OK, MessageBoxImage.Information);
            Current.Shutdown();
            return;
        }

        base.OnStartup(e);

        _settings = AppSettings.Load();
        _intervalManager = new IntervalManager(_settings);
        _trayManager = new TrayIconManager(_intervalManager, _settings);

        _trayManager.SettingsRequested += OpenSettings;
        _intervalManager.BreakStarted += ShowBreakPill;
    }

    private void ShowBreakPill(BreakType breakType)
    {
        Dispatcher.Invoke(() =>
        {
            if (_activePillWindow != null)
            {
                try { _activePillWindow.Close(); } catch { }
                _activePillWindow = null;
            }

            _activePillWindow = new PillOverlayWindow(_intervalManager, _settings, breakType);
            _activePillWindow.Closed += (s, e) => _activePillWindow = null;
            _activePillWindow.Show();
        });
    }

    private void OpenSettings()
    {
        Dispatcher.Invoke(() =>
        {
            var settingsWin = new SettingsWindow(_settings, _intervalManager);
            settingsWin.ShowDialog();
        });
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _trayManager?.Dispose();
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }
}
