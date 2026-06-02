using System.Collections.ObjectModel;
using static Plugin.Maui.MilestoneTracker.Journey.MilestoneTracker;

namespace Plugin.Maui.MilestoneTracker.Sample;

public partial class MainPage : ContentPage
{
    // Wave — Learning Journey (2 / 5 complete)
    private readonly ObservableCollection<Milestone> _waveMilestones =
    [
        new Milestone { Id = 1, Name = "Enroll",        Description = "Sign up and get started",    ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 2, Name = "Fundamentals",  Description = "Master the core concepts",   ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 3, Name = "Projects",      Description = "Build real-world apps",       ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 4, Name = "Advanced",      Description = "Deep dive into the details",  ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 5, Name = "Certify",       Description = "Earn your credential",        ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
    ];

    // ZigZag — Fitness Challenge (3 / 5 complete)
    private readonly ObservableCollection<Milestone> _zigZagMilestones =
    [
        new Milestone { Id = 1, Name = "First Run",  Description = "Lace up and go",           ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 2, Name = "Week Two",   Description = "Build the habit",           ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 3, Name = "5K Ready",   Description = "Hit your first goal",       ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 4, Name = "10K Goal",   Description = "Double the distance",       ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 5, Name = "Marathon",   Description = "Cross the finish line",     ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
    ];

    // Horizontal — Reading Goals (1 / 5 complete)
    private readonly ObservableCollection<Milestone> _horizontalMilestones =
    [
        new Milestone { Id = 1, Name = "First Book",  Description = "Start the reading habit",  ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 2, Name = "5 Books",     Description = "Build momentum",            ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 3, Name = "10 Books",    Description = "Halfway to your goal",      ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 4, Name = "25 Books",    Description = "Avid reader",               ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
        new Milestone { Id = 5, Name = "50 Books",    Description = "Literary champion",         ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
    ];

    // DiagonalWave — Career Path (4 / 5 complete)
    private readonly ObservableCollection<Milestone> _diagonalWaveMilestones =
    [
        new Milestone { Id = 1, Name = "Hired",       Description = "Ace the interview",         ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 2, Name = "Onboarded",   Description = "Survive your first week",   ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 3, Name = "90 Days",     Description = "Prove your value",           ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 4, Name = "Lead",        Description = "Own a project end-to-end",  ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = true  },
        new Milestone { Id = 5, Name = "Promoted",    Description = "Level up your career",       ImageSource = "ms_incomplete", CompletedImageSource = "ms_complete", IsCompleted = false },
    ];

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        StartAll();
    }

    private void StartAll()
    {
        WaveTracker.Milestones         = _waveMilestones;
        ZigZagTracker.Milestones       = _zigZagMilestones;
        HorizontalTracker.Milestones   = _horizontalMilestones;
        DiagonalWaveTracker.Milestones = _diagonalWaveMilestones;

        WaveTracker.StartAnimation         = true;
        ZigZagTracker.StartAnimation       = true;
        HorizontalTracker.StartAnimation   = true;
        DiagonalWaveTracker.StartAnimation = true;
    }

    private void OnReplayClicked(object sender, EventArgs e)
    {
        try{
        WaveTracker.CleanAllEvent();
        ZigZagTracker.CleanAllEvent();
        HorizontalTracker.CleanAllEvent();
        DiagonalWaveTracker.CleanAllEvent();

        StartAll();
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error during replay: {ex.Message}");
        }
    }
}
