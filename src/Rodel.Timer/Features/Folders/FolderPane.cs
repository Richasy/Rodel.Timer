// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.Folders;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Popups;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// A controlled single-select folder list. Stable <see cref="Guid"/> keys preserve row identity, and each container
/// fresh-builds an owned context menu for mouse, touch/pen, and keyboard context gestures.
/// </summary>
/// <param name="Rows">The projected folder rows.</param>
/// <param name="BuildRow">The tracked per-row template.</param>
/// <param name="SelectedIndices">The controlled selected row indices.</param>
/// <param name="OnSelectionChanged">Callback invoked when selection changes.</param>
/// <param name="BuildContextMenu">Builds a fresh context menu for each row.</param>
[View]
public readonly partial record struct FolderListView(
    IReadOnlyList<FolderRowData> Rows,
    Func<FolderRowData, FolderRowView> BuildRow,
    IReadOnlyList<int> SelectedIndices,
    Action<IReadOnlyList<int>> OnSelectionChanged,
    Func<FolderRowData, IFlyout> BuildContextMenu)
{
    /// <summary>The bounded, virtualized list hosted directly by the anchored flyout or side panel.</summary>
    public Ui Body => Overlay([BuildItemsView()]);

    internal ItemsView BuildItemsView() =>
        FolderItems.Create(
            Rows,
            BuildRow,
            new StackLayout { ItemExtent = TimerVisuals.Row.Folder, Spacing = TimerVisuals.Spacing.XSmall },
            static data => new AutomationInfo
            {
                AutomationId = TimerAutomationIds.FolderSelect(data.Folder.Id),
                ItemStatus = data.IsSelected ? Resources.CurrentFolder : null,
                HelpText = Resources.FolderRowHelp,
            },
            BuildContextMenu,
            SelectedIndices,
            OnSelectionChanged);
}

/// <summary>View adapter hosting <see cref="FolderPane"/> inside an <see cref="AnyView"/> slot.</summary>
/// <param name="Store">The reactive application store.</param>
/// <param name="Dialogs">The folder dialog and menu coordinator.</param>
/// <param name="Close">Closes the hosting surface after a primary folder selection.</param>
[View]
internal readonly partial record struct FolderPaneHostView(
    TimerAppStore Store,
    FolderDialogs Dialogs,
    Action Close)
{
    public Ui Body => new FolderPane(Store, Dialogs, Close);
}

/// <summary>
/// The reactive Folders pane hosted inside either the title-bar flyout or the edge-docked side panel. It reads
/// folders directly from <see cref="TimerAppStore"/> and delegates row menus and CRUD dialogs to
/// <see cref="FolderDialogs"/>.
/// </summary>
public sealed partial class FolderPane : Control
{
    private readonly TimerAppStore _store;
    private readonly FolderDialogs _dialogs;
    private readonly Action _close;
    private readonly Action _onShowAdd;
    private readonly Action<IReadOnlyList<int>> _onSelectionChanged;
    private readonly Func<FolderRowData, IFlyout> _buildContextMenu;

    /// <summary>Creates the Folders pane.</summary>
    /// <param name="store">The reactive application store owning folders and selection.</param>
    /// <param name="dialogs">The folder dialog and context-menu coordinator.</param>
    /// <param name="close">Closes the hosting flyout or side panel after a primary folder selection.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FolderPane(TimerAppStore store, FolderDialogs dialogs, Action close)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _close = close ?? throw new ArgumentNullException(nameof(close));
        _onShowAdd = dialogs.ShowAdd;
        _onSelectionChanged = OnSelectionChanged;
        _buildContextMenu = BuildContextMenu;
    }

    /// <inheritdoc/>
    protected override void ReconcileFrom(Control source)
    {
    }

    /// <summary>The section header with Add command over a divider, followed by the controlled folder list.</summary>
    public Ui Body => Column([
        new ActionPaneHeader(
            Resources.Folders,
            Resources.FoldersFlyoutSubtitle,
            new IconActionButton(
                FluentSymbol.Add,
                _onShowAdd,
                Resources.AddFolder,
                AddAutomation)),
        new FolderListView(
            Rows,
            BuildRow,
            SelectedIndices,
            _onSelectionChanged,
            _buildContextMenu).Height(TimerAnchoredSurfaceLayoutResolver.ListHeight(FolderCount))
    ]).Spacing(0f);

    internal static AutomationInfo AddAutomation => new()
    {
        Name = Resources.AddFolder,
        HelpText = Resources.AddFolderHelp,
        AutomationId = TimerAutomationIds.AddFolder,
        AccessKey = "A",
    };

    private int FolderCount => _store.Bootstrap.IsSuccess ? _store.Folders.Count : 0;

    private IReadOnlyList<FolderRowData> Rows =>
        _store.Bootstrap.IsSuccess
            ? FolderRowProjector.Project(_store.Folders, _store.SelectedFolder.Id)
            : [];

    private IReadOnlyList<int> SelectedIndices
    {
        get
        {
            if (!_store.Bootstrap.IsSuccess)
            {
                return [];
            }

            IReadOnlyList<TimerFolder> folders = _store.Folders;
            Guid selectedId = _store.SelectedFolder.Id;
            for (int i = 0; i < folders.Count; i++)
            {
                if (folders[i].Id == selectedId)
                {
                    return [i];
                }
            }

            return [];
        }
    }

    private static FolderRowView BuildRow(FolderRowData data)
    {
        TimerAppearance appearance = TimerAppearance.Capture();
        string created = data.Folder.CreatedAt.LocalDateTime.ToString("d", WindowPreferences.FormatCulture);
        return new FolderRowView(data.Folder, created, appearance);
    }

    private void OnSelectionChanged(IReadOnlyList<int> indices)
    {
        if (indices.Count != 1 || !_store.Bootstrap.IsSuccess)
        {
            return;
        }

        IReadOnlyList<TimerFolder> folders = _store.Folders;
        int index = indices[0];
        if ((uint)index >= (uint)folders.Count)
        {
            return;
        }

        _store.SelectFolder(folders[index].Id);
        _close();
    }

    private MenuFlyout BuildContextMenu(FolderRowData data) =>
        _dialogs.BuildContextMenu(data.Folder.Id);
}
