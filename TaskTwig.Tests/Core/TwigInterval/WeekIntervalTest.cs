using System;
using NUnit.Framework;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Tests.Core.TwigInterval;

[TestFixture]
[TestOf(typeof(WeekInterval))]
public class WeekIntervalTest
{
    [Test]
    public void ReferenceDate_IsMovedToNextSelectedWeekday()
    {
        var interval = new WeekInterval
        {
            DayOfWeekMap = DayOfWeekFlag.Wednesday | DayOfWeekFlag.Friday,
            WeekSpacing = 2, // Ensure that WeekSpacing is ignored when overriding ReferenceDate
            ReferenceDate = new DateOnly(2026, 12, 7)
        };

        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 9)));
        
        interval.ReferenceDate = new DateOnly(2026, 12, 10);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 11)));
        
        interval.ReferenceDate = new DateOnly(2026, 12, 12);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 16)));
    }

    [Test]
    public void CompleteInterval_UsesWeekSpacingAndSelectedDays()
    {
        var interval = new WeekInterval
        {
            DayOfWeekMap = DayOfWeekFlag.Monday | DayOfWeekFlag.Wednesday,
            WeekSpacing = 2,
            ReferenceDate = new DateOnly(2026, 12, 5)
        };
        
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 7)));

        interval.CompleteInterval(interval.ReferenceDate!.Value);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 9)));

        interval.CompleteInterval(interval.ReferenceDate!.Value);
        Assert.That(interval.ReferenceDate, Is.EqualTo(new DateOnly(2026, 12, 21)));
    }

    [Test]
    public void WeekSpacing_RejectsValuesBelowOne()
    {
        var interval = new WeekInterval { WeekSpacing = 0 };

        Assert.That(interval.HasErrors, Is.True);
        Assert.That(interval.GetErrors(nameof(WeekInterval.WeekSpacing)), Is.Not.Empty);
    }
}