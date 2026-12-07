// Copyright (c) Richasy. All rights reserved.

using Sprout.Controls;
using Sprout.Popups;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Presentation;

/// <summary>
/// Builds the product's folder <see cref="Sprout.Controls.ItemsView"/> configuration so app hosting and mounted tests
/// share the exact selection, focus, identity, automation, and context-menu policy.
/// </summary>
public static class FolderItems
{
    /// <summary>Builds the controlled single-select folder list.</summary>
    /// <typeparam name="TView">The item row view type.</typeparam>
    /// <param name="rows">The projected folder rows.</param>
    /// <param name="template">The per-row template.</param>
    /// <param name="layout">The virtualizing layout.</param>
    /// <param name="itemAutomation">Builds UI Automation metadata for each row.</param>
    /// <param name="itemContextFlyout">Builds a fresh context menu for each row.</param>
    /// <param name="selectedIndices">The controlled selected indices.</param>
    /// <param name="onSelectionChanged">Invoked when the selected indices change.</param>
    /// <returns>The configured single-select <see cref="Sprout.Controls.ItemsView"/>.</returns>
    public static ItemsView Create<TView>(
        IReadOnlyList<FolderRowData> rows,
        Func<FolderRowData, TView> template,
        VirtualizingLayout layout,
        Func<FolderRowData, AutomationInfo> itemAutomation,
        Func<FolderRowData, IFlyout> itemContextFlyout,
        IReadOnlyList<int> selectedIndices,
        Action<IReadOnlyList<int>> onSelectionChanged)
        where TView : IView =>
        ItemsView(
            rows,
            static data => data.Folder.Id,
            template,
            layout,
            accessibleName: static data => data.Folder.Name,
            itemAutomation: itemAutomation,
            itemContextFlyout: itemContextFlyout)
        .Padding(8f)
        .SelectionMode(SelectionMode.Single)
        .SelectedIndices(selectedIndices)
        .OnSelectionChanged(onSelectionChanged)
        .SingleSelectionFollowsFocus(false);
}
