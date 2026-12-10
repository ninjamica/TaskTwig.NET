using System;
using System.IO.Hashing;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core.TwigInterval;

/// <summary>
/// An interval which occurs and is due every day, automatically updating when <see cref="TwigTime.Today"/> changes.
/// </summary>
public partial class DailyInterval : HashableObject, ITwigInterval
{
    /// <summary>
    /// When <c>true</c>, the interval is also due daily (has an end date every day). When <c>false</c>, the interval
    /// has no due date (end date is <c>null</c>), although the interval still occurs daily and still automatically
    /// reoccurs every day.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial bool IsDueDaily { get; set; } = true;

    partial void OnIsDueDailyChanged(bool value) => Refresh();

    /// <inheritdoc />
    [JsonIgnore]
    [ObservableProperty]
    public partial DateOnly? StartDate { get; private set; } = TwigTime.Today;

    /// <inheritdoc />
    [JsonIgnore]
    [ObservableProperty]
    public partial DateOnly? EndDate { get; private set; } = TwigTime.Today;

    /// <inheritdoc />
    public void Refresh()
    {
        StartDate = TwigTime.Today;
        EndDate = IsDueDaily ? TwigTime.Today : null;
    }

    /// <inheritdoc />
    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("DailyInterval"u8);
        hashAlgorithm.Append(BitConverter.GetBytes(IsDueDaily));
    }
}