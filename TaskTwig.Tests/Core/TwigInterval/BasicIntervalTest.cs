using System;
using NUnit.Framework;
using TaskTwig.Core;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Tests.Core.TwigInterval;

[TestFixture]
public class BasicIntervalTest
{
    [Test]
    [TestOf(typeof(NoDateInterval))]
    public void NoDateInterval_HasNoBounds()
    {
        var interval = new NoDateInterval();

        Assert.That(interval.StartDate, Is.Null);
        Assert.That(interval.EndDate, Is.Null);
    }

    [Test]
    [TestOf(typeof(DailyInterval))]
    public void DailyInterval_BoundsAreToday()
    {
        var interval = new DailyInterval();

        Assert.That(interval.StartDate, Is.EqualTo(TwigTime.Today));
        Assert.That(interval.EndDate, Is.EqualTo(TwigTime.Today));
    }

    [Test]
    [TestOf(typeof(FixedInterval))]
    public void FixedInterval_ExposesConfiguredBounds()
    {
        var start = new DateOnly(2026, 12, 8);
        var end = new DateOnly(2026, 12, 10);
        var interval = new FixedInterval { StartDate = start, EndDate = end };

        Assert.That(interval.StartDate, Is.EqualTo(start));
        Assert.That(interval.EndDate, Is.EqualTo(end));
    }

    [Test]
    [TestOf(typeof(FixedInterval))]
    public void FixedInterval_ExposesNullBounds()
    {
        var interval = new FixedInterval();

        Assert.That(interval.StartDate, Is.Null);
        Assert.That(interval.EndDate, Is.Null);
    }
}
