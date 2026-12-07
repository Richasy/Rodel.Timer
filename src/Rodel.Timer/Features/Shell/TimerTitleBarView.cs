// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>The compact title-bar's fixed leading Exit command; the remaining band stays draggable.</summary>
/// <param name="OnExitCompact">Returns from compact overlay to the standard window.</param>
[View]
public readonly partial record struct CompactTimerTitleBarView(Action OnExitCompact)
{
    /// <summary>The leading Exit icon button.</summary>
    public Ui Body => Row([
        new IconActionButton(
            FluentSymbol.ContractDownLeft,
            OnExitCompact,
            Resources.ExitCompactOverlay,
            ExitAutomation,
            TimerVisuals.Height.CompactIcon)
    ]).Padding(TimerVisuals.Spacing.XSmall, 0f);

    internal static AutomationInfo ExitAutomation => new()
    {
        Name = Resources.ExitCompactOverlay,
        HelpText = Resources.CompactOverlayHelp,
        AutomationId = TimerAutomationIds.Compact,
    };
}

/// <summary>
/// The extended normal title-bar row: brand and anchored list commands on the left, untouched drag region in the middle,
/// and window/settings commands before the native caption buttons.
/// </summary>
/// <param name="ShowBrandLabel">Whether the localized app name is shown beside the logo.</param>
/// <param name="ShowListCommands">Whether the Folders and History drop-down commands are mounted.</param>
/// <param name="ListCommands">The anchored list commands view.</param>
/// <param name="WindowCommands">The trailing window commands view.</param>
[View]
public readonly partial record struct TimerTitleBarView(
    bool ShowBrandLabel,
    bool ShowListCommands,
    TitleBarListCommands ListCommands,
    TitleBarWindowCommands WindowCommands)
{
    /// <summary>The responsive extended title-bar row.</summary>
    public Ui Body => Row([
        Row([
            Icon.Image(TimerAssets.AppLogoHandle())
                .Width(TimerVisuals.IconSize.Medium)
                .Height(TimerVisuals.IconSize.Medium)
                .VAlign(VerticalAlignment.Center),
            Text(Resources.AppName, TimerVisuals.TextFormats.SectionHeading)
                .VAlign(VerticalAlignment.Center)
                .Visible(ShowBrandLabel),
            When(ShowListCommands, ListCommands).VAlign(VerticalAlignment.Center)
        ]).Spacing(TimerVisuals.Spacing.Small).VAlign(VerticalAlignment.Center).Weight(1f),
        WindowCommands
    ]).Spacing(TimerVisuals.Spacing.Small).Padding(TimerVisuals.Spacing.Medium, 0f, TimerVisuals.Spacing.Small, 0f);
}
