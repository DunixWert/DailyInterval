using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;

namespace DailyInterval;

public static class SoundService
{
    private static byte[]? _startChimeWav;
    private static byte[]? _endChimeWav;
    private static byte[]? _checkmarkWav;
    private static readonly object LockObj = new();

    public static void PlayBreakStart()
    {
        Task.Run(() =>
        {
            try
            {
                EnsureWavsGenerated();
                if (_startChimeWav != null)
                {
                    using var stream = new MemoryStream(_startChimeWav);
                    using var player = new SoundPlayer(stream);
                    player.Play();
                }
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
                EnsureWavsGenerated();
                if (_endChimeWav != null)
                {
                    using var stream = new MemoryStream(_endChimeWav);
                    using var player = new SoundPlayer(stream);
                    player.Play();
                }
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
                EnsureWavsGenerated();
                if (_checkmarkWav != null)
                {
                    using var stream = new MemoryStream(_checkmarkWav);
                    using var player = new SoundPlayer(stream);
                    player.Play();
                }
            }
            catch
            {
                // Silently handle audio playback errors
            }
        });
    }

    private static void EnsureWavsGenerated()
    {
        if (_startChimeWav != null && _endChimeWav != null && _checkmarkWav != null) return;

        lock (LockObj)
        {
            if (_startChimeWav == null || _endChimeWav == null)
            {
                // Warm, calming Tibetan singing bowl / soft marimba tones
                _startChimeWav = GenerateWarmChimeWav(
                    notes: new[] { 659.25, 987.77 },
                    offsets: new[] { 0.0, 0.14 },
                    durationSec: 1.5,
                    volume: 0.32
                );

                _endChimeWav = GenerateWarmChimeWav(
                    notes: new[] { 987.77, 659.25 },
                    offsets: new[] { 0.0, 0.15 },
                    durationSec: 1.6,
                    volume: 0.30
                );
            }

            if (_checkmarkWav == null)
            {
                // Subtle tactile click/pop for checklist item completion (warm glass tick)
                _checkmarkWav = GenerateCheckmarkPopWav(1320.0, 0.07, 0.28);
            }
        }
    }

    private static byte[] GenerateCheckmarkPopWav(double frequency, double durationSec, double volume)
    {
        const int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * durationSec);
        var buffer = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            double t = (double)i / sampleRate;
            double attack = t < 0.005 ? t / 0.005 : 1.0;
            double decay = Math.Exp(-55.0 * t);
            double envelope = attack * decay;

            // Frequency pitch bend slightly upwards for satisfying "pop"
            double currentFreq = frequency + (400.0 * (1.0 - t / durationSec));
            double sample = Math.Sin(2.0 * Math.PI * currentFreq * t) * envelope * volume;
            buffer[i] = (float)sample;
        }

        return BufferToWav(buffer, sampleRate);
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

                double attack = t < 0.06 ? 0.5 * (1.0 - Math.Cos(Math.PI * t / 0.06)) : 1.0;
                double decay = Math.Exp(-2.4 * t);
                double envelope = attack * decay;

                double s1 = Math.Sin(2.0 * Math.PI * f0 * t);
                double s2 = 0.22 * Math.Sin(2.0 * Math.PI * (f0 * 2.0) * t);
                double s3 = 0.06 * Math.Sin(2.0 * Math.PI * (f0 * 3.0) * t);

                double sample = (s1 + s2 + s3) * envelope * volume;
                buffer[i] += (float)sample;
            }
        }

        // Peak normalization
        float maxVal = 0.0001f;
        for (int i = 0; i < totalSamples; i++)
        {
            float abs = Math.Abs(buffer[i]);
            if (abs > maxVal) maxVal = abs;
        }

        float scale = maxVal > 0.85f ? 0.85f / maxVal : 1.0f;
        for (int i = 0; i < totalSamples; i++)
        {
            buffer[i] *= scale;
        }

        return BufferToWav(buffer, sampleRate);
    }

    private static byte[] BufferToWav(float[] buffer, int sampleRate)
    {
        int totalSamples = buffer.Length;
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        int subChunk2Size = totalSamples * 2;
        int chunkSize = 36 + subChunk2Size;

        writer.Write("RIFF"u8.ToArray());
        writer.Write(chunkSize);
        writer.Write("WAVE"u8.ToArray());

        writer.Write("fmt "u8.ToArray());
        writer.Write(16);
        writer.Write((short)1); // PCM
        writer.Write((short)1); // Mono
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);

        writer.Write("data"u8.ToArray());
        writer.Write(subChunk2Size);

        for (int i = 0; i < totalSamples; i++)
        {
            float s = Math.Clamp(buffer[i], -1.0f, 1.0f);
            short pcm = (short)(s * 32767);
            writer.Write(pcm);
        }

        writer.Flush();
        return ms.ToArray();
    }
}
