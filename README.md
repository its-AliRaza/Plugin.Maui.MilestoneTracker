# Plugin.Maui.MilestoneTracker
A lightweight and customizable milestone tracking UI component for .NET MAUI apps. Ideal for visualizing user progress, achievements, onboarding steps, or any sequence of tasks in a beautiful animated path-based layout.

## 📖 Milestone Tracker Guide

For a complete step-by-step installation and usage guide, visit:  
[Milestone Tracker Guide](https://mauiwithali.hashnode.dev/installing-and-using-pluginmauimilestonetracker)

---

### Preview

![Preview](https://cdn.hashnode.com/res/hashnode/image/upload/v1753527768729/aec3c9b6-e0cb-465c-a0c7-b47bc0d33c4d.png?w=1600&h=840&fit=crop&crop=entropy&auto=compress,format&format=webp)

---

## ✨ Features

- 🔄 Dynamic progress animation along smooth paths
- 📌 Custom milestone icons (completed + default states)
- 💬 Tap-to-reveal milestone label bubble with name and description
- 🎨 Fully themeable label bubbles (gradient, text colors)
- 📍 Animated progress indicator between milestones
- ⚙️ MVVM-friendly with full data-binding support
- 🧩 Easy to integrate
- 🚀 Optimized for performance — renders only what's needed
- 📱 Android, iOS, macOS (Mac Catalyst), and Windows via .NET MAUI

---

## 📦 Installation

Install via NuGet:

```
dotnet add package Plugin.Maui.MilestoneTracker
```

Or search `Plugin.Maui.MilestoneTracker` in the Visual Studio NuGet UI.

> **Requires .NET 10 MAUI** — version 1.0.5+ targets net10.0 only.

---

## 🚀 Getting Started

### 1. Register SkiaSharp in MauiProgram.cs

```csharp
using SkiaSharp.Views.Maui.Controls.Hosting;

builder
    .UseMauiApp<App>()
    .UseSkiaSharp();
```

### 2. Add the namespace to your XAML page

```xml
xmlns:journey="clr-namespace:Plugin.Maui.MilestoneTracker.Journey;assembly=Plugin.Maui.MilestoneTracker"
```

### 3. Add the control to your layout

```xml
<Border
    Padding="10"
    StrokeShape="RoundRectangle 7,7,7,7"
    VerticalOptions="Center">

    <Border.Background>
        <LinearGradientBrush StartPoint="0,0" EndPoint="1,0">
            <GradientStop Color="#1A2980" Offset="0.0" />
            <GradientStop Color="#26D0CE" Offset="1.0" />
        </LinearGradientBrush>
    </Border.Background>

    <journey:MilestoneTracker
        x:Name="MilestoneTracker"
        HeightRequest="150"
        PathType="Wave"
        PathColor="{StaticResource Primary}"
        AnimationSpeed="Normal"
        Milestones="{Binding Milestones}"
        StartAnimation="{Binding StartAnimation}"
        IndicatorImage="progress_icon"
        IndicatorImageSize="28"
        ShowMilestoneDescription="True"
        MilestoneLabelStartColor="#D91A2980"
        MilestoneLabelEndColor="#D926D0CE"
        MilestoneLabelTextColor="White"
        MilestoneLabelDescriptionColor="#CCE8FF" />
</Border>
```

### 4. Start the animation from your page

```csharp
protected override void OnAppearing()
{
    base.OnAppearing();
    MilestoneTracker.Milestones = Milestones;
    MilestoneTracker.StartAnimation = true;
}
```

### 5. Clean up when leaving the page

```csharp
protected override void OnDisappearing()
{
    base.OnDisappearing();
    MilestoneTracker.CleanAllEvent();
}
```

---

## ⚙️ Bindable Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `PathType` | `MilestonePathType` | `Wave` | Shape of the animated path |
| `PathColor` | `Color` | `#3498db` | Color of the drawn path |
| `AnimationSpeed` | `AnimatedDuration` | `Normal` | Speed of the path draw animation |
| `Milestones` | `ObservableCollection<Milestone>` | — | Collection of milestones to display |
| `StartAnimation` | `bool` | `false` | Set to `true` to trigger the animation |
| `IndicatorImage` | `string` | `""` | Image source for the animated progress indicator (optional) |
| `IndicatorImageSize` | `double` | `28` | Size (width & height) of the progress indicator in dp |
| `ShowMilestoneDescription` | `bool` | `true` | Show description line inside the tap label bubble |
| `MilestoneLabelStartColor` | `Color` | `#D91A2980` | Gradient start color for the label bubble |
| `MilestoneLabelEndColor` | `Color` | `#D926D0CE` | Gradient end color for the label bubble |
| `MilestoneLabelTextColor` | `Color` | `White` | Color of the milestone name text in the label bubble |
| `MilestoneLabelDescriptionColor` | `Color` | `#CCE8FF` | Color of the description text in the label bubble |

---

## 🛤️ Path Types

| Value | Description |
|---|---|
| `Horizontal` | Straight horizontal line |
| `Wave` | Sinusoidal wave left to right |
| `Diagonal` | Diagonal from bottom-left to top-right |
| `DiagonalWave` | Diagonal with wave overlay |
| `ZigZag` | Zig-zag pattern |

---

## ⏱️ Animation Speeds

| Value | Duration |
|---|---|
| `Slow` | 1200 ms |
| `Normal` | 800 ms |
| `Fast` | 400 ms |

---

## 🧩 Milestone Model

```csharp
public ObservableCollection<Milestone> Milestones { get; set; } = new()
{
    new Milestone
    {
        Id = 1,
        Name = "First Step",
        Description = "Begin your journey.",
        ImageSource = "milestone1.png",
        CompletedImageSource = "milestone1_done.png",
        IsCompleted = true
    },
    new Milestone
    {
        Id = 2,
        Name = "Halfway There",
        Description = "Keep going!",
        ImageSource = "milestone2.png",
        CompletedImageSource = "milestone2_done.png",
        IsCompleted = false
    }
};
```

Setting `IsCompleted = true` automatically swaps the icon to `CompletedImageSource`. Tapping any milestone icon shows a themed label bubble with its name and description.

---

## 🧼 Best Practices

- Use `ObservableCollection<Milestone>` — the control subscribes to `PropertyChanged` on each item for live icon updates.
- Always call `CleanAllEvent()` in `OnDisappearing` to stop the animation loop and release all view handlers.
- Set `Milestones` before setting `StartAnimation = true`.
- Keep `HeightRequest` at least `120` to give the path enough room to render.

---

## 🔖 Changelog

### 1.0.5 — .NET 10
- Targets **net10.0** only (Android, iOS, macOS Catalyst, Windows)
- **Tap-to-reveal label bubble** — tapping a milestone icon shows a floating label with name and description; tap again to dismiss
- New property: **`IndicatorImageSize`** — control the size of the progress indicator from XAML/code (default 28dp)
- New property: **`ShowMilestoneDescription`** — toggle the description line inside the label bubble
- New properties: **`MilestoneLabelStartColor`**, **`MilestoneLabelEndColor`**, **`MilestoneLabelTextColor`**, **`MilestoneLabelDescriptionColor`** — full label bubble theming
- Fixed iOS crash caused by `Shadow` + `Clip` combination (MAUI .NET 10 `UIVisualEffectView` regression)
- Fixed Android progress indicator image clipping at the top-right edge
- Improved path caching on iOS for smoother rendering
- `CleanAllEvent()` now correctly removes the progress indicator and stops its animation loop

### 1.0.4-beta
- Added `IndicatorImage` — animated bouncing indicator between last completed and next milestone

### 1.0.3
- iOS path rendering fixes

### 1.0.2
- `PathType` property added

---

## 📃 License

MIT License © 2025 Ali Raza
