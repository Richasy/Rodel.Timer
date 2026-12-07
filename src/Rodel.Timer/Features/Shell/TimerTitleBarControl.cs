// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Popups;
using Sprout.Semantics;
using Sprout.Styling;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Owns the extended-title-bar band and the two stable anchored flyouts for Folders and History.
/// </summary>
public sealed partial class TimerTitleBarControl : Control
{
    private static readonly FlyoutStyle AnchoredSurfaceStyle = default(FlyoutStyle)
        .Padding(0f)
        .MinWidth(TimerAnchoredSurfaceLayoutResolver.Width)
        .MaxWidth(TimerAnchoredSurfaceLayoutResolver.Width)
        .MaxHeight(TimerAnchoredSurfaceLayoutResolver.MaximumHeight);

    private readonly WindowSession _session;
    private readonly TimerAppStore _store;
    private readonly Action _onShowSettings;
    private readonly Flyout _foldersFlyout;
    private readonly Flyout _historyFlyout;

    /// <summary>Creates the title-bar control and its stable anchored flyouts.</summary>
    /// <param name="session">The window session providing viewport, presenter, and pin/maximize state.</param>
    /// <param name="store">The reactive application store queried for readiness and layout mode.</param>
    /// <param name="createFoldersPane">Builds a fresh Folders pane when the flyout opens.</param>
    /// <param name="createHistoryPane">Builds a fresh History pane when the flyout opens.</param>
    /// <param name="onShowSettings">Opens the settings dialog.</param>
    public TimerTitleBarControl(
        WindowSession session,
        TimerAppStore store,
        Func<Action, Control> createFoldersPane,
        Func<Control> createHistoryPane,
        Action onShowSettings)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        ArgumentNullException.ThrowIfNull(createFoldersPane);
        ArgumentNullException.ThrowIfNull(createHistoryPane);
        _onShowSettings = onShowSettings ?? throw new ArgumentNullException(nameof(onShowSettings));

        _foldersFlyout = new Flyout(close =>
            createFoldersPane(close).Automation(FoldersContentAutomation))
        {
            Placement = PopupPlacement.BottomEdgeAlignedLeft,
            ShouldConstrainToRootBounds = true,
        }
            .Style(AnchoredSurfaceStyle)
            .Automation(FoldersFlyoutAutomation);

        _historyFlyout = new Flyout(_ =>
            createHistoryPane().Automation(HistoryContentAutomation))
        {
            Placement = PopupPlacement.BottomEdgeAlignedLeft,
            ShouldConstrainToRootBounds = true,
        }
            .Style(AnchoredSurfaceStyle)
            .Automation(HistoryFlyoutAutomation);
    }

    /// <summary>The normal extended title-bar band, swapped for the minimal Exit bar while compact.</summary>
    public Ui Body => Overlay([
        When(
            Layout.IsVisible,
            new TimerTitleBarView(
                Layout.ShowBrandLabel,
                ShowListCommands,
                new TitleBarListCommands(
                    Relabel(_foldersFlyout, FoldersFlyoutAutomation),
                    Relabel(_historyFlyout, HistoryFlyoutAutomation),
                    Layout.ShowCommandLabels),
                new TitleBarWindowCommands(
                    TimerWindowPinPolicy.Resolve(_session.IsWindowPinned, _session.IsWindowMaximized),
                    _session.IsWindowPinned,
                    _session.ToggleCompact,
                    _session.SetWindowPinned,
                    _onShowSettings)),
            new CompactTimerTitleBarView(_session.ToggleCompact))
    ]);

    private TimerTitleBarLayout Layout =>
        TimerTitleBarLayoutResolver.Resolve(_session.ViewportWidth, _session.IsCompactPresenter);

    private bool ShowListCommands =>
        _store.Bootstrap.IsSuccess && _store.Preferences.LayoutMode != TimerLayoutMode.SidePanel;

    private static Flyout Relabel(Flyout flyout, AutomationInfo automation) => flyout.Automation(automation);

    private static AutomationInfo FoldersFlyoutAutomation => new()
    {
        Name = Resources.Folders,
        AutomationId = TimerAutomationIds.FoldersFlyout,
    };

    private static AutomationInfo FoldersContentAutomation => new()
    {
        Name = Resources.Folders,
        AutomationId = TimerAutomationIds.FoldersFlyoutContent,
    };

    private static AutomationInfo HistoryFlyoutAutomation => new()
    {
        Name = Resources.History,
        AutomationId = TimerAutomationIds.HistoryFlyout,
    };

    private static AutomationInfo HistoryContentAutomation => new()
    {
        Name = Resources.History,
        AutomationId = TimerAutomationIds.HistoryFlyoutContent,
    };
}
