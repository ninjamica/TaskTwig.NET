using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Irihi.Avalonia.Shared.Contracts;
using TaskTwig.Core;
using TaskTwig.Core.TwigInterval;
using TaskTwig.ViewModels;
using FixedInterval = TaskTwig.Core.TwigInterval.FixedInterval;
using MonthInterval = TaskTwig.Core.TwigInterval.MonthInterval;
using SimpleRepeatingInterval = TaskTwig.Core.TwigInterval.SimpleRepeatingInterval;

namespace TaskTwig.Dialog.ViewModels;

public partial class TaskDialogViewModel : ViewModelBase, IDialogContext
{
    public static List<Type> IntervalTypes { get; } =
    [
        typeof(NoDateInterval),
        typeof(DailyInterval),
        typeof(FixedInterval),
        typeof(SimpleRepeatingInterval),
        typeof(WeekInterval),
        typeof(MonthInterval),
    ];
    
    [ObservableProperty]
    public partial TwTask? Task { get; set; }

    [ObservableProperty] public partial Type? SelectedInterval { get; set; }

    partial void OnTaskChanged(TwTask? value)
    {
        SelectedInterval = value?.Interval.GetType();
    }

    partial void OnSelectedIntervalChanged(Type? value)
    {
        if (Task?.Interval.GetType() != value)
        {
            var prevRefDate = (Task?.Interval as RepeatingInterval)?.ReferenceDate ?? TwigTime.Today;
            Task?.Interval = value switch
            {
                _ when value == typeof(NoDateInterval) => new NoDateInterval(),
                _ when value == typeof(DailyInterval) => new DailyInterval(),
                _ when value == typeof(FixedInterval) => new FixedInterval
                {
                    StartDate = Task?.Interval.StartDate,
                    EndDate = Task?.Interval.EndDate
                },
                _ when value == typeof(SimpleRepeatingInterval) => new SimpleRepeatingInterval
                {
                    ReferenceDate = prevRefDate
                },
                _ when value == typeof(WeekInterval) => new WeekInterval
                {
                    DayOfWeekMap = prevRefDate.DayOfWeek.ToDayOfWeekFlag(),
                    ReferenceDate = prevRefDate
                },
                _ when value == typeof(MonthInterval) => new MonthInterval
                {
                    DaysOfMonthMap = MonthInterval.DayOfMonthToMap(prevRefDate.Day),
                    ReferenceDate = prevRefDate
                },
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }

    [RelayCommand]
    public void Close()
    {
        RequestClose?.Invoke(this, false);
    }

    [RelayCommand]
    public void Delete()
    {
        RequestClose?.Invoke(this, true);
    }

    public event EventHandler<object?>? RequestClose;
}