using System;
using System.ComponentModel;
using System.IO.Hashing;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core.TwigInterval;

/// <summary>
/// Determines the repeating behavior of a <see cref="RepeatingInterval"/>, specifically how
/// <see cref="RepeatingInterval.ReferenceDate">ReferenceDate</see> is calculated after interval completion.
/// Unlike the other values, <see cref="AutoSkipMissed"/> will cause the reference date to be updated outside just
/// interval completion.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<IntervalRepeatType>))]
public enum IntervalRepeatType
{
    [JsonStringEnumMemberName("none")]
    None,
    
    [JsonStringEnumMemberName("fromCompletion")]
    StartFromCompletion,
    
    [JsonStringEnumMemberName("skipCompletion")]
    SkipMissedOnCompletion,
    
    [JsonStringEnumMemberName("auto")]
    AutoSkipMissed
}

/// <summary>
/// Enum representing the unit used when calculating interval start/stop offsets from the
/// <see cref="RepeatingInterval.ReferenceDate">ReferenceDate</see>.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum IntervalOffsetUnit
{
    None,
    Day,
    Week,
    Month
}

/// <summary>
/// Represents a repeating interval, where each iteration of the interval has a <see cref="ReferenceDate"/>, which is
/// used to calculate <see cref="StartDate"/> and <see cref="EndDate"/>. It must be extended to implement a specific
/// kind of interval by overriding <see cref="NextReferenceDate"/> and <see cref="PreviousReferenceDate"/>, which are
/// used to calculate the new reference date once an interval is completed and should be iterated.
/// </summary>
public abstract partial class RepeatingInterval : HashableObject, ITwigInterval
{
    /// <summary>
    /// A reference date for the current interval iteration, used to calculate <see cref="StartDate"/> and 
    /// <see cref="EndDate"/>. On interval iteration, this value is updated accordingly. The value can also be manually 
    /// overriden, and if the provided value is not a valid reference date (based on 
    /// <see cref="IsValidReferenceDate"/>), then it is updated to the next valid reference date automatically. A 
    /// <c>null</c> value represents an invalid date, meaning that the interval is invalid.
    /// </summary>
    [WatchForHash]
    public DateOnly? ReferenceDate
    {
        get;
        set
        {
            var refDate = value is not null && !IsValidReferenceDate(value.Value)
                ? NextPossibleReferenceDate(value.Value)
                : value;
            
            SetProperty(ref field, refDate);
        }
    } = TwigTime.Today;

    /// <summary>
    /// The number of <see cref="IntervalOffsetUnit"/>'s that is added to <see cref="ReferenceDate"/> to 
    /// calculate <see cref="StartDate"/>. The unit is controlled with <see cref="StartDateOffsetUnit"/>, and is 
    /// ignored when the unit is <see cref="IntervalOffsetUnit.None">None</see>, setting <see cref="StartDate"/> to 
    /// <c>null</c>.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial int StartDateOffset { get; set; } = 0;

    /// <summary>
    /// The unit to use when calculating <see cref="StartDate"/>, multiplied by <see cref="StartDateOffset"/> before
    /// adding to <see cref="ReferenceDate"/>.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial IntervalOffsetUnit StartDateOffsetUnit { get; set; } = IntervalOffsetUnit.Day;

    /// <summary>
    /// The number of <see cref="IntervalOffsetUnit"/>'s that is added to <see cref="ReferenceDate"/> to calculate
    /// <see cref="EndDate"/>. The unit is controlled with <see cref="EndDateOffsetUnit"/>, and is ignored when the
    /// unit is <see cref="IntervalOffsetUnit.None">None</see>, setting <see cref="EndDate"/> to <c>null</c>.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial int EndDateOffset { get; set; } = 0;
    
    /// <summary>
    /// The unit to use when calculating <see cref="EndDate"/>, multiplied by <see cref="EndDateOffset"/> before adding
    /// to <see cref="ReferenceDate"/>.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial IntervalOffsetUnit EndDateOffsetUnit { get; set; } = IntervalOffsetUnit.Day;

    /// <summary>
    /// <para>Determines whether <see cref="StartDate"/> should automatically repeat based on
    /// <see cref="TwigTime.Today"/>, skipping uncompleted intervals which have fully elapsed (i.e. when
    /// <see cref="TwigTime.Today"/> is after <see cref="EndDate"/>), or restart from the date of completion.</para>
    ///
    /// <para><see cref="IntervalRepeatType.None">None</see> means that no repeating/skipping happens, and
    /// the next iteration's <see cref="ReferenceDate"/> will always be the direct next reference date.</para>
    ///
    /// <para><see cref="IntervalRepeatType.StartFromCompletion">StartFromCompletion</see> means that on completion
    /// <see cref="ReferenceDate"/> will be updated to the next reference date after the date of completion.</para>
    ///
    /// <para><see cref="IntervalRepeatType.SkipMissedOnCompletion">SkipMissedOnCompletion</see> means that any past/missed
    /// intervals are skipped over when calculating the next iteration on completion (such that <see cref="EndDate"/> is
    /// always either after/on <see cref="TwigTime.Today"/>, or <c>null</c>).</para>
    ///
    /// <para><see cref="IntervalRepeatType.AutoSkipMissed">AutoSkipMissed</see> means that <see cref="ReferenceDate"/> is
    /// automatically updated to skip past intervals (same behavior as
    /// <see cref="IntervalRepeatType.SkipMissedOnCompletion">SkipMissedOnCompletion</see>, just applied dynamically instead
    /// of only at iteration/completion).</para>
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    public partial IntervalRepeatType RepeatPattern { get; set; } = IntervalRepeatType.None;
    
    
    /// <inheritdoc/>
    [JsonIgnore]
    [ObservableProperty]
    public partial DateOnly? StartDate { get; private set; }

    /// <inheritdoc/>
    [JsonIgnore]
    [ObservableProperty]
    public partial DateOnly? EndDate { get; private set; }


    /// <summary>
    /// Completes the current interval, incrementing to the next interval (possibly skipping missed intervals 
    /// depending on <see cref="RepeatPattern"/>). Must provide a completion date to handle 
    /// <see cref="IntervalRepeatType.StartFromCompletion">StartFromCompletion</see>. If <see cref="RepeatPattern"/> is 
    /// <see cref="IntervalRepeatType.AutoSkipMissed">AutoSkipMissed</see>, this method has no effect (as the interval 
    /// is updated automatically).
    /// </summary>
    /// <param name="completionDate">Date the interval was completed</param>
    public void CompleteInterval(DateOnly completionDate)
    {
        if (RepeatPattern == IntervalRepeatType.AutoSkipMissed)
            return;

        var repeatFromDate = RepeatPattern == IntervalRepeatType.StartFromCompletion ? completionDate : ReferenceDate;
        
        if (repeatFromDate is not { } date)
            return;

        var nextDate = NextReferenceDate(date);
        ReferenceDate = RepeatPattern switch
        {
            IntervalRepeatType.None or IntervalRepeatType.StartFromCompletion => nextDate,
            IntervalRepeatType.SkipMissedOnCompletion => _SkipMissedIntervals(nextDate),
            _ => throw new InvalidOperationException($"Invalid value for AutoRepeat: {RepeatPattern}")
        };
    }

    /// <summary>
    /// Backs up the interval by 1 period, effectively un-doing a call to <see cref="CompleteInterval"/>. The interval 
    /// has no memory of previous reference dates, so if <see cref="RepeatPattern"/> is 
    /// <see cref="IntervalRepeatType.StartFromCompletion">StartFromCompletion</see>, the interval will be backed up 
    /// from the current <see cref="ReferenceDate"/>. This method has no effect if <see cref="RepeatPattern"/> is 
    /// <see cref="IntervalRepeatType.AutoSkipMissed">AutoSkipMissed</see>, as the interval is updated automatically in 
    /// that case.
    /// </summary>
    public void ReverseInterval()
    {
        if (RepeatPattern == IntervalRepeatType.AutoSkipMissed || ReferenceDate is null) 
            return;

        ReferenceDate = PreviousReferenceDate(ReferenceDate.Value);
    }
    
    /// <summary>
    /// Forces a recalculation of <see cref="ReferenceDate"/>, <see cref="StartDate"/>, and <see cref="EndDate"/>.
    /// This method is called automatically when any property of this or a derived class is changed, however the
    /// method should be called externally when an external value changes (e.g. <see cref="TwigTime.Today"/>).
    /// </summary>
    public void RecalcOccurrences()
    {
        if (RepeatPattern == IntervalRepeatType.AutoSkipMissed)
            ReferenceDate = _CalcAutoRepeatRefDate(ReferenceDate);

        _UpdateStartEndDates();
    }

    /// <summary>
    /// Calculates the next reference date after the provided date.
    /// </summary>
    /// <param name="date">The date after which to find the next reference date.</param>
    /// <returns>The next reference date.</returns>
    /// <remarks>
    /// This method should be overridden by deriving classes. <paramref name="date"/> may be a previous reference date,
    /// a previous start or end date, or an unrelated date. Return <c>null</c> if a future valid reference date cannot
    /// be determined.
    /// </remarks>
    protected abstract DateOnly? NextReferenceDate(DateOnly date);
    
    /// <summary>
    /// Calculates the previous reference date before the provided date.
    /// </summary>
    /// <param name="date">The date from which to find previous reference date before.</param>
    /// <returns>The previous reference date.</returns>
    /// <remarks>
    /// This method should be overridden by deriving classes. <paramref name="date"/> may be a previous reference date,
    /// a previous start or end date, or an unrelated date. Return <c>null</c> if a previous valid reference date
    /// cannot be determined.
    /// </remarks>
    protected abstract DateOnly? PreviousReferenceDate(DateOnly date);
    
    /// <summary>
    /// Should be overridden by deriving classes to hash the properties unique to that derived class.
    /// See <see cref="HashableObject"/>.
    /// </summary>
    /// <param name="hashAlgorithm">The hashing algorithm to hash properties with.</param>
    protected abstract void AppendPartialHash(NonCryptographicHashAlgorithm hashAlgorithm);
    
    
    /// <summary>
    /// Determines whether the passed date is a valid possible reference date for the derived interval, given the
    /// interval's current configuration.
    /// </summary>
    /// <param name="refDate">The reference date to check.</param>
    /// <returns>Whether the date is a valid reference date for this interval</returns>
    /// <remarks>
    /// By default, this method always returns <c>true</c>, however it may be overriden by deriving classes to disallow
    /// certain dates (e.g. if the reference date can only be on certain days of the week or month).
    /// </remarks>
    protected virtual bool IsValidReferenceDate(DateOnly refDate) => true;

    /// <summary>
    /// Used to determine <see cref="ReferenceDate"/> when it is set to a value where <see cref="IsValidReferenceDate"/>
    /// returns <c>false</c> (meaning the proposed reference date is invalid for the interval in its current
    /// configuration). By default, this delegates to <see cref="NextReferenceDate"/>, but should be overwritten by
    /// deriving classes.
    /// </summary>
    /// <param name="date">Invalid reference date to find next valid reference date after.</param>
    /// <returns>Next valid reference date after <paramref name="date"/>, or <c>null</c> if there isn't one.</returns>
    protected virtual DateOnly? NextPossibleReferenceDate(DateOnly date)
    {
        return NextReferenceDate(date);
    }
    
    
    /// <inheritdoc/>
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName is nameof(ReferenceDate) or nameof(StartDateOffset) or nameof(StartDateOffsetUnit)
            or nameof(EndDateOffset) or nameof(EndDateOffsetUnit))
        {
            _UpdateStartEndDates();
        }
        else if (e.PropertyName is not (nameof(StartDate) or nameof(EndDate)))
        {
            RecalcOccurrences();
        }
    }
    
    /// <inheritdoc/>
    protected sealed override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        AppendPartialHash(hashAlgorithm);
        
        hashAlgorithm.Append(BitConverter.GetBytes(ReferenceDate?.DayNumber ?? 0));
        hashAlgorithm.Append(BitConverter.GetBytes((int)RepeatPattern));
        hashAlgorithm.Append(BitConverter.GetBytes(StartDateOffset));
        hashAlgorithm.Append(BitConverter.GetBytes((int)StartDateOffsetUnit));
        hashAlgorithm.Append(BitConverter.GetBytes(EndDateOffset));
        hashAlgorithm.Append(BitConverter.GetBytes((int)EndDateOffsetUnit));
    }

    private void _UpdateStartEndDates()
    {
        StartDate = ReferenceDate.HasValue ? _ConvertReferenceToStartDate(ReferenceDate.Value) : null;
        EndDate = ReferenceDate.HasValue ? _ConvertReferenceToEndDate(ReferenceDate.Value) : null;
    }
    
    // Converts a reference date (assumed valid) into a starting date for the interval.
    private DateOnly? _ConvertReferenceToStartDate(DateOnly refDate)
    {
        return StartDateOffsetUnit switch
        {
            IntervalOffsetUnit.None => null,
            IntervalOffsetUnit.Day => refDate.AddDays(StartDateOffset),
            IntervalOffsetUnit.Week => refDate.AddDays(StartDateOffset * 7),
            IntervalOffsetUnit.Month => refDate.AddMonths(StartDateOffset),
            _ => throw new InvalidOperationException($"Invalid value for StartDateOffsetUnit: {StartDateOffsetUnit}")
        };
    }
    
    // Converts a reference date (assumed valid) into an ending date for the interval.
    private DateOnly? _ConvertReferenceToEndDate(DateOnly refDate)
    {
        return EndDateOffsetUnit switch
        {
            IntervalOffsetUnit.None => null,
            IntervalOffsetUnit.Day => refDate.AddDays(EndDateOffset),
            IntervalOffsetUnit.Week => refDate.AddDays(EndDateOffset * 7),
            IntervalOffsetUnit.Month => refDate.AddMonths(EndDateOffset),
            _ => throw new InvalidOperationException($"Invalid value for EndDateOffsetUnit: {EndDateOffsetUnit}")
        };
    }


    // Skips any missed intervals (if there are any), only moving forwards (if at all), not backwards, returns the
    // new interval's reference date
    private DateOnly? _SkipMissedIntervals(DateOnly? refDate)
    {
        if (refDate is null)
            return null;
        
        var today = TwigTime.Today;
        var startDate = _ConvertReferenceToStartDate(refDate.Value);
        var endDate = _ConvertReferenceToEndDate(refDate.Value);

        if (endDate is null && startDate is not null)
        {
            // Only start date, find first interval where start date is after today, then take previous reference date
            var nextRefDate = NextReferenceDate(refDate.Value);
            while (nextRefDate is not null && today >= _ConvertReferenceToStartDate(nextRefDate.Value))
            {
                refDate = nextRefDate;
                nextRefDate = NextReferenceDate(nextRefDate.Value);
            }
        }
        else if (today > endDate)
        {
            // Has end date before today, find first interval where end date is on or after today
            do
            {
                refDate = NextReferenceDate(refDate.Value);
            } while (refDate is not null && today > _ConvertReferenceToEndDate(refDate.Value));
        }

        return refDate;
    }
    
    // Calculates the "nearest" interval, given a valid reference date to work off of.
    // TODO: null cases only move in one direction, they should be able to move in either
    private DateOnly? _CalcAutoRepeatRefDate(DateOnly? refDate)
    {
        if (refDate is null)
            return null;
        
        var today = TwigTime.Today;
        var startDate = _ConvertReferenceToStartDate(refDate.Value);
        var endDate = _ConvertReferenceToEndDate(refDate.Value);
    
        if (endDate is null && startDate is not null)
        {
            // Only start date, find first interval where start date is after today, then take previous reference date
            var nextRefDate = NextReferenceDate(refDate.Value);
            while (nextRefDate is not null && today >= _ConvertReferenceToStartDate(nextRefDate.Value))
            {
                refDate = nextRefDate;
                nextRefDate = NextReferenceDate(nextRefDate.Value);
            }
        }
        else if (startDate is null && endDate is not null)
        {
            // Only end date, find first interval where end date is before today, then take next reference date
            var prevRefDate = PreviousReferenceDate(refDate.Value);
            while (prevRefDate is not null && today <= _ConvertReferenceToEndDate(prevRefDate.Value))
            {
                refDate = prevRefDate;
                prevRefDate = PreviousReferenceDate(prevRefDate.Value);
            }
        }
        else if (today > endDate)
        {
            // Has end date before today, find first interval where end date is on or after today
            do
            {
                refDate = NextReferenceDate(refDate.Value);
            } while (refDate is not null && today > _ConvertReferenceToEndDate(refDate.Value));
        }
        // TODO: creates infinite loop when task starts & ends after today, and doesn't occur on today (i.e. a weekday
        //  task when today is a weekend). Likely need to rethink the how this method works entirely.
        // else if (today < startDate)
        // {
        //     // Has start date after today, find first interval where start date is on or before today
        //     do
        //     {
        //         refDate = PreviousReferenceDate(refDate.Value);
        //     } while (refDate is not null && today < _ConvertReferenceToStartDate(refDate.Value));
        // }
    
        return refDate;
    }
}
