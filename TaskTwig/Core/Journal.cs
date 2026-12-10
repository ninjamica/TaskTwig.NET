using System;
using System.IO.Hashing;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskTwig.Core;

public partial class Journal(DateOnly date, string text = "") : HashableObject
{
    /// <summary>
    /// Represents the json scheme version for journals
    /// </summary>
    public const int JsonVersion = 1;

    [WatchForHash]
    public DateOnly Date { get; } = date;
    
    [WatchForHash]
    [ObservableProperty]
    public partial string Text { get; set; } = text;

    protected override void AppendHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        if (IsEmpty())
            return;
        
        hashAlgorithm.Append(Encoding.UTF8.GetBytes(Text));
        hashAlgorithm.Append(BitConverter.GetBytes(Date.DayNumber));
    }
    
    public bool IsEmpty()
    {
        return string.IsNullOrWhiteSpace(Text);
    }
}