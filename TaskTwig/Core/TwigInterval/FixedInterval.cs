using System;
using System.IO.Hashing;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core.TwigInterval;

/// <summary>
/// A simple interval with fixed start/stop dates.
/// </summary>
/// <remarks>
/// Setting <see cref="StartDate"/> to <c>null</c> represents no start date, or the interval always being started.
/// Setting <see cref="EndDate"/> to <c>null</c> represents no end date, or the interval continuing forever without
/// an end. Setting both to <c>null</c> represents an interval that is always active.
/// </remarks>
public partial class FixedInterval : HashableObject, ITwigInterval
{
    /// <inheritdoc />
    [WatchForHash]
    [ObservableProperty]
    public partial DateOnly? StartDate { get; set; }

    /// <inheritdoc />
    [WatchForHash]
    [ObservableProperty]
    public partial DateOnly? EndDate { get; set; }

    /// <inheritdoc />
    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("FixedInterval"u8);
        
        if (StartDate.HasValue)
            hashAlgorithm.Append(BitConverter.GetBytes(StartDate.Value.DayNumber));
        if (EndDate.HasValue)
            hashAlgorithm.Append(BitConverter.GetBytes(EndDate.Value.DayNumber));
    }
}