using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace DailyInterval;

public enum TimePeriod
{
    LateNight, // 22:00 - 05:59
    Morning,   // 06:00 - 11:59
    Afternoon, // 12:00 - 17:59
    Evening    // 18:00 - 21:59
}

public sealed record SystemContextSnapshot(
    DateTime Timestamp,
    TimePeriod Period,
    int Hour,
    int ProcessCount,
    int MemoryLoadPercent,
    ulong TotalPhysicalMemoryMb,
    ulong AvailablePhysicalMemoryMb,
    bool IsLateNight,
    bool IsHeavyWorkload
);

/// <summary>
/// Probes lightweight system metrics (time of day, process workload, RAM utilization)
/// on a background thread so the mascot can react to real ambient context with zero UI lag.
/// </summary>
public static class SystemContextDetector
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;

        public static MEMORYSTATUSEX Create() => new() { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    public const int HeavyProcessThreshold = 140;
    public const int HeavyMemoryThresholdPercent = 80;
    private const int RefreshIntervalSeconds = 25;

    private static volatile SystemContextSnapshot _cachedSnapshot = CreateDefaultSnapshot();
    private static SystemContextSnapshot? _testOverride;
    private static readonly CancellationTokenSource _cts = new();

    static SystemContextDetector()
    {
        // Sample once immediately
        try
        {
            _cachedSnapshot = SampleSnapshot();
        }
        catch
        {
            _cachedSnapshot = CreateDefaultSnapshot();
        }

        // Start background throttled sampling task
        Task.Run(async () =>
        {
            var timer = new PeriodicTimer(TimeSpan.FromSeconds(RefreshIntervalSeconds));
            while (!_cts.IsCancellationRequested && await timer.WaitForNextTickAsync(_cts.Token).ConfigureAwait(false))
            {
                try
                {
                    _cachedSnapshot = SampleSnapshot();
                }
                catch
                {
                    // Preserve stability under any OS quirk
                }
            }
        });
    }

    public static SystemContextSnapshot GetSnapshot()
    {
        return _testOverride ?? _cachedSnapshot;
    }

    public static void SetOverride(SystemContextSnapshot? overrideSnapshot)
    {
        _testOverride = overrideSnapshot;
    }

    public static TimePeriod ClassifyTime(int hour) => hour switch
    {
        >= 22 or < 6 => TimePeriod.LateNight,
        >= 6 and < 12 => TimePeriod.Morning,
        >= 12 and < 18 => TimePeriod.Afternoon,
        _ => TimePeriod.Evening
    };

    private static SystemContextSnapshot CreateDefaultSnapshot()
    {
        DateTime now = DateTime.Now;
        var period = ClassifyTime(now.Hour);
        return new SystemContextSnapshot(
            Timestamp: now,
            Period: period,
            Hour: now.Hour,
            ProcessCount: 0,
            MemoryLoadPercent: 0,
            TotalPhysicalMemoryMb: 0,
            AvailablePhysicalMemoryMb: 0,
            IsLateNight: period == TimePeriod.LateNight,
            IsHeavyWorkload: false
        );
    }

    private static SystemContextSnapshot SampleSnapshot()
    {
        DateTime now = DateTime.Now;
        var period = ClassifyTime(now.Hour);
        bool isLateNight = period == TimePeriod.LateNight;

        int processCount = 0;
        try
        {
            processCount = Process.GetProcesses().Length;
        }
        catch
        {
            processCount = 0;
        }

        int memLoad = 0;
        ulong totalMb = 0;
        ulong availMb = 0;

        try
        {
            var memStatus = MEMORYSTATUSEX.Create();
            if (GlobalMemoryStatusEx(ref memStatus))
            {
                memLoad = (int)memStatus.dwMemoryLoad;
                totalMb = memStatus.ullTotalPhys / (1024 * 1024);
                availMb = memStatus.ullAvailPhys / (1024 * 1024);
            }
        }
        catch
        {
            memLoad = 0;
        }

        bool isHeavyWorkload = (processCount >= HeavyProcessThreshold) || (memLoad >= HeavyMemoryThresholdPercent);

        return new SystemContextSnapshot(
            Timestamp: now,
            Period: period,
            Hour: now.Hour,
            ProcessCount: processCount,
            MemoryLoadPercent: memLoad,
            TotalPhysicalMemoryMb: totalMb,
            AvailablePhysicalMemoryMb: availMb,
            IsLateNight: isLateNight,
            IsHeavyWorkload: isHeavyWorkload
        );
    }
}
