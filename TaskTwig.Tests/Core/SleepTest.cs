using System;
using NUnit.Framework;
using TaskTwig.Core;

namespace TaskTwig.Tests.Core;

[TestFixture]
[TestOf(typeof(Sleep))]
public class SleepTest
{
    [Test]
    public void Length_IsEndTimeMinusStartTime()
    {
        var start = new DateTime(2026, 12, 7, 22, 30, 0);
        var end = new DateTime(2026, 12, 8, 6, 15, 0);

        Assert.That(new Sleep(start, end).Length, Is.EqualTo(TimeSpan.FromHours(7.75)));
    }

    [Test]
    public void Date_IsTheDayBeforeEndDate()
    {
        var sleep = new Sleep(new DateTime(2026, 12, 7, 22, 0, 0), new DateTime(2026, 12, 8, 6, 0, 0));

        Assert.That(sleep.Date, Is.EqualTo(new DateOnly(2026, 12, 7)));
    }

    [Test]
    public void CompareTo_OrdersBySleepDate_AndPlacesNullFirst()
    {
        var first = new Sleep(DateTime.MinValue, new DateTime(2026, 12, 8, 6, 0, 0));
        var second = new Sleep(DateTime.MinValue, new DateTime(2026, 12, 9, 6, 0, 0));

        Assert.That(first.CompareTo(second), Is.LessThan(0));
        Assert.That(second.CompareTo(first), Is.GreaterThan(0));
        Assert.That(first.CompareTo(null), Is.GreaterThan(0));
    }
}