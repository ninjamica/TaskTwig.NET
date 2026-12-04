using System;
using System.IO.Hashing;
using System.Text.Json.Serialization;

namespace TaskTwig.Core.TwigInterval;

public class NoDateInterval : HashableObject, ITwigInterval
{
    /// <inheritdoc />
    [JsonIgnore]
    public DateOnly? StartDate => null;

    /// <inheritdoc />
    [JsonIgnore]
    public DateOnly? EndDate => null;
    
    /// <inheritdoc />
    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("NoDateInterval"u8);
    }
}