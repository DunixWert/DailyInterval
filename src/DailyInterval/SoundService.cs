using System;
using System.IO;
using System.Media;
using System.Reflection;
using System.Threading.Tasks;

namespace DailyInterval;

public static class SoundService
{
    private static byte[]? _startChimeWav;
    private static byte[]? _windChimeWav;
    private static byte[]? _tickWav;
    private static byte[]? _checkmarkWav;

    private static SoundPlayer? _startChimePlayer;
    private static SoundPlayer? _windChimePlayer;
    private static SoundPlayer? _tickPlayer;
    private static SoundPlayer? _checkmarkPlayer;

    private static MemoryStream? _startChimeStream;
    private static MemoryStream? _windChimeStream;
    private static MemoryStream? _tickStream;
    private static MemoryStream? _checkmarkStream;

    private static readonly object LockObj = new();
    private static bool _initialized;

    public static void PlayBreakStart()
    {
        Task.Run(() =>
        {
            try
            {
                EnsureLoaded();
                _startChimePlayer?.Play();
            }
            catch
            {
                // Silently handle audio playback errors
            }
        });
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
                _startChimeWav = LoadEmbeddedWav("DailyInterval.Assets.Sounds.break_start.wav");
                if (_startChimeWav == null)
                {
                    _startChimeWav = GenerateWarmChimeWav(new[] { 659.25, 987.77 }, new[] { 0.0, 0.14 }, 1.5, 0.22);
                }
                if (_startChimeWav != null)
                {
                    _startChimeStream = new MemoryStream(_startChimeWav);
                    _startChimePlayer = new SoundPlayer(_startChimeStream);
                    _startChimePlayer.Load();
                }

                _windChimeWav = LoadEmbeddedWav("DailyInterval.Assets.Sounds.wind_chime.wav");
                if (_windChimeWav == null)
                {
                    _windChimeWav = GenerateWarmChimeWav(new[] { 987.77, 659.25 }, new[] { 0.0, 0.15 }, 1.6, 0.22);
                }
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

    private static byte[] GenerateWarmChimeWav(double[] notes, double[] offsets, double durationSec, double volume)
    {
        const int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * durationSec);
        var buffer = new float[totalSamples];

        for (int n = 0; n < notes.Length; n++)
        {
            double f0 = notes[n];
            double startSec = offsets[n];
            int startIndex = (int)(startSec * sampleRate);

            for (int i = startIndex; i < totalSamples; i++)
            {
                double t = (double)(i - startIndex) / sampleRate;
                double attack = t < 0.08 ? 0.5 * (1.0 - Math.Cos(Math.PI * t / 0.08)) : 1.0;
                double decay = Math.Exp(-2.2 * t);
                double envelope = attack * decay;

                double s1 = Math.Sin(2.0 * Math.PI * f0 * t);
                double s2 = 0.20 * Math.Sin(2.0 * Math.PI * (f0 * 2.0) * t);
                double s3 = 0.05 * Math.Sin(2.0 * Math.PI * (f0 * 3.0) * t);

                double sample = (s1 + s2 + s3) * envelope * volume;
                buffer[i] += (float)sample;
            }
        }

        float maxVal = 0.0001f;
        for (int i = 0; i < totalSamples; i++)
        {
            float abs = Math.Abs(buffer[i]);
            if (abs > maxVal) maxVal = abs;
        }

        float scale = maxVal > 0.85f ? 0.85f / maxVal : 1.0f;

        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        int subChunk2Size = totalSamples * 2;
        int chunkSize = 36 + subChunk2Size;

        writer.Write("RIFF"u8.ToArray());
        writer.Write(chunkSize);
        writer.Write("WAVE"u8.ToArray());

        writer.Write("fmt "u8.ToArray());
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);

        writer.Write("data"u8.ToArray());
        writer.Write(subChunk2Size);

        for (int i = 0; i < totalSamples; i++)
        {
            float s = Math.Clamp(buffer[i] * scale, -1.0f, 1.0f);
            short pcm = (short)(s * 32767);
            writer.Write(pcm);
        }

        writer.Flush();
        return ms.ToArray();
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
