using System;
using NUnit.Framework;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Tests.Core.TwigInterval;

[TestFixture]
[TestOf(typeof(SimpleRepeatingInterval))]
public class SimpleRepeatingIntervalTest
{
    [TestCase(DateUnit.Day, 3, 3)]
    [TestCase(DateUnit.Week, 2, 14)]
    [TestCase(DateUnit.Month, 4, 121)]
    [TestCase(DateUnit.Year, 1, 365)]
    public void CompleteInterval_AdvancesByConfiguredSpacing(DateUnit unit, int spacing, int expectedDays)
    {
        var referenceDate = new DateOnly(2026, 12, 1);
        var interval = new SimpleRepeatingInterval
        {
            ReferenceDate = referenceDate,
            IntervalSpacing = spacing,
            IntervalSpacingUnit = unit
        };

        interval.CompleteInterval(referenceDate);

        Assert.That(interval.ReferenceDate, Is.EqualTo(referenceDate.AddDays(expectedDays)));
    } 

    [Test]
    public void ReverseInterval_RestoresPreviousReferenceDate()
    {
        var referenceDate = new DateOnly(2026, 12, 8);
        var interval = new SimpleRepeatingInterval { ReferenceDate = referenceDate };

        interval.CompleteInterval(referenceDate);
        interval.ReverseInterval();

        Assert.That(interval.ReferenceDate, Is.EqualTo(referenceDate));
    }
    
    // [Test]
    // public void SimpleRepeatingInterval_RejectsValuesBelowOne()
    // {
    //     var interval = new SimpleRepeatingInterval
    //     {
    //         ReferenceDate = DateOnly.MinValue,
    //         IntervalSpacing = 0,
    //         IntervalSpacingUnit = DateUnit.Day
    //     };
    //
    //     Assert.That(interval.HasErrors, Is.True);
    //     Assert.That(interval.GetErrors(nameof(SimpleRepeatingInterval.IntervalSpacing)), Is.Not.Empty);
    // }
}