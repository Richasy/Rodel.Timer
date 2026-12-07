// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Popups;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Styling;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>The icon-plus-collapsible-label content of a title-bar drop-down command.</summary>
/// <param name="Symbol">The Fluent glyph to display.</param>
/// <param name="Label">The localized command text.</param>
/// <param name="ShowLabel">Whether the text label is visible alongside the glyph.</param>
[View]
public readonly partial record struct TitleBarDropDownLabelView(
    FluentSymbol Symbol,
    string Label,
    bool ShowLabel)
{
    /// <summary>The glyph and optional text label; the drop-down button owns its chevron.</summary>
    public Ui Body => Row([
        Icon.Fluent(Symbol, FluentIconVariant.Regular, TimerVisuals.IconSize.Medium)
            .VAlign(VerticalAlignment.Center),
        Text(Label, new TextFormat(TextFormat.DefaultFontFamily, 14f, TextFormat.NormalWeight))
            .VAlign(VerticalAlignment.Center)
            .Visible(ShowLabel)
    ]).Spacing(6f);
}

/// <summary>
/// The title bar's Folders and History drop-down commands, shown in the <see cref="Core.Settings.TimerLayoutMode.Flyout"/> layout.
/// </summary>
/// <param name="FoldersFlyout">The anchored Folders flyout.</param>
/// <param name="HistoryFlyout">The anchored History flyout.</param>
/// <param name="ShowLabels">Whether the buttons show text labels and chevrons.</param>
[View]
public readonly partial record struct TitleBarListCommands(
    Flyout FoldersFlyout,
    Flyout HistoryFlyout,
    bool ShowLabels)
{
    /// <summary>The two anchored drop-down commands.</summary>
    public Ui Body => Row([
        DropDownButton(
            new TitleBarDropDownLabelView(FluentSymbol.FolderList, Resources.Folders, ShowLabels),
            FoldersFlyout)
            .Style(CommandStyle)
            .Palette(TimerVisuals.GhostPalette)
            .MinWidth(TimerVisuals.Height.Icon)
            .Height(TimerVisuals.Height.Icon)
            .VAlign(VerticalAlignment.Center)
            .ToolTip(ShowLabels ? null : Resources.Folders)
            .Automation(FoldersAutomation),
        DropDownButton(
            new TitleBarDropDownLabelView(FluentSymbol.History, Resources.History, ShowLabels),
            HistoryFlyout)
            .Style(CommandStyle)
            .Palette(TimerVisuals.GhostPalette)
            .MinWidth(TimerVisuals.Height.Icon)
            .Height(TimerVisuals.Height.Icon)
            .VAlign(VerticalAlignment.Center)
            .ToolTip(ShowLabels ? null : Resources.History)
            .Automation(HistoryAutomation)
    ]).Spacing(TimerVisuals.Spacing.Small);

    internal DropDownButtonStyle CommandStyle =>
        default(DropDownButtonStyle)
            .Padding(ShowLabels ? 11f : 0f, 5f)
            .CornerRadius(TimerVisuals.Radius.App)
            .ChevronVisible(ShowLabels);

    internal static AutomationInfo FoldersAutomation => new()
    {
        Name = Resources.Folders,
        HelpText = Resources.FoldersHelp,
        AutomationId = TimerAutomationIds.FoldersToggle,
    };

    internal static AutomationInfo HistoryAutomation => new()
    {
        Name = Resources.History,
        HelpText = Resources.HistoryHelp,
        AutomationId = TimerAutomationIds.HistoryToggle,
    };
}
