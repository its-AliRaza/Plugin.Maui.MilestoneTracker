using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;

namespace Plugin.Maui.MilestoneTracker.Journey;

public partial class MilestoneTracker : AbsoluteLayout
{
    #region Private Fields

    private readonly List<(float x, float y)> _pathPoints = new();
    private readonly Stopwatch _pathAnimationTimer = new();
    private readonly Dictionary<Milestone, Image> _milestoneImageMap = new();
    private readonly Dictionary<Milestone, Border> _milestoneLabelMap = new();
    private float _animationProgress = 0f;
    private bool _isAnimationComplete = false;
    private Milestone? _activeMilestone;

    private SKPath _cachedPath;
    private float _lastAnimationProgress = -1;
    private Border _progressIndicator;
    private (int width, int height) _iosCanvasSize;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the MilestoneTracker control.
    /// </summary>
    public MilestoneTracker()
    {
        InitializeComponent();
    }

    #endregion

    #region Bindable Properties

    /// <summary>
    /// Defines the type of path to draw for the milestone journey.
    /// </summary>
    public static readonly BindableProperty PathTypeProperty = BindableProperty.Create(
        propertyName: nameof(PathType),
        returnType: typeof(MilestonePathType),
        declaringType: typeof(MilestoneTracker),
        defaultValue: MilestonePathType.Wave);

    public MilestonePathType PathType
    {
        get => (MilestonePathType)GetValue(PathTypeProperty);
        set => SetValue(PathTypeProperty, value);
    }



    /// <summary>
    /// Bindable property to trigger the path animation.
    /// Set to true to start the animation, automatically resets to false after starting.
    /// </summary>
    public static readonly BindableProperty StartAnimationProperty = BindableProperty.Create(
        nameof(StartAnimation),
        typeof(bool),
        typeof(MilestoneTracker),
        false,
        propertyChanged: OnStartAnimationChanged);

    public bool StartAnimation
    {
        get => (bool)GetValue(StartAnimationProperty);
        set => SetValue(StartAnimationProperty, value);
    }

    /// <summary>
    /// Collection of milestones to display along the animated path.
    /// </summary>
    public static readonly BindableProperty MilestonesProperty = BindableProperty.Create(
        propertyName: nameof(Milestones),
        returnType: typeof(ObservableCollection<Milestone>),
        defaultValue: new ObservableCollection<Milestone>(),
        declaringType: typeof(MilestoneTracker));

    public ObservableCollection<Milestone> Milestones
    {
        get => (ObservableCollection<Milestone>)GetValue(MilestonesProperty);
        set => SetValue(MilestonesProperty, value);
    }

    /// <summary>
    /// Controls the speed of the path animation.
    /// </summary>
    public static readonly BindableProperty AnimationSpeedProperty = BindableProperty.Create(
        propertyName: nameof(AnimationSpeed),
        returnType: typeof(AnimatedDuration),
        declaringType: typeof(MilestoneTracker),
        defaultValue: AnimatedDuration.Normal);

    public AnimatedDuration AnimationSpeed
    {
        get => (AnimatedDuration)GetValue(AnimationSpeedProperty);
        set => SetValue(AnimationSpeedProperty, value);
    }

    /// <summary>
    /// Defines the color of the animated path.
    /// </summary>
    public static readonly BindableProperty PathColorProperty = BindableProperty.Create(
        propertyName: nameof(PathColor),
        returnType: typeof(Color),
        declaringType: typeof(MilestoneTracker),
        defaultValue: Color.FromArgb("#3498db"));

    public Color PathColor
    {
        get => (Color)GetValue(PathColorProperty);
        set => SetValue(PathColorProperty, value);
    }

    /// <summary>
    /// Show between the completed and coming milstone.
    /// </summary>
    public static readonly BindableProperty IndicatorImageProperty = BindableProperty.Create(
        propertyName: nameof(IndicatorImage),
        returnType: typeof(string),
        declaringType: typeof(MilestoneTracker),
        defaultValue: "");

    public string IndicatorImage
    {
        get => (string)GetValue(IndicatorImageProperty);
        set => SetValue(IndicatorImageProperty, value);
    }

    /// <summary>
    /// Size (width and height) of the progress indicator image in device-independent pixels.
    /// </summary>
    public static readonly BindableProperty IndicatorImageSizeProperty = BindableProperty.Create(
        propertyName: nameof(IndicatorImageSize),
        returnType: typeof(double),
        declaringType: typeof(MilestoneTracker),
        defaultValue: 28.0);

    public double IndicatorImageSize
    {
        get => (double)GetValue(IndicatorImageSizeProperty);
        set => SetValue(IndicatorImageSizeProperty, value);
    }

    /// <summary>
    /// When false, the milestone label bubble shows only the name and hides the description line.
    /// </summary>
    public static readonly BindableProperty ShowMilestoneDescriptionProperty = BindableProperty.Create(
        nameof(ShowMilestoneDescription),
        typeof(bool),
        typeof(MilestoneTracker),
        defaultValue: true);

    public bool ShowMilestoneDescription
    {
        get => (bool)GetValue(ShowMilestoneDescriptionProperty);
        set => SetValue(ShowMilestoneDescriptionProperty, value);
    }

    /// <summary>
    /// Gradient start color for the milestone label bubble background.
    /// </summary>
    public static readonly BindableProperty MilestoneLabelStartColorProperty = BindableProperty.Create(
        nameof(MilestoneLabelStartColor),
        typeof(Color),
        typeof(MilestoneTracker),
        defaultValue: Color.FromArgb("#D91A2980"));

    public Color MilestoneLabelStartColor
    {
        get => (Color)GetValue(MilestoneLabelStartColorProperty);
        set => SetValue(MilestoneLabelStartColorProperty, value);
    }

    /// <summary>
    /// Gradient end color for the milestone label bubble background.
    /// </summary>
    public static readonly BindableProperty MilestoneLabelEndColorProperty = BindableProperty.Create(
        nameof(MilestoneLabelEndColor),
        typeof(Color),
        typeof(MilestoneTracker),
        defaultValue: Color.FromArgb("#D926D0CE"));

    public Color MilestoneLabelEndColor
    {
        get => (Color)GetValue(MilestoneLabelEndColorProperty);
        set => SetValue(MilestoneLabelEndColorProperty, value);
    }

    /// <summary>
    /// Color of the milestone name text inside the label bubble.
    /// </summary>
    public static readonly BindableProperty MilestoneLabelTextColorProperty = BindableProperty.Create(
        nameof(MilestoneLabelTextColor),
        typeof(Color),
        typeof(MilestoneTracker),
        defaultValue: Colors.White);

    public Color MilestoneLabelTextColor
    {
        get => (Color)GetValue(MilestoneLabelTextColorProperty);
        set => SetValue(MilestoneLabelTextColorProperty, value);
    }

    /// <summary>
    /// Color of the description text inside the milestone label bubble.
    /// </summary>
    public static readonly BindableProperty MilestoneLabelDescriptionColorProperty = BindableProperty.Create(
        nameof(MilestoneLabelDescriptionColor),
        typeof(Color),
        typeof(MilestoneTracker),
        defaultValue: Color.FromArgb("#CCE8FF"));

    public Color MilestoneLabelDescriptionColor
    {
        get => (Color)GetValue(MilestoneLabelDescriptionColorProperty);
        set => SetValue(MilestoneLabelDescriptionColorProperty, value);
    }

    #endregion

    #region Private Methods

    private void InitializeMilestones()
    {
        _pathAnimationTimer.Reset();
        _isAnimationComplete = false;
        _animationProgress = 0;
        RoadCanvas.InvalidateSurface();
    }

    private static void OnStartAnimationChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not MilestoneTracker view) return;
        if (newValue is not bool shouldStart || !shouldStart) return;
        if (oldValue is not bool wasStarted || wasStarted) return;

        view.InitializeMilestones();
        view.StartAnimation = false; // Reset for future triggers
    }

    private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
    {
        var canvas = e.Surface.Canvas;
        canvas.Clear();

        int width = e.Info.Width;
        int height = e.Info.Height;

#if IOS || MACCATALYST
        DrawPathOnIOS(canvas, width, height);
#elif ANDROID || WINDOWS
        UpdateAnimationProgress();
        DrawAnimatedPath(canvas, width, height);
        HandleAnimationCompletion(sender, width, height);
#endif
    }

    private void UpdateAnimationProgress()
    {
        if (_isAnimationComplete) return;

        if (!_pathAnimationTimer.IsRunning)
            _pathAnimationTimer.Start();

        float elapsed = _pathAnimationTimer.ElapsedMilliseconds;
        _animationProgress = Math.Min(elapsed / GetAnimationDurationMs(), 1f);
    }

    private void DrawAnimatedPath(SKCanvas canvas, int width, int height)
    {
        // Only recalculate path if animation progress changed
        if (_lastAnimationProgress != _animationProgress)
        {
            _cachedPath?.Dispose();
            _cachedPath = new SKPath();
            _pathPoints.Clear();

            using var pathPaint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 6,
                Color = PathColor.ToSKColor(),
                IsAntialias = true,
                StrokeCap = SKStrokeCap.Round
            };

            switch (PathType)
            {
                case MilestonePathType.Horizontal:
                    _cachedPath.MoveTo(0, height / 2f);
                    for (float x = 0; x <= width * _animationProgress; x += 10)
                    {
                        _cachedPath.LineTo(x, height / 2f);
                        _pathPoints.Add((x, height / 2f));
                    }
                    break;
                case MilestonePathType.Wave:
                    _cachedPath.MoveTo(0, height / 2f);
                    for (float x = 0; x <= width * _animationProgress; x += 10)
                    {
                        float y = (float)(height / 2 + Math.Sin(x * 0.01) * 50);
                        _cachedPath.LineTo(x, y);
                        _pathPoints.Add((x, y));
                    }
                    break;
                case MilestonePathType.Diagonal:
                    _cachedPath.MoveTo(0, height);
                    for (float t = 0; t <= _animationProgress; t += 0.01f)
                    {
                        float x = width * t;
                        float y = height - (height * t);
                        _cachedPath.LineTo(x, y);
                        _pathPoints.Add((x, y));
                    }
                    break;
                case MilestonePathType.DiagonalWave:
                    // Start position adjusted to extend before first milestone
                    _cachedPath.MoveTo(-width * 0.05f, height * 0.9f);
                    float waveAmplitude = height * 0.1f;
                    float waveFrequency = 3.5f;

                    // Adjust padding to allow for path extension
                    float Dpadding = 0.05f; // 5% padding on each end
                    float effectiveWidth = width * (1 + 2 * Dpadding); // Extended width

                    for (float t = 0; t <= _animationProgress; t += 0.01f)
                    {
                        // Adjust x to include extended path
                        float x = -width * Dpadding + (effectiveWidth * t);

                        // Calculate base diagonal line with adjusted start/end points
                        float baseY = height * 0.9f - (height * 0.8f * t);

                        // Add wave pattern
                        float wave = waveAmplitude * (float)Math.Sin(t * Math.PI * 2 * waveFrequency);
                        float amplitudeFactor = (float)(Math.Sin(t * Math.PI));
                        wave *= amplitudeFactor;

                        float y = Math.Max(height * 0.1f, Math.Min(height * 0.9f, baseY + wave));

                        // Only add points within the visible canvas area
                        if (x >= -width * 0.05f && x <= width * 1.05f)
                        {
                            _cachedPath.LineTo(x, y);
                            _pathPoints.Add((x, y));
                        }
                    }

                    // Ensure the path extends beyond the last milestone
                    if (_animationProgress >= 1f)
                    {
                        _cachedPath.LineTo(width * 1.05f, height * 0.1f);
                        _pathPoints.Add((width * 1.05f, height * 0.1f));
                    }
                    break;
                case MilestonePathType.ZigZag:
                    _cachedPath.MoveTo(0, height / 2f);
                    float zAmplitude = 40f;
                    float period = 60f;
                    for (float x = 0; x <= width * _animationProgress; x += 10)
                    {
                        float y = (float)(height / 2 + zAmplitude * Math.Sign(Math.Sin(x / period)));
                        _cachedPath.LineTo(x, y);
                        _pathPoints.Add((x, y));
                    }
                    break;
            }

            _lastAnimationProgress = _animationProgress;
        }

        // Always draw the cached path
        using var paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 6,
            Color = PathColor.ToSKColor(),
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        canvas.DrawPath(_cachedPath, paint);
    }

    private void DrawPathOnIOS(SKCanvas canvas, int width, int height)
    {
        if (_cachedPath != null && _iosCanvasSize == (width, height))
        {
            using var fastPaint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 6,
                Color = PathColor.ToSKColor(),
                IsAntialias = true,
                StrokeCap = SKStrokeCap.Round
            };
            canvas.DrawPath(_cachedPath, fastPaint);
            if (_milestoneImageMap.Count == 0)
                MainThread.BeginInvokeOnMainThread(() => _ = PlaceMilestoneImages(width, height));
            return;
        }

        _cachedPath?.Dispose();
        _cachedPath = new SKPath();
        _pathPoints.Clear();
        _iosCanvasSize = (width, height);

        using var pathPaint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 6,
            Color = PathColor.ToSKColor(),
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        switch (PathType)
        {
            case MilestonePathType.Horizontal:
                _cachedPath.MoveTo(0, height / 2f);
                for (float x = 0; x <= width; x += 10)
                {
                    _cachedPath.LineTo(x, height / 2f);
                    _pathPoints.Add((x, height / 2f));
                }
                break;

            case MilestonePathType.Wave:
                _cachedPath.MoveTo(0, height / 2f);
                for (float x = 0; x <= width; x += 10)
                {
                    float y = (float)(height / 2 + Math.Sin(x * 0.01) * 50);
                    _cachedPath.LineTo(x, y);
                    _pathPoints.Add((x, y));
                }
                break;

            case MilestonePathType.Diagonal:
                _cachedPath.MoveTo(0, height);
                for (float t = 0; t <= 1f; t += 0.01f)
                {
                    float x = width * t;
                    float y = height - (height * t);
                    _cachedPath.LineTo(x, y);
                    _pathPoints.Add((x, y));
                }
                break;

            case MilestonePathType.DiagonalWave:
                _cachedPath.MoveTo(-width * 0.05f, height * 0.9f);
                float waveAmplitude = height * 0.1f;
                float waveFrequency = 3.5f;
                float Dpadding = 0.05f;
                float effectiveWidth = width * (1 + 2 * Dpadding);

                for (float t = 0; t <= 1f; t += 0.01f)
                {
                    float x = -width * Dpadding + (effectiveWidth * t);
                    float baseY = height * 0.9f - (height * 0.8f * t);

                    float wave = waveAmplitude * (float)Math.Sin(t * Math.PI * 2 * waveFrequency);
                    wave *= (float)(Math.Sin(t * Math.PI));

                    float y = Math.Max(height * 0.1f, Math.Min(height * 0.9f, baseY + wave));

                    if (x >= -width * 0.05f && x <= width * 1.05f)
                    {
                        _cachedPath.LineTo(x, y);
                        _pathPoints.Add((x, y));
                    }
                }

                _cachedPath.LineTo(width * 1.05f, height * 0.1f);
                _pathPoints.Add((width * 1.05f, height * 0.1f));
                break;

            case MilestonePathType.ZigZag:
                _cachedPath.MoveTo(0, height / 2f);
                float zAmplitude = 40f;
                float period = 60f;
                for (float x = 0; x <= width; x += 10)
                {
                    float y = (float)(height / 2 + zAmplitude * Math.Sign(Math.Sin(x / period)));
                    _cachedPath.LineTo(x, y);
                    _pathPoints.Add((x, y));
                }
                break;
        }

        // Always draw the cached path
        using var paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 6,
            Color = PathColor.ToSKColor(),
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        canvas.DrawPath(_cachedPath, paint);
        if (_milestoneImageMap.Count == 0)
            PlaceMilestoneImages(width, height);
    }
    private void HandleAnimationCompletion(object sender, int width, int height)
    {
        if (_isAnimationComplete) return;

        if (_animationProgress < 1f)
        {
            ((SKCanvasView)sender).InvalidateSurface();
        }
        else
        {
            _isAnimationComplete = true;
            _pathAnimationTimer.Stop();
            _pathAnimationTimer.Reset();

            if (_milestoneImageMap.Count == 0)
                MainThread.BeginInvokeOnMainThread(() => _ = PlaceMilestoneImages(width, height));
        }
    }

    private async Task PlaceMilestoneImages(int canvasWidth, int canvasHeight)
    {
        try
        {
            UnsubscribeAllMilestoneEvents();

            if (canvasWidth <= 0 || canvasHeight <= 0) return;
            if (Milestones == null || Milestones.Count == 0) return;

            float density = (float)DeviceDisplay.MainDisplayInfo.Density;
            if (density <= 0) density = 1f;

            float pixelPadding = 25f * density;
            float drawableWidth = Math.Max(0, canvasWidth - 2 * pixelPadding);
            int lastCompletedIndex = GetLastCompletedMilestoneIndex();
            int count = Milestones.Count;

            // Phase 1: place all images in a tight synchronous loop — no delays
            for (int i = 0; i < count; i++)
            {
                try
                {
                    PlaceMilestoneImage(i, lastCompletedIndex, pixelPadding, drawableWidth, density, canvasWidth, canvasHeight);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error placing milestone {i}: {ex.Message}");
                }
            }

            // Phase 2: give the layout engine time to attach handlers, then stagger icons in.
            // Stagger is spread evenly across 200ms so the cascade looks uniform whether
            // there are 5 milestones or 100 — total cascade is always ~200ms.
            await Task.Delay(80);

            var images = _milestoneImageMap.Values.ToList();
            int imageCount = images.Count;
            double msPerItem = imageCount > 1 ? Math.Min(40.0, 200.0 / imageCount) : 0;

            var animTasks = new List<Task>(imageCount + 2);
            for (int i = 0; i < imageCount; i++)
                animTasks.Add(AnimateIn(images[i], (int)(msPerItem * i)));

            if (_progressIndicator != null)
            {
                animTasks.Add(AnimateIn(_progressIndicator, 0));
                StartProgressIndicatorAnimation(_progressIndicator);
            }

            try { await Task.WhenAll(animTasks); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Animation error: {ex.Message}"); }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Critical error in PlaceMilestoneImages: {ex.Message}");
        }
    }

    private int GetLastCompletedMilestoneIndex()
    {
        for (int i = Milestones.Count - 1; i >= 0; i--)
        {
            if (Milestones[i]?.IsCompleted == true)
            {
                return i;
            }
        }
        return -1;
    }

    private void PlaceMilestoneImage(
        int index,
        int lastCompletedIndex,
        float pixelPadding,
        float drawableWidth,
        float density,
        int canvasWidth,
        int canvasHeight)
    {
        var milestone = Milestones[index];
        if (milestone == null) return;

        float progress = Milestones.Count > 1 ? (float)index / (Milestones.Count - 1) : 0.5f;
        float x = pixelPadding + drawableWidth * progress;

        var closest = GetClosestPathPoint(x, canvasWidth, canvasHeight);
        double dipX = closest.x / density;
        double dipY = closest.y / density;

        var image = CreateMilestoneImage(milestone);

        try
        {
            AbsoluteLayout.SetLayoutBounds(image, new Rect(dipX - 16, dipY - 16, 32, 32));
            AbsoluteLayout.SetLayoutFlags(image, AbsoluteLayoutFlags.None);
            RootLayout.Children.Add(image);

            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => OnMilestoneTapped(milestone);
            image.GestureRecognizers.Add(tap);

            _milestoneImageMap[milestone] = image;
            milestone.PropertyChanged += OnMilestoneChanged;

            if (index == lastCompletedIndex && index < Milestones.Count - 1 && !string.IsNullOrEmpty(IndicatorImage))
                PlaceProgressIndicator(index, pixelPadding, drawableWidth, density, progress, canvasWidth, canvasHeight);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error setting up milestone {index}: {ex.Message}");
            if (RootLayout.Children.Contains(image))
                RootLayout.Children.Remove(image);
            _milestoneImageMap.Remove(milestone);
            milestone.PropertyChanged -= OnMilestoneChanged;
        }
    }

    private void PlaceProgressIndicator(
        int currentIndex,
        float pixelPadding,
        float drawableWidth,
        float density,
        float progress,
        int canvasWidth,
        int canvasHeight)
    {
        try
        {
            float nextProgress = (float)(currentIndex + 1) / (Milestones.Count - 1);
            float progressX = pixelPadding + drawableWidth * ((progress + nextProgress) / 2);
            var progressPoint = GetClosestPathPoint(progressX, canvasWidth, canvasHeight);

            double indicatorSize = IndicatorImageSize;
            double indicatorHalf = indicatorSize / 2;

            var progressIndicator = new Border
            {
                StrokeShape = new Ellipse(),
                Stroke = Colors.Transparent,
                Background = new SolidColorBrush(Colors.White),
                WidthRequest = indicatorSize,
                HeightRequest = indicatorSize,
                Padding = 0,
                Content = new Microsoft.Maui.Controls.Image
                {
                    Source = IndicatorImage,
                    Aspect = Aspect.AspectFill,
                    WidthRequest = indicatorSize,
                    HeightRequest = indicatorSize
                },
                Opacity = 0,
                Scale = 0.5
            };

            AbsoluteLayout.SetLayoutBounds(progressIndicator,
                new Rect(progressPoint.x / density - indicatorHalf, progressPoint.y / density - indicatorHalf, indicatorSize, indicatorSize));
            AbsoluteLayout.SetLayoutFlags(progressIndicator, AbsoluteLayoutFlags.None);
            _progressIndicator = progressIndicator;
            RootLayout.Children.Add(progressIndicator);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error placing progress indicator: {ex.Message}");
        }
    }

    private static async Task AnimateIn(VisualElement element, int staggerMs)
    {
        if (staggerMs > 0) await Task.Delay(staggerMs);
        await Task.WhenAll(
            element.FadeToAsync(1, 450, Easing.CubicOut),
            element.ScaleToAsync(1, 450, Easing.BounceOut));
    }

    private void StartProgressIndicatorAnimation(Border progressIndicator)
    {
        async void AnimateProgressIndicator()
        {
            try
            {
                while (progressIndicator != null && progressIndicator.Parent != null)
                {
                    await progressIndicator.TranslateTo(0, -10, 1000, Easing.SinInOut);
                    await progressIndicator.TranslateTo(0, 0, 1000, Easing.SinInOut);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in progress indicator animation: {ex.Message}");
            }
        }

        MainThread.BeginInvokeOnMainThread(AnimateProgressIndicator);
    }

    private static Image CreateMilestoneImage(Milestone milestone)
    {
        return new Image
        {
            Source = milestone.Icon,
            WidthRequest = 35,
            HeightRequest = 35,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Opacity = 0,
            Scale = 0.5
        };
    }

    private (float x, float y) GetClosestPathPoint(float targetX, int canvasWidth, int canvasHeight)
    {
        if (_pathPoints.Count == 0)
            return (Math.Clamp(targetX, 0, canvasWidth), canvasHeight / 2f);

        // All path types emit points with monotonically increasing x — binary search is valid.
        int lo = 0, hi = _pathPoints.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (_pathPoints[mid].x < targetX) lo = mid + 1;
            else hi = mid;
        }

        var best = _pathPoints[lo];
        if (lo > 0 && Math.Abs(_pathPoints[lo - 1].x - targetX) < Math.Abs(best.x - targetX))
            best = _pathPoints[lo - 1];

        return (Math.Clamp(best.x, 0, canvasWidth), Math.Clamp(best.y, 0, canvasHeight));
    }

    private void OnMilestoneTapped(Milestone milestone)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (_activeMilestone == milestone)
            {
                await HideMilestoneLabel(milestone);
                _activeMilestone = null;
                return;
            }

            if (_activeMilestone != null)
            {
                await HideMilestoneLabel(_activeMilestone);
                _activeMilestone = null;
            }

            _activeMilestone = milestone;
            await ShowMilestoneLabel(milestone);
        });
    }

    private async Task ShowMilestoneLabel(Milestone milestone)
    {
        if (!_milestoneLabelMap.TryGetValue(milestone, out var bubble))
        {
            if (!_milestoneImageMap.TryGetValue(milestone, out var image)) return;

            bool showDesc = ShowMilestoneDescription && !string.IsNullOrWhiteSpace(milestone.Description);
            const double labelW = 160;
            // title (~17dp) + optional desc (~14dp) + spacing (3dp) + padding (14dp)
            double labelH = showDesc ? 50 : 38;

            var imgBounds = AbsoluteLayout.GetLayoutBounds(image);
            double cx = imgBounds.X + imgBounds.Width / 2;
            double labelX = cx - labelW / 2;
            double labelY = imgBounds.Y - labelH - 10;

            // Flip below the icon if too close to the top
            if (labelY < 4) labelY = imgBounds.Y + imgBounds.Height + 10;

            labelX = Math.Max(4, Math.Min(labelX, Width - labelW - 4));

            bubble = CreateMilestoneLabelBubble(milestone, showDesc);
            AbsoluteLayout.SetLayoutBounds(bubble, new Rect(labelX, labelY, labelW, labelH));
            AbsoluteLayout.SetLayoutFlags(bubble, AbsoluteLayoutFlags.None);
            RootLayout.Children.Add(bubble);
            _milestoneLabelMap[milestone] = bubble;
        }
        else
        {
            bubble.IsVisible = true;
        }

        bubble.Opacity = 0;
        bubble.Scale = 0.82;
        await Task.WhenAll(
            bubble.FadeToAsync(1, 220, Easing.CubicOut),
            bubble.ScaleToAsync(1, 220, Easing.SpringOut));
    }

    private async Task HideMilestoneLabel(Milestone milestone)
    {
        if (!_milestoneLabelMap.TryGetValue(milestone, out var bubble)) return;
        await Task.WhenAll(
            bubble.FadeToAsync(0, 180, Easing.CubicIn),
            bubble.ScaleToAsync(0.82, 180, Easing.CubicIn));
        bubble.IsVisible = false;
    }

    private Border CreateMilestoneLabelBubble(Milestone milestone, bool showDescription)
    {
        var stack = new VerticalStackLayout
        {
            Spacing = 3,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Fill,
            Children =
            {
                new Label
                {
                    Text = milestone.Name,
                    FontSize = 12,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = MilestoneLabelTextColor,
                    HorizontalOptions = LayoutOptions.Fill,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    LineBreakMode = LineBreakMode.TailTruncation,
                    MaxLines = 1
                }
            }
        };

        if (showDescription)
        {
            stack.Children.Add(new Label
            {
                Text = milestone.Description,
                FontSize = 10,
                TextColor = MilestoneLabelDescriptionColor,
                HorizontalOptions = LayoutOptions.Fill,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                LineBreakMode = LineBreakMode.TailTruncation,
                MaxLines = 1
            });
        }

        return new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 18 },
            Background = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops =
                [
                    new GradientStop { Color = MilestoneLabelStartColor, Offset = 0 },
                    new GradientStop { Color = MilestoneLabelEndColor,   Offset = 1 }
                ]
            },
            Stroke = Color.FromArgb("#55FFFFFF"),
            StrokeThickness = 1,
            Padding = new Thickness(12, 7),
            Shadow = new Shadow
            {
                Brush = new SolidColorBrush(Color.FromArgb("#50000000")),
                Offset = new Point(0, 4),
                Radius = 10,
                Opacity = 0.6f
            },
            Content = stack
        };
    }

    private void UnsubscribeAllMilestoneEvents()
    {
        foreach (var kv in _milestoneImageMap)
        {
            kv.Key.PropertyChanged -= OnMilestoneChanged;
            // Guard against double-remove; MAUI disconnects the handler automatically on Remove().
            if (RootLayout.Children.Contains(kv.Value))
                RootLayout.Children.Remove(kv.Value);
        }

        _milestoneImageMap.Clear();

        foreach (var label in _milestoneLabelMap.Values)
        {
            if (RootLayout.Children.Contains(label))
                RootLayout.Children.Remove(label);
        }
        _milestoneLabelMap.Clear();
        _activeMilestone = null;

        if (_progressIndicator != null)
        {
            if (RootLayout.Children.Contains(_progressIndicator))
                RootLayout.Children.Remove(_progressIndicator);
            _progressIndicator = null;
        }
    }

    private void OnMilestoneChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(Milestone.IsCompleted))
            return;

        if (sender is Milestone milestone &&
            _milestoneImageMap.TryGetValue(milestone, out var image))
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Update only image source
                image.Source = milestone.Icon;
            });
        }
    }

    private int GetAnimationDurationMs()
    {
        return AnimationSpeed switch
        {
            AnimatedDuration.Slow => 1200,
            AnimatedDuration.Normal => 800,
            AnimatedDuration.Fast => 400,
            _ => 800
        };
    }


    #endregion

    #region Public Methods

    /// <summary>
    /// Cleans up all event handlers and resets the control state.
    /// Call this method when the control is being removed from the visual tree.
    /// </summary>
    public void CleanAllEvent()
    {
        if (_pathAnimationTimer.IsRunning)
        {
            _pathAnimationTimer.Stop();
            _pathAnimationTimer.Reset();
        }

        // Clean up SKPath
        _cachedPath?.Dispose();
        _cachedPath = null;

        // Clear path points
        _pathPoints.Clear();

        // Remove views from the visual tree first — MAUI disconnects platform handlers
        // automatically on Remove(). Calling DisconnectHandler() before Remove() causes
        // ToPlatform() to throw inside LayoutHandler.Remove().
        UnsubscribeAllMilestoneEvents();

        _isAnimationComplete = false;
        _animationProgress = 0;
        _lastAnimationProgress = -1;
    }

    #endregion

    #region Models

    public class Milestone : INotifyPropertyChanged
    {
        private bool _isCompleted;

        public string Name { get; set; }                // Name of the milestone
        public string Description { get; set; }         // Description of the milestone
        public int Id { get; set; }                  // Unique identifier for the milestone
        public string ImageSource { get; set; }              // Default (not completed) image
        public string CompletedImageSource { get; set; }     // Image shown when completed

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(nameof(IsCompleted));
                    OnPropertyChanged(nameof(Icon)); // Notify change for UI-binding (if used)
                }
            }
        }

        // Dynamically returns the correct image
        public string Icon => IsCompleted ? CompletedImageSource : ImageSource;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }



    #endregion

    #region Enum

    /// <summary>
    /// Animation speed options.
    /// </summary>
    public enum AnimatedDuration
    {
        Slow,
        Normal,
        Fast
    }

    /// <summary>
    /// Path style options for the milestone journey.
    /// </summary>
    public enum MilestonePathType
    {
        Horizontal,      // Straight horizontal line
        Wave,            // Sinusoidal wave from left to right
        Diagonal,        // Diagonal from bottom left to top right
        DiagonalWave,        // Diagonal from bottom left to top right
        ZigZag           // Zig-zag pattern
    }

    #endregion
}