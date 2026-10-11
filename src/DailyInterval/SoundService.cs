using System;
using System.IO;
using System.Media;
using System.Reflection;
using System.Threading.Tasks;

namespace DailyInterval;

public static class SoundService
{
    private static byte[]? _windChimeWav;
    private static byte[]? _tickWav;
    private static byte[]? _checkmarkWav;

    private static SoundPlayer? _windChimePlayer;
    private static SoundPlayer? _tickPlayer;
    private static SoundPlayer? _checkmarkPlayer;

    private static MemoryStream? _windChimeStream;
    private static MemoryStream? _tickStream;
    private static MemoryStream? _checkmarkStream;

    private static readonly object LockObj = new();
    private static bool _initialized;

    public static void PlayBreakStart()
    {
        // Break start is kept silent per user preference (no harsh chime),
        // allowing the countdown with second-ticks to start smoothly.
    }

    public static void PlayBreakEnd()
    {
        Task.Run(() =>
        {
            try
            {
                EnsureLoaded();
                _windChimePlayer?.Play();
            }
            catch
            {
                // Silently handle audio playback errors
            }
        });
    }

    public static void PlayTick()
    {
        Task.Run(() =>
        {
            try
            {
                EnsureLoaded();
                _tickPlayer?.Play();
            }
            catch
            {
                // Silently handle audio playback errors
            }
        });
    }

    public static void PlayCheckmark()
    {
        Task.Run(() =>
        {
            try
            {
                EnsureLoaded();
                _checkmarkPlayer?.Play();
            }
            catch
            {
                // Silently handle audio playback errors
            }
        });
    }

    private static void EnsureLoaded()
    {
        if (_initialized) return;

        lock (LockObj)
        {
            if (_initialized) return;

            try
            {
                _windChimeWav = LoadEmbeddedWav("DailyInterval.Assets.Sounds.wind_chime.wav");
                if (_windChimeWav != null)
                {
                    _windChimeStream = new MemoryStream(_windChimeWav);
                    _windChimePlayer = new SoundPlayer(_windChimeStream);
                    _windChimePlayer.Load();
                }

                _tickWav = LoadEmbeddedWav("DailyInterval.Assets.Sounds.pomodoro_tick.wav");
                if (_tickWav != null)
                {
                    _tickStream = new MemoryStream(_tickWav);
                    _tickPlayer = new SoundPlayer(_tickStream);
                    _tickPlayer.Load();
                }

                _checkmarkWav = LoadEmbeddedWav("DailyInterval.Assets.Sounds.checklist_tick.wav");
                if (_checkmarkWav != null)
                {
                    _checkmarkStream = new MemoryStream(_checkmarkWav);
                    _checkmarkPlayer = new SoundPlayer(_checkmarkStream);
                    _checkmarkPlayer.Load();
                }
            }
            catch
            {
                // Best effort loading
            }
            finally
            {
                _initialized = true;
            }
        }
    }

    private static byte[]? LoadEmbeddedWav(string resourceName)
    {
        var assembly = typeof(SoundService).Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null) return null;

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }
}
