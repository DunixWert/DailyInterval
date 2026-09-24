using System;
using System.Runtime.InteropServices;

namespace DailyInterval;

public static class IdleDetector
{
    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO
    {
        public static readonly int SizeOf = Marshal.SizeOf(typeof(LASTINPUTINFO));

        [MarshalAs(UnmanagedType.U4)]
        public int cbSize;

        [MarshalAs(UnmanagedType.U4)]
        public uint dwTime;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

    public static TimeSpan GetIdleTime()
    {
        var lastInput = new LASTINPUTINFO { cbSize = LASTINPUTINFO.SizeOf };

        if (!GetLastInputInfo(ref lastInput))
        {
            return TimeSpan.Zero;
        }

        uint tickCount = (uint)Environment.TickCount;
        uint idleTicks = tickCount >= lastInput.dwTime ? tickCount - lastInput.dwTime : (uint.MaxValue - lastInput.dwTime + tickCount);

        return TimeSpan.FromMilliseconds(idleTicks);
    }
}
