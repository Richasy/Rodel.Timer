// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// Side-panel launch commands rendered at the leading and trailing edges of the normal timer footer.
/// </summary>
/// <param name="Show">Whether the footer owns the Folders and History panel commands.</param>
/// <param name="OnShowFolders">Opens the Folders side panel.</param>
/// <param name="OnShowHistory">Opens the History side panel.</param>
public readonly record struct FooterPanelActions(
    bool Show,
    Action OnShowFolders,
    Action OnShowHistory);

/// <summary>
/// A two-line footer metric column (muted label over emphasized value) aligned to either the leading or trailing edge.
/// </summary>
/// <param name="Label">The muted metric heading.</param>
/// <param name="Value">The primary metric value.</param>
/// <param name="Trailing"><see langword="true"/> to align text to the trailing edge; otherwise leading.</param>
[View]
public readonly partial record struct FooterMetricView(
    string Label,
    string Value,
    bool Trailing)
{
    /// <summary>The vertically centered label-and-value stack.</summary>
    public Ui Body => Column([
        Text(Label, LabelFormat)
            .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            .HAlign(HorizontalAlign),
        Text(Value, ValueFormat)
            .HAlign(HorizontalAlign)
    ]).Spacing(2f).VAlign(VerticalAlignment.Center);

    internal TextAlignment TextAlign => Trailing ? TextAlignment.Trailing : TextAlignment.Leading;

    internal HorizontalAlignment HorizontalAlign => Trailing ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    internal TextFormat LabelFormat => new(TextFormat.DefaultFontFamily, 11f, TextFormat.SemiBoldWeight, TextAlign);

    internal TextFormat ValueFormat => new(TextFormat.DefaultFontFamily, 14f, TextFormat.SemiBoldWeight, TextAlign);
}

/// <summary>
/// The full-width normal workspace footer: current folder, optional material-fallback caution, today's focus,
/// and optional side-panel launch commands.
/// </summary>
/// <param name="Layout">Resolved normal-workspace metrics for footer height, vertical padding, and middle status visibility.</param>
/// <param name="FolderName">The active folder name.</param>
/// <param name="FocusSummary">The culture-formatted daily focus progress summary.</param>
/// <param name="FallbackStatus">The localized material-fallback status text, or <see cref="string.Empty"/> when active.</param>
/// <param name="PanelActions">Side-panel visibility and launch callbacks for the side-panel layout mode.</param>
[View]
public readonly partial record struct NormalTimerFooterView(
    TimerNormalLayout Layout,
    string FolderName,
    string FocusSummary,
    string FallbackStatus,
    FooterPanelActions PanelActions)
{
    /// <summary>
    /// The full-width bottom plane at a definite height matching <see cref="TimerNormalLayout.FooterHeight"/>.
    /// </summary>
    public Ui Body => Column([
        Divider.Horizontal(),
        Row([
            Row([
                When(
                    PanelActions.Show,
                    new IconActionButton(
                        FluentSymbol.FolderList,
                        PanelActions.OnShowFolders,
                        Resources.Folders,
                        FoldersAutomation)),
                new FooterMetricView(Resources.CurrentFolder, FolderName, Trailing: false)
            ]).Spacing(TimerVisuals.Spacing.Small).VAlign(VerticalAlignment.Center).Weight(1f),
            When(
                Layout.ShowMiddleStatus && FallbackStatus.Length > 0,
                Text(
                    FallbackStatus,
                    new TextFormat(TextFormat.DefaultFontFamily, 11f, TextFormat.NormalWeight, TextAlignment.Center))
                    .Foreground(Brush.Theme(ThemeColorToken.SystemFillColorCaution)))
                .HAlign(HorizontalAlignment.Center)
                .VAlign(VerticalAlignment.Center),
            Row([
                new FooterMetricView(Resources.TodaysFocus, FocusSummary, Trailing: true).Weight(1f),
                When(
                    PanelActions.Show,
                    new IconActionButton(
                        FluentSymbol.History,
                        PanelActions.OnShowHistory,
                        Resources.History,
                        HistoryAutomation))
            ]).Spacing(TimerVisuals.Spacing.Small).VAlign(VerticalAlignment.Center).Weight(1f)
        ]).Spacing(18f).Padding(HorizontalPadding, Layout.FooterVerticalPadding).Height(Layout.FooterHeight - TimerNormalLayoutResolver.FooterDividerHeight)
    ]).Spacing(0f).Background(Brush.Theme(ThemeColorToken.LayerFillColorDefault));

    /// <summary>
    /// The footer's horizontal inset. With side-panel commands present it drops to the side panels' own gutter so each
    /// button aligns flush with the card it opens; otherwise it keeps the wider stage inset.
    /// </summary>
    internal float HorizontalPadding => PanelActions.Show
        ? TimerSidePanelLayoutResolver.Inset
        : TimerVisuals.Spacing.XXLarge;

    internal static AutomationInfo FoldersAutomation => new()
    {
        Name = Resources.Folders,
        HelpText = Resources.FoldersHelp,
        AutomationId = TimerAutomationIds.FoldersPanelToggle,
        AccessKey = "F",
    };

    internal static AutomationInfo HistoryAutomation => new()
    {
        Name = Resources.History,
        HelpText = Resources.HistoryHelp,
        AutomationId = TimerAutomationIds.HistoryPanelToggle,
        AccessKey = "H",
    };
}
