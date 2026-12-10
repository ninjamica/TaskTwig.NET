using System;
using NUnit.Framework;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Tests.Core.TwigInterval;

[TestFixture]
[TestOf(typeof(RepeatingInterval))]
public class RepeatingIntervalTest
{
    //TODO: Tests for auto repeating, skip missed, start from completion
    
    [Test]
    public void StartDateOffsetUnitNone_ProducesNullStartDate()
    {
        var interval = new SimpleRepeatingInterval
        {
            ReferenceDate = new DateOnly(2026, 12, 8),
            StartDateOffsetUnit = IntervalOffsetUnit.None
        };

        Assert.That(interval.StartDate, Is.Null);
    }

    [Test]
    public void EndDateOffsetUnitNone_ProducesNullEndDate()
    {
        var interval = new SimpleRepeatingInterval
        {
            ReferenceDate = new DateOnly(2026, 12, 8),
            EndDateOffsetUnit = IntervalOffsetUnit.None
        };

        Assert.That(interval.EndDate, Is.Null);
    }
    
    [TestCase(IntervalOffsetUnit.Day, -5, -5)]
    [TestCase(IntervalOffsetUnit.Week, 2, 14)]
    [TestCase(IntervalOffsetUnit.Month, -1, -30)]
    public void StartDate_ApplyConfiguredOffsetsAndUnits(IntervalOffsetUnit unit, int offset, int expectedDays)
    {
        var referenceDate = new DateOnly(2026, 12, 8);
        var interval = new SimpleRepeatingInterval
        {
            ReferenceDate = referenceDate,
            StartDateOffset = offset,
            StartDateOffsetUnit = unit
        };

        Assert.That(interval.StartDate, Is.EqualTo(referenceDate.AddDays(expectedDays)));
    }
    
    [TestCase(IntervalOffsetUnit.Day, 14, 14)]
    [TestCase(IntervalOffsetUnit.Week, -3, -21)]
    [TestCase(IntervalOffsetUnit.Month, 2, 62)]
    public void EndDate_ApplyConfiguredOffsetsAndUnits(IntervalOffsetUnit unit, int offset, int expectedDays)
    {
        var referenceDate = new DateOnly(2026, 12, 8);
        var interval = new SimpleRepeatingInterval
        {
            ReferenceDate = referenceDate,
            EndDateOffset = offset,
            EndDateOffsetUnit = unit
        };

        Assert.That(interval.EndDate, Is.EqualTo(referenceDate.AddDays(expectedDays)));
    }
}