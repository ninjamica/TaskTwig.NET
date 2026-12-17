using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO.Hashing;
using System.Text;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskTwig.Core.TwigInterval;

namespace TaskTwig.Core;

public partial class TwTask : HashableObject
{
    [WatchForHash] 
    [ObservableProperty] 
    public required partial string Name { get; set; }

    [WatchForHash]
    [ObservableProperty]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public partial string? Icon { get; set; }
    
    // TODO: listen for changes in this collection (different than changes in the property `Tags`
    [WatchForHash]
    public ObservableCollection<string> Tags { get; init; } = [];

    [WatchForHash]
    [ObservableProperty]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public partial string? Description { get; set; }

    [WatchForHash]
    [JsonIgnore]
    [ObservableProperty]
    public partial TaskCategory? Category { get; internal set; }

    [WatchForHash]
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Range(0, int.MaxValue, ErrorMessage = "Points must be a non-negative integer")]
    public partial int Points { get; set; } = 1;

    [WatchForHash] 
    [ObservableProperty] 
    public required partial ITwigInterval Interval { get; set; }

    partial void OnIntervalChanged(ITwigInterval oldValue, ITwigInterval newValue)
    {
        oldValue?.PropertyChanged -= OnPropChanged;
        newValue.PropertyChanged += OnPropChanged;

        _UpdateStatusVars();
    }

    [WatchForHash]
    [ObservableProperty]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public partial DateOnly? LastDone { get; set; }

    partial void OnLastDoneChanged(DateOnly? value) => _UpdateStatusVars();

    [WatchForHash]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ObservableCollection<SubTask> SubTasks { get; init; } = [];


    [JsonIgnore] 
    [ObservableProperty] 
    public partial bool IsDone { get; private set; }

    [JsonIgnore] 
    [ObservableProperty] 
    public partial bool IsToday { get; private set; }

    [JsonIgnore] 
    [ObservableProperty] 
    public partial bool IsOverdue { get; private set; }

    public TwTask()
    {
        Tags.CollectionChanged += (_, _) => InvalidateCachedHash(); 
        TwigTime.OnTodayChanged += (_, _) =>
        {
            Interval?.Refresh();
            _UpdateStatusVars();
        };
    }

    public void SetDone(bool done)
    {
        if (IsDone == done)
            return;

        LastDone = done ? TwigTime.Today : null;

        if (Interval is RepeatingInterval repeatingInterval)
        {
            if (done)
                repeatingInterval.CompleteInterval(LastDone!.Value);
            else
                repeatingInterval.ReverseInterval();
        }

        _UpdateStatusVars();
    }

    internal bool _IsDone(DateOnly? lastDone)
    {
        if (lastDone is null)
            return false;

        // Tasks done today should be treated as done, even if they auto-repeat and their new interval is out of range.
        // This is so tasks completed today always appear in the "done" section.
        // if (lastDone == TwigTime.Today)
        //     return true;

        // Don't need to check upper bounds, that only determines if task is overdue
        // Take advantage of how comparison with null return false, avoiding an extra check
        return !(lastDone < Interval.StartDate);
    }

    private bool _IsToday()
    {
        if (IsDone)
            return false;

        // Take advantage of how comparison with null return false, avoiding an extra check
        return !(TwigTime.Today < Interval.StartDate);
    }

    private bool _IsOverdue()
    {
        // Take advantage of how comparison with null return false, avoiding an extra check
        return !IsDone && TwigTime.Today > Interval.EndDate;
    }

    private void _UpdateStatusVars()
    {
        IsDone = _IsDone(LastDone);
        IsToday = _IsToday();
        IsOverdue = _IsOverdue();
    }

    private void OnPropChanged(object? sender, PropertyChangedEventArgs e) => _UpdateStatusVars();

    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        hashAlgorithm.Append(Encoding.UTF8.GetBytes(Name));
        if (!string.IsNullOrEmpty(Icon))
            hashAlgorithm.Append(Encoding.UTF8.GetBytes(Icon));
        foreach (var tag in Tags) 
            hashAlgorithm.Append(Encoding.UTF8.GetBytes(tag));
        if (!string.IsNullOrEmpty(Description))
            hashAlgorithm.Append(Encoding.UTF8.GetBytes(Description));
        hashAlgorithm.Append(BitConverter.GetBytes(Points));

        if (LastDone is { } lastDone)
            hashAlgorithm.Append(BitConverter.GetBytes(lastDone.DayNumber));
    }

    protected override void AppendHashableChildren(NonCryptographicHashAlgorithm mainHasher,
        NonCryptographicHashAlgorithm childHasher)
    {
        ((HashableObject)Interval).AppendHashAndChildren(mainHasher, childHasher);

        foreach (var subTask in SubTasks)
            subTask.AppendHashAndChildren(mainHasher, childHasher);
    }
}