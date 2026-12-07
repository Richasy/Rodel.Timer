// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Styling;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// Shared circular accent start/stop command button used by both the normal stage and the compact overlay.
/// </summary>
/// <param name="IsRunning">Whether a timing session is currently running.</param>
/// <param name="Diameter">The circular button diameter in effective pixels.</param>
/// <param name="OnToggle">Callback invoked to start or stop the timer.</param>
/// <param name="ShowLabel">Whether to show the localized start/stop caption beneath the button.</param>
[View]
public readonly partial record struct StartStopButton(
    bool IsRunning,
    float Diameter,
    Action OnToggle,
    bool ShowLabel)
{
    /// <summary>The circular accent start/stop button with an optional localized caption beneath it.</summary>
    public Ui Body => Column([
        Button(
            Icon.Fluent(
                IsRunning ? FluentSymbol.Stop : FluentSymbol.Play,
                FluentIconVariant.Filled,
                TimerVisuals.IconSize.Large),
            OnToggle,
            ButtonColorScheme.Accent)
            .Style(ActionStyle)
            .Width(Diameter)
            .Height(Diameter)
            .HAlign(HorizontalAlignment.Center)
            .Automation(StartStopAutomation),
        When(
            ShowLabel,
            Text(
                IsRunning ? Resources.StopTimer : Resources.StartTimer,
                new TextFormat(TextFormat.DefaultFontFamily, 12f, TextFormat.SemiBoldWeight))
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary)))
            .HAlign(HorizontalAlignment.Center)
    ]).Spacing(ShowLabel ? TimerVisuals.Spacing.XSmall : 0f);

    internal ButtonStyle ActionStyle =>
        default(ButtonStyle)
            .Padding(0f)
            .CornerRadius(Diameter / 2f);

    internal AutomationInfo StartStopAutomation => new()
    {
        Name = IsRunning ? Resources.StopTimer : Resources.StartTimer,
        HelpText = IsRunning ? Resources.StopTimerHelp : Resources.StartTimerHelp,
        AutomationId = TimerAutomationIds.StartStop,
    };
}
