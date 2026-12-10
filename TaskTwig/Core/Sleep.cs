using System;
using System.IO.Hashing;
using System.Text.Json.Serialization;

namespace TaskTwig.Core;

public class Sleep(DateTime startTime, DateTime endTime) : HashableObject, IComparable<Sleep>
{
    /// <summary>
    /// Represents the json scheme version for sleep records
    /// </summary>
    public const int JsonVersion = 1;
    
    public DateTime StartTime { get; } = startTime;
    public DateTime EndTime { get; } = endTime;

    [JsonIgnore]
    public TimeSpan Length => EndTime.Subtract(StartTime);

    [JsonIgnore]
    public DateOnly Date => DateOnly.FromDateTime(EndTime).AddDays(-1);

    /// <inheritdoc />
    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append(BitConverter.GetBytes(StartTime.ToBinary()));
        hashAlgorithm.Append(BitConverter.GetBytes(EndTime.ToBinary()));
    }

    public int CompareTo(Sleep? other)
    {
        return Date.CompareTo(other?.Date);
    }
}
