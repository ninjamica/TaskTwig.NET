using System;
using System.IO.Hashing;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core.TwigInterval;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DateUnit
{
    Day,
    Week,
    Month,
    Year
}

/// <summary>
/// A simple <see cref="RepeatingInterval"/> where a fixed offset is applied between intervals, with configurable
/// value and units. 
/// </summary>
public partial class SimpleRepeatingInterval : TwigInterval.RepeatingInterval
{
    /// <summary>
    /// The number of <see cref="DateUnit"/>s (set by <see cref="IntervalSpacingUnit"/>) that the interval is spaced by.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial int IntervalSpacing { get; set; } = 1;

    /// <summary>
    /// The <see cref="DateUnit"/> used when calculating the interval spacing, multiplied by
    /// <see cref="IntervalSpacing"/>.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial DateUnit IntervalSpacingUnit { get; set; } = DateUnit.Day;

    /// <inheritdoc />
    protected override DateOnly? NextReferenceDate(DateOnly date)
    {
        return IntervalSpacingUnit switch
        {
            DateUnit.Day => date.AddDays(IntervalSpacing),
            DateUnit.Week => date.AddDays(IntervalSpacing * 7),
            DateUnit.Month => date.AddMonths(IntervalSpacing),
            DateUnit.Year => date.AddYears(IntervalSpacing),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    /// <inheritdoc />
    protected override DateOnly? PreviousReferenceDate(DateOnly date)
    {
        return IntervalSpacingUnit switch
        {
            DateUnit.Day => date.AddDays(-IntervalSpacing),
            DateUnit.Week => date.AddDays(-IntervalSpacing * 7),
            DateUnit.Month => date.AddMonths(-IntervalSpacing),
            DateUnit.Year => date.AddYears(-IntervalSpacing),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    /// <inheritdoc />
    protected override void AppendPartialHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("SimpleRepeatingInterval"u8);
        hashAlgorithm.Append(BitConverter.GetBytes(IntervalSpacing));
        hashAlgorithm.Append(BitConverter.GetBytes((int)IntervalSpacingUnit));
    }
}