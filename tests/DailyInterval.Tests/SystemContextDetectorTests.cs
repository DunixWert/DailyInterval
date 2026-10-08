using System;
using DailyInterval;
using Xunit;

namespace DailyInterval.Tests;

public class SystemContextDetectorTests
{
    [Theory]
    [InlineData(22, TimePeriod.LateNight)]
    [InlineData(23, TimePeriod.LateNight)]
    [InlineData(0, TimePeriod.LateNight)]
    [InlineData(3, TimePeriod.LateNight)]
    [InlineData(5, TimePeriod.LateNight)]
    [InlineData(6, TimePeriod.Morning)]
    [InlineData(9, TimePeriod.Morning)]
    [InlineData(11, TimePeriod.Morning)]
    [InlineData(12, TimePeriod.Afternoon)]
    [InlineData(15, TimePeriod.Afternoon)]
    [InlineData(17, TimePeriod.Afternoon)]
    [InlineData(18, TimePeriod.Evening)]
    [InlineData(21, TimePeriod.Evening)]
    public void ClassifyTime_ClassifiesAllHoursCorrectly(int hour, TimePeriod expected)
    {
        var result = SystemContextDetector.ClassifyTime(hour);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetSnapshot_ReturnsValidSnapshot()
    {
        var snapshot = SystemContextDetector.GetSnapshot();
        Assert.NotNull(snapshot);
        Assert.True(snapshot.Hour >= 0 && snapshot.Hour <= 23);
    }

    [Fact]
    public void SetOverride_OverridesSnapshot()
    {
        var custom = new SystemContextSnapshot(
            Timestamp: DateTime.Now,
            Period: TimePeriod.LateNight,
            Hour: 23,
            ProcessCount: 200,
            MemoryLoadPercent: 88,
            TotalPhysicalMemoryMb: 16384,
            AvailablePhysicalMemoryMb: 2048,
            IsLateNight: true,
            IsHeavyWorkload: true
        );

        try
        {
            SystemContextDetector.SetOverride(custom);
            var snapshot = SystemContextDetector.GetSnapshot();
            Assert.Same(custom, snapshot);
            Assert.True(snapshot.IsLateNight);
            Assert.True(snapshot.IsHeavyWorkload);
        }
        finally
        {
            SystemContextDetector.SetOverride(null);
        }
    }
}
