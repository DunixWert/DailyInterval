using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DailyInterval;

public class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly IntervalManager _intervalManager;
    private readonly AppSettings _settings;
    private readonly ToolStripMenuItem _statusMenuItem;
    private readonly ToolStripMenuItem _resumeMenuItem;
    private readonly ToolStripMenuItem _pauseSubMenu;

    public event Action? SettingsRequested;

    public TrayIconManager(IntervalManager intervalManager, AppSettings settings)
    {
        _intervalManager = intervalManager;
        _settings = settings;

        _statusMenuItem = new ToolStripMenuItem("DailyInterval - Ready") { Enabled = false };
        _resumeMenuItem = new ToolStripMenuItem("▶ Resume", null, (s, e) => _intervalManager.Resume()) { Visible = false };

        _pauseSubMenu = new ToolStripMenuItem("⏸ Pause");
        _pauseSubMenu.DropDownItems.Add("30 Minutes", null, (s, e) => _intervalManager.Pause(TimeSpan.FromMinutes(30)));
        _pauseSubMenu.DropDownItems.Add("1 Hour", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(1)));
        _pauseSubMenu.DropDownItems.Add("2 Hours", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(2)));
        _pauseSubMenu.DropDownItems.Add("Until Tomorrow / Restart", null, (s, e) => _intervalManager.Pause(null));

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add(_statusMenuItem);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("👁 Take Break Now", null, (s, e) => _intervalManager.TriggerBreakNow()));
        contextMenu.Items.Add(_resumeMenuItem);
        contextMenu.Items.Add(_pauseSubMenu);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("⚙ Settings...", null, (s, e) => SettingsRequested?.Invoke()));
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("✕ Exit", null, (s, e) => System.Windows.Application.Current.Shutdown()));

        _notifyIcon = new NotifyIcon
        {
            Icon = GenerateTrayIcon(),
            Text = "DailyInterval - Eye Strain Reducer",
            ContextMenuStrip = contextMenu,
            Visible = true
        };

        _notifyIcon.DoubleClick += (s, e) => _intervalManager.TriggerBreakNow();

        _intervalManager.Tick += OnIntervalTick;
        _intervalManager.StateChanged += OnStateChanged;
    }

    private void OnIntervalTick(TimeSpan remaining)
    {
        string formatted = remaining.TotalMinutes >= 1
            ? $"{(int)Math.Ceiling(remaining.TotalMinutes)}m"
            : $"{remaining.Seconds}s";

        _statusMenuItem.Text = $"Next break in {formatted}";
        string tip = $"DailyInterval: {formatted} until break";
        if (tip.Length < 64)
        {
            _notifyIcon.Text = tip;
        }
    }

    private void OnStateChanged(IntervalState state)
    {
        switch (state)
        {
            case IntervalState.Working:
                _resumeMenuItem.Visible = false;
                _pauseSubMenu.Visible = true;
                _statusMenuItem.Text = "DailyInterval - Active";
                _notifyIcon.Text = "DailyInterval - Active";
                break;
            case IntervalState.Paused:
                _resumeMenuItem.Visible = true;
                _pauseSubMenu.Visible = false;
                string pauseText = _intervalManager.PauseUntil.HasValue
                    ? $"Paused (until {_intervalManager.PauseUntil.Value:HH:mm})"
                    : "Paused";
                _statusMenuItem.Text = pauseText;
                _notifyIcon.Text = $"DailyInterval - {pauseText}";
                break;
            case IntervalState.OnBreak:
                _statusMenuItem.Text = "On Eye Break (20s)";
                _notifyIcon.Text = "DailyInterval - Eye Break in progress";
                break;
        }
    }

    private static Icon GenerateTrayIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            // Sleek outer circle ring in vibrant cyan (#38BDF8)
            using var ringPen = new Pen(Color.FromArgb(56, 189, 248), 3.5f);
            g.DrawEllipse(ringPen, 3, 3, 25, 25);

            // Inner eye/iris accent in soft white (#F8FAFC)
            using var eyeBrush = new SolidBrush(Color.FromArgb(248, 250, 252));
            g.FillEllipse(eyeBrush, 12, 12, 8, 8);
        }

        IntPtr hIcon = bmp.GetHicon();
        return Icon.FromHandle(hIcon);
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
