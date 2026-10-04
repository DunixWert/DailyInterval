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
    private readonly ToolStripMenuItem _snoozeMenuItem;

    public event Action? SettingsRequested;

    public TrayIconManager(IntervalManager intervalManager, AppSettings settings)
    {
        _intervalManager = intervalManager;
        _settings = settings;

        _statusMenuItem = new ToolStripMenuItem("DailyInterval - Ready") { Enabled = false };
        _resumeMenuItem = new ToolStripMenuItem("▶ Resume", null, (s, e) => _intervalManager.Resume()) { Visible = false };
        _snoozeMenuItem = new ToolStripMenuItem("⏰ Snooze Stretch Break (10m)", null, (s, e) => _intervalManager.SnoozeBreak(BreakType.LongMovementBreak, TimeSpan.FromMinutes(10))) { Visible = false };

        _pauseSubMenu = new ToolStripMenuItem("⏸ Pause");
        _pauseSubMenu.DropDownItems.Add("30 Minutes", null, (s, e) => _intervalManager.Pause(TimeSpan.FromMinutes(30)));
        _pauseSubMenu.DropDownItems.Add("1 Hour", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(1)));
        _pauseSubMenu.DropDownItems.Add("2 Hours", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(2)));
        _pauseSubMenu.DropDownItems.Add("Until Tomorrow / Restart", null, (s, e) => _intervalManager.Pause(null));

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add(_statusMenuItem);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("👁 Take Eye Break (20s)", null, (s, e) => _intervalManager.TriggerBreakNow(BreakType.MicroEyeBreak)));
        contextMenu.Items.Add(new ToolStripMenuItem("🧘 Take Stretch Break (5m)", null, (s, e) => _intervalManager.TriggerBreakNow(BreakType.LongMovementBreak)));
        contextMenu.Items.Add(_snoozeMenuItem);
        contextMenu.Items.Add(_resumeMenuItem);
        contextMenu.Items.Add(_pauseSubMenu);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("⚙ Settings...", null, (s, e) => SettingsRequested?.Invoke()));
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("✕ Exit", null, (s, e) => System.Windows.Application.Current.Shutdown()));

        _notifyIcon = new NotifyIcon
        {
            Icon = GenerateMinimalTrayIcon(),
            Text = "DailyInterval",
            ContextMenuStrip = contextMenu,
            Visible = true
        };

        _notifyIcon.DoubleClick += (s, e) => _intervalManager.TriggerBreakNow(BreakType.MicroEyeBreak);

        _intervalManager.Tick += OnIntervalTick;
        _intervalManager.StateChanged += OnStateChanged;
    }

    private void OnIntervalTick(TimeSpan remaining, BreakType nextBreak)
    {
        string formatted = remaining.TotalMinutes >= 1
            ? $"{(int)Math.Ceiling(remaining.TotalMinutes)}m"
            : $"{remaining.Seconds}s";

        string label = nextBreak == BreakType.LongMovementBreak ? "stretch break" : "eye break";
        _statusMenuItem.Text = $"Next {label} in {formatted}";
        string tip = $"DailyInterval • {formatted} until {label}";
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
                _snoozeMenuItem.Visible = false;
                _statusMenuItem.Text = "DailyInterval - Active";
                _notifyIcon.Text = "DailyInterval - Active";
                break;
            case IntervalState.Paused:
                _resumeMenuItem.Visible = true;
                _pauseSubMenu.Visible = false;
                _snoozeMenuItem.Visible = false;
                string pauseText = _intervalManager.PauseUntil.HasValue
                    ? $"Paused ({_intervalManager.PauseUntil.Value:HH:mm})"
                    : "Paused";
                _statusMenuItem.Text = pauseText;
                _notifyIcon.Text = $"DailyInterval - {pauseText}";
                break;
            case IntervalState.OnBreak:
                _snoozeMenuItem.Visible = _intervalManager.ActiveBreakType == BreakType.LongMovementBreak;
                string breakName = _intervalManager.ActiveBreakType == BreakType.LongMovementBreak ? "Stretch Break (5m)" : "Eye Break (20s)";
                _statusMenuItem.Text = $"On {breakName}";
                _notifyIcon.Text = $"DailyInterval - {breakName}";
                break;
        }
    }

    private static Icon GenerateMinimalTrayIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);

            using var ringPen = new Pen(Color.FromArgb(235, 240, 248), 2.2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            g.DrawArc(ringPen, 5.0f, 5.0f, 22.0f, 22.0f, -60, 300);

            using var centerBrush = new SolidBrush(Color.FromArgb(56, 189, 248));
            g.FillEllipse(centerBrush, 13.0f, 13.0f, 6.0f, 6.0f);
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
