using System.Collections.ObjectModel;
using static Plugin.Maui.MilestoneTracker.Journey.MilestoneTracker;

namespace Plugin.Maui.MilestoneTracker.Sample;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Milestone> Milestones { get; } = new()
    {
        new Milestone
        {
            Name = "Sunrise Explorer",
            Description = "Begin your journey with the first light.",
            Id = 1,
            ImageSource = "yourimg",
            CompletedImageSource = "yourimg",
            IsCompleted = true
        },
        new Milestone
        {
            Name = "Mountain Climber",
            Description = "Reach the peak of your first challenge.",
            Id = 2,
            ImageSource = "yourimg",
            CompletedImageSource = "yourimg",
            IsCompleted = false
        },
        new Milestone
        {
            Name = "Forest Guardian",
            Description = "Navigate through the lush green woods.",
            Id = 3,
            ImageSource = "yourimg",
            CompletedImageSource = "yourimg",
            IsCompleted = false
        },
        new Milestone
        {
            Name = "Starlit Voyager",
            Description = "Travel under a sky full of stars.",
            Id = 4,
            ImageSource = "yourimg",
            CompletedImageSource = "yourimg",
            IsCompleted = false
        },
        new Milestone
        {
            Name = "Champion's Cup",
            Description = "Achieve the ultimate milestone.",
            Id = 5,
            ImageSource = "yourimg",
            CompletedImageSource = "yourimg",
            IsCompleted = false
        }
    };

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        MilestoneTracker.Milestones = Milestones;
        MilestoneTracker.StartAnimation = true;
    }
}
