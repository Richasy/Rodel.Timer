// Copyright (c) Richasy. All rights reserved.

using System.Globalization;

using Rodel.Timer.Controls;
using Rodel.Timer.Core.History;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Popups;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Features.History;

/// <summary>
/// An honest non-selecting history list: every stable <see cref="Guid"/>-keyed container is a focusable
/// <c>ListItem</c> with x-of-y semantics, primary invocation, and a fresh owned context menu, without selection state.
/// </summary>
/// <param name="Entries">The history entries to display.</param>
/// <param name="BuildRow">The tracked per-row template.</param>
/// <param name="BuildAutomation">Builds UI Automation metadata for each row.</param>
/// <param name="BuildContextMenu">Builds a fresh context menu for each row.</param>
/// <param name="OnInvoke">Callback invoked when a row is activated.</param>
[View]
public readonly partial record struct HistoryListView(
    IReadOnlyList<TimerEntry> Entries,
    Func<TimerEntry, HistoryRowView> BuildRow,
    Func<TimerEntry, AutomationInfo> BuildAutomation,
    Func<TimerEntry, IFlyout> BuildContextMenu,
    Action<TimerEntry> OnInvoke)
{
    internal static readonly TextFormat EmptyTextFormat = new(
        TextFormat.DefaultFontFamily,
        14f,
        TextFormat.NormalWeight,
        TextAlignment.Center,
        TextWrapping.Wrap);

    /// <summary>The bounded history list over a localized empty state.</summary>
    public Ui Body => Overlay([
        BuildItemsView(),
        Text(Resources.NoHistory, EmptyTextFormat)
            .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            .MaxWidth(260f)
            .HAlign(HorizontalAlignment.Center)
            .VAlign(VerticalAlignment.Center)
            .Visible(Entries.Count == 0)
    ]);

    internal ItemsView BuildItemsView()
    {
        IReadOnlyList<TimerEntry> entries = Entries;
        Action<TimerEntry> onInvoke = OnInvoke;
        return HistoryItems.Create(
            entries,
            BuildRow,
            new StackLayout { ItemExtent = TimerVisuals.Row.History, Spacing = TimerVisuals.Spacing.XSmall },
            BuildAutomation,
            BuildContextMenu,
            index =>
            {
                if ((uint)index < (uint)entries.Count)
                {
                    onInvoke(entries[index]);
                }
            });
    }
}

/// <summary>View adapter hosting <see cref="HistoryPane"/> inside an <see cref="AnyView"/> slot.</summary>
/// <param name="Store">The reactive application store.</param>
/// <param name="Dialogs">The history dialog and menu coordinator.</param>
[View]
internal readonly partial record struct HistoryPaneHostView(
    TimerAppStore Store,
    HistoryDialogs Dialogs)
{
    public Ui Body => new HistoryPane(Store, Dialogs);
}

/// <summary>
/// The reactive History pane hosted inside either the title-bar flyout or the edge-docked side panel. It reads the
/// selected folder's entries directly from <see cref="TimerAppStore"/> and delegates row menus and session dialogs to
/// <see cref="HistoryDialogs"/>.
/// </summary>
public sealed partial class HistoryPane : Control
{
    private readonly TimerAppStore _store;
    private readonly HistoryDialogs _dialogs;
    private readonly Func<TimerEntry, IFlyout> _buildContextMenu;
    private readonly Action<TimerEntry> _onInvoke;

    /// <summary>Creates the History pane.</summary>
    /// <param name="store">The reactive application store owning history entries and folder selection.</param>
    /// <param name="dialogs">The history dialog and context-menu coordinator.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public HistoryPane(TimerAppStore store, HistoryDialogs dialogs)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _buildContextMenu = BuildContextMenu;
        _onInvoke = OnInvoke;
    }

    /// <inheritdoc/>
    protected override void ReconcileFrom(Control source)
    {
    }

    /// <summary>The section header over a divider, followed by the non-selecting history list.</summary>
    public Ui Body => Column([
        new PaneHeader(Resources.History, HistorySubtitle),
        new HistoryListView(
            Entries,
            BuildRow,
            BuildAutomation,
            _buildContextMenu,
            _onInvoke).Height(TimerAnchoredSurfaceLayoutResolver.ListHeight(Entries.Count))
    ]).Spacing(0f);

    internal string HistorySubtitle
    {
        get
        {
            int count = Entries.Count;
            string format = count == 1 ? Resources.HistoryFlyoutSubtitleOne : Resources.HistoryFlyoutSubtitle;
            return string.Format(WindowPreferences.FormatCulture, format, SelectedFolderName, count);
        }
    }

    private IReadOnlyList<TimerEntry> Entries =>
        _store.Bootstrap.IsSuccess ? _store.SelectedEntries : [];

    private string SelectedFolderName =>
        _store.Bootstrap.IsSuccess ? _store.SelectedFolder.Name : string.Empty;

    private static HistoryRowView BuildRow(TimerEntry entry)
    {
        TimerAppearance appearance = TimerAppearance.Capture();
        string duration = TimerFormat.Clock(TimeSpan.FromSeconds(entry.DurationSeconds));
        string created = entry.CreatedAt.LocalDateTime.ToString("g", WindowPreferences.FormatCulture);
        return new HistoryRowView(entry, $"\u2066{duration}\u2069  \u00B7  {created}", appearance);
    }

    private static AutomationInfo BuildAutomation(TimerEntry entry)
    {
        CultureInfo culture = WindowPreferences.FormatCulture;
        string duration = TimerFormat.Clock(TimeSpan.FromSeconds(entry.DurationSeconds));
        string created = entry.CreatedAt.LocalDateTime.ToString("g", culture);
        string description = string.Format(
            culture,
            Resources.HistoryItemAccessibleDescription,
            entry.Title,
            duration,
            created);
        return new AutomationInfo
        {
            AutomationId = TimerAutomationIds.HistoryItem(entry.Id),
            HelpText = $"{description}. {Resources.HistoryRowHelp}",
            FullDescription = description,
        };
    }

    private MenuFlyout BuildContextMenu(TimerEntry entry) =>
        _dialogs.BuildContextMenu(entry.Id);

    private void OnInvoke(TimerEntry entry) =>
        _dialogs.ShowDetails(entry.Id);
}
