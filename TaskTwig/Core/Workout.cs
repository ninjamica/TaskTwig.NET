using System;
using System.IO.Hashing;
using System.Linq;
using System.Text.Json.Serialization;
using ObservableCollections;

namespace TaskTwig.Core;

public class Workout : HashableObject
{
    /// <summary>
    /// Represents the json scheme version for workouts and exercises
    /// </summary>
    public const int JsonVersion = 1;
    
    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }

    public required ObservableDictionary<Exercise, int> Exercises
    {
        get;
        init
        {
            field = value;
            field.CollectionChanged += (in _) => InvalidateCachedHash();
        }
    } = [];

    [JsonIgnore]
    public TimeSpan Length => EndTime.Subtract(StartTime);

    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append(BitConverter.GetBytes(StartTime.ToBinary()));
        hashAlgorithm.Append(BitConverter.GetBytes(EndTime.ToBinary()));
        
        foreach (var exercisePair in Exercises
                     .OrderBy(pair => pair.Key.Name, StringComparer.Ordinal)
                     .ThenBy(pair => pair.Key.Unit))
        {
            exercisePair.Key.AppendHash(hashAlgorithm);
            hashAlgorithm.Append(BitConverter.GetBytes(exercisePair.Value));
        }
    }
}