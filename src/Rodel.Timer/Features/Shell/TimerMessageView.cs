// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Full-surface blocking error overlay with a localized title, detail message, and Retry action.
/// </summary>
/// <param name="Title">The failure heading (load error or save error).</param>
/// <param name="Detail">The failure explanation.</param>
/// <param name="OnRetry">Callback invoked to retry the failed operation.</param>
[View]
public readonly partial record struct TimerMessageView(
    string Title,
    string Detail,
    Action OnRetry)
{
    /// <summary>Centered title, detail text, and accent Retry button on an opaque canvas.</summary>
    public Ui Body => Overlay([
        Column([
            Text(
                Title,
                new TextFormat(
                    TextFormat.DefaultFontFamily,
                    20f,
                    TextFormat.SemiBoldWeight,
                    TextAlignment.Center,
                    TextWrapping.Wrap)).MaxWidth(460f).HAlign(HorizontalAlignment.Center),
            Text(
                Detail,
                new TextFormat(
                    TextFormat.DefaultFontFamily,
                    14f,
                    TextFormat.NormalWeight,
                    TextAlignment.Center,
                    TextWrapping.Wrap))
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
                .MaxWidth(460f)
                .HAlign(HorizontalAlignment.Center),
            Button(Resources.Retry, OnRetry, ButtonColorScheme.Accent)
                .Automation(RetryAutomation)
                .HAlign(HorizontalAlignment.Center)
        ]).Spacing(14f).HAlign(HorizontalAlignment.Center).VAlign(VerticalAlignment.Center)
    ]).Background(Brush.Theme(ThemeColorToken.SolidBackgroundFillColorBase)).Padding(24f);

    internal static AutomationInfo RetryAutomation => new()
    {
        Name = Resources.Retry,
        AutomationId = TimerAutomationIds.Retry,
    };
}
