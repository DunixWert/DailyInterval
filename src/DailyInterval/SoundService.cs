using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;

namespace DailyInterval;

public static class SoundService
{
    private static byte[]? _startChimeWav;
    private static byte[]? _endChimeWav;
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

    private static void EnsureWavsGenerated()
    {
        if (_startChimeWav != null && _endChimeWav != null) return;

        lock (LockObj)
        {
            if (_startChimeWav != null && _endChimeWav != null) return;

            // Start chime: Soft ascending two-tone bell (E5 -> A5)
            _startChimeWav = GenerateBellChordWav(new[] { 659.25, 880.0 }, new[] { 0.0, 0.16 }, 1.4);

            // End chime: Peaceful resolution chime (G5 -> C6)
            _endChimeWav = GenerateBellChordWav(new[] { 783.99, 1046.5 }, new[] { 0.0, 0.18 }, 1.6);
        }
    }

    private static byte[] GenerateBellChordWav(double[] frequencies, double[] offsets, double totalDurationSec)
    {
        const int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * totalDurationSec);
        var samples = new float[totalSamples];

        for (int note = 0; note < frequencies.Length; note++)
        {
            double f0 = frequencies[note];
            double startSec = offsets[note];
            int startIndex = (int)(startSec * sampleRate);

            for (int i = startIndex; i < totalSamples; i++)
            {
                double t = (double)(i - startIndex) / sampleRate;

                // Fast attack (15ms) and smooth exponential decay
                double attack = Math.Min(1.0, t / 0.015);
                double decay = Math.Exp(-3.2 * t);
                double envelope = attack * decay;

                // Harmonics for a pleasant, rich bell resonance
                double fundamental = Math.Sin(2.0 * Math.PI * f0 * t);
                double overtone1 = 0.35 * Math.Sin(2.0 * Math.PI * (f0 * 2.0) * t);
                double overtone2 = 0.15 * Math.Sin(2.0 * Math.PI * (f0 * 3.0) * t);
                double overtone3 = 0.08 * Math.Sin(2.0 * Math.PI * (f0 * 4.2) * t);

                double sampleValue = (fundamental + overtone1 + overtone2 + overtone3) * envelope * 0.45;
                samples[i] += (float)sampleValue;
            }
        }

        // Convert float samples to 16-bit PCM WAV bytes
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        int subChunk2Size = totalSamples * 2; // 16-bit mono
        int chunkSize = 36 + subChunk2Size;

        // RIFF header
        writer.Write("RIFF"u8.ToArray());
        writer.Write(chunkSize);
        writer.Write("WAVE"u8.ToArray());

        // fmt sub-chunk
        writer.Write("fmt "u8.ToArray());
        writer.Write(16); // SubChunk1Size for PCM
        writer.Write((short)1); // AudioFormat: PCM
        writer.Write((short)1); // NumChannels: Mono
        writer.Write(sampleRate); // SampleRate
        writer.Write(sampleRate * 2); // ByteRate
        writer.Write((short)2); // BlockAlign
        writer.Write((short)16); // BitsPerSample

        // data sub-chunk
        writer.Write("data"u8.ToArray());
        writer.Write(subChunk2Size);

        for (int i = 0; i < totalSamples; i++)
        {
            float s = Math.Clamp(samples[i], -1.0f, 1.0f);
            short pcm = (short)(s * 32767);
            writer.Write(pcm);
        }

        writer.Flush();
        return ms.ToArray();
    }
}
