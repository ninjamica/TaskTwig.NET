using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Semi.Avalonia.Icons;

namespace TaskTwig.Views;

public partial class MainView : UserControl
{
    public static readonly DirectProperty<MainView, ObservableCollection<ContentPage>> PagesProperty = AvaloniaProperty.RegisterDirect<MainView, ObservableCollection<ContentPage>>(
        nameof(Pages), o => o.Pages, (o, v) => o.Pages = v);

    public ObservableCollection<ContentPage> Pages
    {
        get;
        set => SetAndRaise(PagesProperty, ref field, value);
    } = [];

    public MainView() => InitializeComponent();

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        
        if (Pages.Count == 0)
        {
            Pages.Add(new ContentPage
            {
                Header = "Today", Icon = Application.Current?.FindResource(IconKeys.Calendar),
                Content = new TodayView { DataContext = DataContext }
            });
            Pages.Add(new ContentPage
            {
                Header = "Tasks", Icon = Application.Current?.FindResource(IconKeys.CheckList),
                Content = new TasksView { DataContext = DataContext }
            });
            Pages.Add(new ContentPage
            {
                Header = "Sleep", Icon = Application.Current?.FindResource(IconKeys.Alarm),
                Content = new SleepView { DataContext = DataContext }
            });
            Pages.Add(new ContentPage
            {
                Header = "Journal", Icon = Application.Current?.FindResource(IconKeys.Book),
                Content = new JournalView { DataContext = DataContext }
            });
            Pages.Add(new ContentPage
            {
                Header = "Notes", Icon = Application.Current?.FindResource(IconKeys.Edit2),
                Content = new NotesView { DataContext = DataContext }
            });
            Pages.Add(new ContentPage
            {
                Header = "Settings", Icon = Application.Current?.FindResource(IconKeys.Setting),
                Content = new SettingsView { DataContext = DataContext }
            });
        }

        DrawerListBox.SelectedIndex = 0;
    }

    private void SelectedPageChanged(object? sender, SelectionChangedEventArgs e)
    {
        MainSplitView.IsPaneOpen = false;
    }

    private void DrawerSwipeGesture(object? sender, SwipeGestureEventArgs e)
    {
        switch (e.SwipeDirection)
        {
            case SwipeDirection.Left:
                MainSplitView.IsPaneOpen = false;
                break;
            
            case SwipeDirection.Right:
                MainSplitView.IsPaneOpen = true;
                break;
        }
    }
}