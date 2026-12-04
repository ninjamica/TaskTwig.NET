using System;
using System.IO.Hashing;
using System.Text.Json.Serialization;

namespace TaskTwig.Core.TwigInterval;

/// <summary>
/// An interval which occurs and is due every day, automatically updating when <see cref="TwigTime.Today"/> changes.
/// </summary>
public class DailyInterval : HashableObject, ITwigInterval
{
    /// <inheritdoc />
    [JsonIgnore]
    public DateOnly? StartDate => TwigTime.Today;

    /// <inheritdoc />
    [JsonIgnore]
    public DateOnly? EndDate => TwigTime.Today;

    /// <inheritdoc />
    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("DailyInterval"u8);
    }
}