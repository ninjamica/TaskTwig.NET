using System;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using TaskTwig.Core.TwigInterval;
using FixedInterval = TaskTwig.Core.TwigInterval.FixedInterval;
using MonthInterval = TaskTwig.Core.TwigInterval.MonthInterval;
using SimpleRepeatingInterval = TaskTwig.Core.TwigInterval.SimpleRepeatingInterval;

namespace TaskTwig.Dialog.Views;

public partial class TaskDialog : UserControl
{
    public TaskDialog() => InitializeComponent();

    public static readonly FuncValueConverter<int, string, string?> PluralTextConverter =
        new((value, baseText) => value is 1 or -1 ? baseText : $"{baseText}s");

    public static readonly FuncValueConverter<ITwigInterval?, bool> IsDailyIntervalConverter =
        new(interval => interval is DailyInterval);

    public static readonly FuncValueConverter<ITwigInterval?, bool> IsFixedIntervalConverter =
        new(interval => interval is FixedInterval);

    public static readonly FuncValueConverter<ITwigInterval?, bool> IsRepeatingIntervalConverter =
        new(interval => interval is RepeatingInterval);

    public static readonly FuncValueConverter<ITwigInterval?, bool> IsSimpleRepeatingIntervalConverter =
        new(interval => interval is SimpleRepeatingInterval);

    public static readonly FuncValueConverter<ITwigInterval?, bool> IsWeekOrMonthIntervalConverter =
        new(interval => interval is WeekInterval or MonthInterval);
    
    public static readonly FuncValueConverter<Type, string?> IntervalTypeNameConverter =
        new(intervalType => intervalType switch
        {
            _ when intervalType == typeof(NoDateInterval) => "No Date",
            _ when intervalType == typeof(DailyInterval) => "Daily",
            _ when intervalType == typeof(FixedInterval) => "Fixed Dates",
            _ when intervalType == typeof(SimpleRepeatingInterval) => "Simple Interval",
            _ when intervalType == typeof(WeekInterval) => "Week Based",
            _ when intervalType == typeof(MonthInterval) => "Month Based",
            _ => string.Empty
        });

    public static readonly FuncMultiValueConverter<object?, string> StartOffsetTextConverter =
        new(objects =>
        {
            if (objects[0] is not IntervalOffsetUnit unit || objects[1] is not int offset)
                return "Error: incorrect types for StartOffsetTextConverter converter!";

            if (unit == IntervalOffsetUnit.None)
                return "No Start";

            return offset switch
            {
                < 0 => "Before Reference",
                0 => "On Reference",
                > 0 => "After Reference"
            };
        });

    public static readonly FuncMultiValueConverter<object?, string> EndOffsetTextConverter =
        new(objects =>
        {
            if (objects[0] is not IntervalOffsetUnit unit || objects[1] is not int offset)
                return "Error: incorrect types for EndOffsetTextConverter converter!";

            if (unit == IntervalOffsetUnit.None)
                return "No End";

            return offset switch
            {
                < 0 => "Before Reference",
                0 => "On Reference",
                > 0 => "After Reference"
            };
        });

    public static readonly FuncValueConverter<IntervalOffsetUnit, bool> IsNotNoneUnitConverter =
        new(unit => unit != IntervalOffsetUnit.None);
}