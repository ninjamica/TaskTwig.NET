using System;
using NUnit.Framework;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Tests.Core.TwigInterval;

[TestFixture]
[TestOf(typeof(MonthInterval))]
public class MonthIntervalTest
{
    [Test]
    public void DateToDayOfMonthMap_SetsOnlyTheCorrespondingBit([Random(1, 31, 5, Distinct = true)] int day)
    {
        Assert.That(MonthInterval.DayOfMonthToMap(day), Is.EqualTo(1u << (day - 1)));
    }

    /// <summary>
    /// Verifies <see cref="MonthInterval.NextReferenceDate"/> through <see cref="RepeatingInterval.CompleteInterval"/>
    /// across multiple days in a month and across a month/year boundary.
    /// </summary>
    [Test]
    public void NextReferenceDate()
    {
        var interval = new MonthInterval
        {
            DaysOfMonthMap = MonthInterval.DaysOfMonthToMap(7, 15),
            ReferenceDate = new DateOnly(2026, 12, 1)
        };

        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 7)));
        
        interval.CompleteInterval(interval.ReferenceDate.Value);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 15)));
        
        interval.CompleteInterval(interval.ReferenceDate.Value);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2027, 1, 7)));
    }

    /// <summary>
    /// Verifies that <see cref="MonthInterval.MonthSpacing"/> applies only on interval completion, but not when
    /// manually setting ReferenceDate.
    /// </summary>
    [Test]
    public void MonthSpacing_OnlyAppliesToCompleteInterval()
    {
        var interval = new MonthInterval
        {
            DaysOfMonthMap = MonthInterval.DaysOfMonthToMap(15),
            MonthSpacing = 2,
            ReferenceDate = new DateOnly(2026, 12, 1)
        };
        
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 15)));
        
        interval.ReferenceDate = new DateOnly(2027, 1, 1);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2027, 1, 15)));
        
        interval.CompleteInterval(interval.ReferenceDate.Value);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2027, 3, 15)));
    }

    [Test]
    public void ReferenceDate_ClampsDayToShorterMonth()
    {
        var interval = new MonthInterval
        {
            DaysOfMonthMap = MonthInterval.DayOfMonthToMap(31),
            MonthSpacing = 2,
            ReferenceDate = new DateOnly(2027, 2, 1)
        };

        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2027, 2, 28)));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void MonthSpacing_RejectsValuesBelowOne(int spacing)
    {
        var interval = new MonthInterval { MonthSpacing = spacing };

        Assert.That(interval.HasErrors, Is.True);
        Assert.That(interval.GetErrors(nameof(MonthInterval.MonthSpacing)), Is.Not.Empty);
    }
}