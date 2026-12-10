using System;
using System.ComponentModel.DataAnnotations;
using System.IO.Hashing;
using System.Linq;
using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core.TwigInterval;

/// <summary>
/// A <see cref="RepeatingInterval"/> that occurs on certain (number) days of the month, with optional spacing
/// between months.
/// </summary>
public partial class MonthInterval : RepeatingInterval
{
    /// <summary>
    /// Converts the day of month into a map which only contains that day (for use in <see cref="DaysOfMonthMap"/>).
    /// </summary>
    /// <param name="day">The date to convert</param>
    /// <returns>Map containing only the day of month provided</returns>
    public static uint DayOfMonthToMap(int day)
    {
        return 1u << (day - 1);
    }
    /// <summary>
    /// Converts a list of days of month into a map which only contains those day (for use in
    /// <see cref="DaysOfMonthMap"/>).
    /// </summary>
    /// <param name="days">The days of month to convert</param>
    /// <returns>Map containing only the days of month provided</returns>
    public static uint DaysOfMonthToMap(params int[] days)
    {
        return days.Aggregate<int, uint>(0, (current, day) => current | DayOfMonthToMap(day));
    }
    
    /// <summary>
    /// The number of months between occurrences. For example, a value of 1 means the interval occurs every month,
    /// a value of 2 means it occurs every other month, etc.
    /// </summary>
    [WatchForHash]
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Range(1, int.MaxValue, ErrorMessage = "Must occur at least every 1 month.")]
    public partial int MonthSpacing { get; set; } = 1;

    /// <summary>
    /// Bitmap representing which days of the month the interval occurs on. The least significant 31 bits are used,
    /// where each bit represents whether the day is included (1=included), starting with the 1st of the month at the
    /// least significant bit where each following bit represents the next day of the month.
    /// </summary>
    /// <remarks>
    /// For months with less than 31 days, any day beyond that month's last day from this map counts for that month's
    /// last day. For example, April will register either the 31st or 30th as occuring on the 30th (April only has 30
    /// days).
    /// </remarks>
    [WatchForHash]
    public uint DaysOfMonthMap
    {
        get;
        set => SetProperty(ref field, value & 0x7FFF_FFFF);
    } = 0u;
    
    /// <inheritdoc />
    protected override DateOnly? NextReferenceDate(DateOnly date)
    {
        return _NextReferenceDate(date, MonthSpacing);
    }

    /// <inheritdoc />
    protected override DateOnly? PreviousReferenceDate(DateOnly date)
    {
        if (DaysOfMonthMap == 0)
            return null;
        
        DateOnly prevMonthDate = date.AddMonths(-MonthSpacing);
        int maxDaysInPrevMonth = DateTime.DaysInMonth(prevMonthDate.Year, prevMonthDate.Month);
        
        int refDay = date.Day;
        int prevDay = _FindPrevDay(refDay, maxDaysInPrevMonth);

        return prevDay < refDay
            ? new DateOnly(date.Year, date.Month, prevDay)
            : new DateOnly(prevMonthDate.Year, prevMonthDate.Month, prevDay);
    }

    /// <inheritdoc />
    protected override bool IsValidReferenceDate(DateOnly refDate)
    {
        return _IsDayInMap(refDate.Day, DateTime.DaysInMonth(refDate.Year, refDate.Month));
    }

    /// <inheritdoc />
    protected override DateOnly? NextPossibleReferenceDate(DateOnly refDate)
    {
        return _NextReferenceDate(refDate, 1);
    }

    /// <inheritdoc />
    protected override void AppendPartialHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append("MonthInterval"u8);
        hashAlgorithm.Append(BitConverter.GetBytes(MonthSpacing));
        hashAlgorithm.Append(BitConverter.GetBytes(DaysOfMonthMap));
    }

    private bool _IsDayInMap(int day, int maxDaysInNextMonth)
    {
        if (day >= maxDaysInNextMonth)
            return DaysOfMonthMap >= Math.Pow(2, maxDaysInNextMonth - 1);
        
        return (DaysOfMonthMap & (1u << (day - 1))) != 0;
    }

    private DateOnly? _NextReferenceDate(DateOnly refDate, int monthSpacing)
    {
        if (DaysOfMonthMap == 0 || monthSpacing < 1)
            return null;
        
        int maxDaysInMonth = DateTime.DaysInMonth(refDate.Year, refDate.Month);
        DateOnly nextMonthDate = refDate.AddMonths(monthSpacing);
        int maxDaysInNextMonth = DateTime.DaysInMonth(nextMonthDate.Year, nextMonthDate.Month);
        
        int refDay = refDate.Day;
        int nextDay = _FindNextDay(refDay, maxDaysInMonth, maxDaysInNextMonth);

        return nextDay > refDay
            ? new DateOnly(refDate.Year, refDate.Month, nextDay)
            : new DateOnly(nextMonthDate.Year, nextMonthDate.Month, nextDay);
    }
    
    private int _FindNextDay(int day, int maxDaysInMonth, int maxDaysInNextMonth)
    {
        if (DaysOfMonthMap == 0)
            return 0;
        
        // Mask out current and previous days
        uint maskedMap = DaysOfMonthMap & ~((1u << day) - 1u);

        return maskedMap == 0
            ? Math.Min(BitOperations.TrailingZeroCount(DaysOfMonthMap) + 1, maxDaysInNextMonth)
            : Math.Min(BitOperations.TrailingZeroCount(maskedMap) + 1, maxDaysInMonth);
    }

    private int _FindPrevDay(int day, int maxDaysInPrevMonth)
    {
        if (DaysOfMonthMap == 0)
            return 0;
        
        // Mask out current and future days
        uint maskedMap = DaysOfMonthMap & (~0u >> (33 - day));
        return Math.Min(32 - BitOperations.LeadingZeroCount(maskedMap == 0 ? DaysOfMonthMap : maskedMap), maxDaysInPrevMonth);
    }
}