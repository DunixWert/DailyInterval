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
    private readonly ToolStripMenuItem _stretchStatusMenuItem;
    private readonly ToolStripMenuItem _resumeMenuItem;
    private readonly ToolStripMenuItem _pauseSubMenu;
    private readonly ToolStripMenuItem _snoozeMenuItem;

    public event Action? SettingsRequested;

    public TrayIconManager(IntervalManager intervalManager, AppSettings settings)
    {
        _intervalManager = intervalManager;
        _settings = settings;

        _statusMenuItem = new ToolStripMenuItem("DailyInterval - Ready") { Enabled = false };
        _stretchStatusMenuItem = new ToolStripMenuItem("") { Enabled = false, Visible = false };
        _resumeMenuItem = new ToolStripMenuItem("Resume", CreateResumeIcon(), (s, e) => _intervalManager.Resume()) { Visible = false };
        _snoozeMenuItem = new ToolStripMenuItem("Snooze Stretch Break (10m)", CreateClockIcon(), (s, e) => _intervalManager.SnoozeBreak(BreakType.LongMovementBreak, TimeSpan.FromMinutes(10))) { Visible = false };

        _pauseSubMenu = new ToolStripMenuItem("Pause", CreatePauseIcon());
        _pauseSubMenu.DropDownItems.Add("30 Minutes", null, (s, e) => _intervalManager.Pause(TimeSpan.FromMinutes(30)));
        _pauseSubMenu.DropDownItems.Add("1 Hour", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(1)));
        _pauseSubMenu.DropDownItems.Add("2 Hours", null, (s, e) => _intervalManager.Pause(TimeSpan.FromHours(2)));
        _pauseSubMenu.DropDownItems.Add("Until Tomorrow / Restart", null, (s, e) => _intervalManager.Pause(null));

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add(_statusMenuItem);
        contextMenu.Items.Add(_stretchStatusMenuItem);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("Start Study Session", CreateStudyIcon(), (s, e) => StartStudySession()));
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("Take Eye Break (20s)", CreateEyeIcon(), (s, e) => _intervalManager.TriggerBreakNow(BreakType.MicroEyeBreak)));
        contextMenu.Items.Add(new ToolStripMenuItem("Take Stretch Break (5m)", CreateStretchIcon(), (s, e) => _intervalManager.TriggerBreakNow(BreakType.LongMovementBreak)));
        contextMenu.Items.Add(_snoozeMenuItem);
        contextMenu.Items.Add(_resumeMenuItem);
        contextMenu.Items.Add(_pauseSubMenu);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("Settings...", CreateSettingsIcon(), (s, e) => SettingsRequested?.Invoke()));
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(new ToolStripMenuItem("Exit", CreateExitIcon(), (s, e) => System.Windows.Application.Current.Shutdown()));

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

        // Show stretch break countdown only when eye break is next
        if (_settings.LongBreakEnabled && nextBreak == BreakType.MicroEyeBreak)
        {
            var stretchRemaining = _intervalManager.LongTimeRemaining;
            string stretchFormatted = stretchRemaining.TotalMinutes >= 1
                ? $"{(int)Math.Ceiling(stretchRemaining.TotalMinutes)}m"
                : $"{stretchRemaining.Seconds}s";
            _stretchStatusMenuItem.Text = $"Next stretch break in {stretchFormatted}";
            _stretchStatusMenuItem.Visible = true;
        }
        else
        {
            _stretchStatusMenuItem.Visible = false;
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
                _stretchStatusMenuItem.Visible = false;
                string pauseText = _intervalManager.PauseUntil.HasValue
                    ? $"Paused ({_intervalManager.PauseUntil.Value:HH:mm})"
                    : "Paused";
                _statusMenuItem.Text = pauseText;
                _notifyIcon.Text = $"DailyInterval - {pauseText}";
                break;
            case IntervalState.OnBreak:
                _snoozeMenuItem.Visible = _intervalManager.ActiveBreakType == BreakType.LongMovementBreak;
                _stretchStatusMenuItem.Visible = false;
                string breakName = _intervalManager.ActiveBreakType == BreakType.LongMovementBreak ? "Stretch Break (5m)" : "Eye Break (20s)";
                _statusMenuItem.Text = $"On {breakName}";
                _notifyIcon.Text = $"DailyInterval - {breakName}";
                break;
        }
    }

    private void StartStudySession()
    {
        _intervalManager.StartStudySession();
        try
        {
            _notifyIcon.ShowBalloonTip(1500, "DailyInterval", "Study session started! Timers reset.", ToolTipIcon.Info);
        }
        catch
        {
            // Silently ignore if OS notifications are disabled
        }
    }

    private static Bitmap CreateMenuIcon(Action<Graphics> draw)
    {
        var bmp = new Bitmap(16, 16);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.HighQuality;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);
        draw(g);
        return bmp;
    }

    private static Bitmap CreateStudyIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(56, 189, 248), 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        // Open book icon
        g.DrawLine(pen, 2, 4, 7, 6);
        g.DrawLine(pen, 7, 6, 7, 12);
        g.DrawLine(pen, 7, 12, 2, 10);
        g.DrawLine(pen, 2, 10, 2, 4);

        g.DrawLine(pen, 8, 6, 13, 4);
        g.DrawLine(pen, 13, 4, 13, 10);
        g.DrawLine(pen, 13, 10, 8, 12);
        g.DrawLine(pen, 8, 12, 8, 6);
    });

    private static Bitmap CreateEyeIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(56, 189, 248), 1.4f);
        using var brush = new SolidBrush(Color.FromArgb(56, 189, 248));
        g.DrawArc(pen, 1, 3, 14, 10, 0, 180);
        g.DrawArc(pen, 1, 3, 14, 10, 180, 180);
        g.FillEllipse(brush, 6.2f, 6.2f, 3.6f, 3.6f);
    });

    private static Bitmap CreateStretchIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(56, 189, 248), 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var brush = new SolidBrush(Color.FromArgb(56, 189, 248));
        g.FillEllipse(brush, 6, 1, 4, 4);
        g.DrawLine(pen, 8, 5, 8, 11);
        g.DrawLine(pen, 3, 4, 8, 7);
        g.DrawLine(pen, 8, 7, 13, 4);
        g.DrawLine(pen, 8, 11, 5, 15);
        g.DrawLine(pen, 8, 11, 11, 15);
    });

    private static Bitmap CreateClockIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(56, 189, 248), 1.4f);
        using var handPen = new Pen(Color.FromArgb(56, 189, 248), 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawEllipse(pen, 1.5f, 1.5f, 13f, 13f);
        g.DrawLine(handPen, 8f, 8f, 8f, 4.5f);
        g.DrawLine(handPen, 8f, 8f, 11f, 8f);
    });

    private static Bitmap CreateResumeIcon() => CreateMenuIcon(g =>
    {
        using var brush = new SolidBrush(Color.FromArgb(52, 211, 153));
        var points = new[] { new PointF(4.5f, 3f), new PointF(12.5f, 8f), new PointF(4.5f, 13f) };
        g.FillPolygon(brush, points);
    });

    private static Bitmap CreatePauseIcon() => CreateMenuIcon(g =>
    {
        using var brush = new SolidBrush(Color.FromArgb(244, 114, 182));
        g.FillRectangle(brush, 3.5f, 3f, 3f, 10f);
        g.FillRectangle(brush, 9.5f, 3f, 3f, 10f);
    });

    private static Bitmap CreateSettingsIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(148, 163, 184), 1.4f);
        using var brush = new SolidBrush(Color.FromArgb(148, 163, 184));
        g.DrawEllipse(pen, 3.5f, 3.5f, 9f, 9f);
        g.FillEllipse(brush, 6.2f, 6.2f, 3.6f, 3.6f);
        g.DrawLine(pen, 8, 1, 8, 3.5f);
        g.DrawLine(pen, 8, 12.5f, 8, 15);
        g.DrawLine(pen, 1, 8, 3.5f, 8);
        g.DrawLine(pen, 12.5f, 8, 15, 8);
    });

    private static Bitmap CreateExitIcon() => CreateMenuIcon(g =>
    {
        using var pen = new Pen(Color.FromArgb(248, 113, 113), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(pen, 4, 4, 12, 12);
        g.DrawLine(pen, 12, 4, 4, 12);
    });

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
