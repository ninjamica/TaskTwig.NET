using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace TaskTwig.Core.TwigInterval;

[JsonDerivedType(typeof(NoDateInterval), typeDiscriminator: "NoDate")]
[JsonDerivedType(typeof(DailyInterval), typeDiscriminator: "Daily")]
[JsonDerivedType(typeof(FixedInterval), typeDiscriminator: "Fixed")]
[JsonDerivedType(typeof(SimpleRepeatingInterval), typeDiscriminator: "Repeating")]
[JsonDerivedType(typeof(WeekInterval), typeDiscriminator: "Week")]
[JsonDerivedType(typeof(MonthInterval), typeDiscriminator: "Month")]
public interface ITwigInterval : INotifyPropertyChanged
{
    /// <summary>
    /// The date that the interval starts on. A <c>null</c> value means the interval is always started.
    /// </summary>
    [JsonIgnore]
    DateOnly? StartDate { get; }
    
    /// <summary>
    /// The date that the interval ends on. A <c>null</c> value means the interval never ends.
    /// </summary>
    [JsonIgnore]
    DateOnly? EndDate { get; }

    /// <summary>
    /// Used to refresh the interval when external conditions change and the start/end dates need reevaluation.
    /// </summary>
    /// <remarks>
    /// Default implementation has no effect, implementing classes do not need to implement this method if they do not
    /// depend on external conditions (e.g. <see cref="TwigTime.Today"/>)
    /// </remarks>
    public void Refresh() {}
}