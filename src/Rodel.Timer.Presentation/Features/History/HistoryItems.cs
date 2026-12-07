// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.History;

using Sprout.Controls;
using Sprout.Popups;
using Sprout.Reconcile;
using Sprout.Semantics;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Presentation;

/// <summary>
/// Builds the product's history <see cref="Sprout.Controls.ItemsView"/> configuration so app hosting and mounted tests
/// share the exact selection, focus, identity, automation, and context-menu policy.
/// </summary>
public static class HistoryItems
{
    /// <summary>
    /// Builds the honest non-selecting, focusable history list. When <paramref name="onItemInvoked"/> is supplied, a
    /// primary click, <c>Enter</c>, <c>Space</c>, or UI Automation <c>Invoke</c> invokes the row without selecting it.
    /// </summary>
    /// <typeparam name="TView">The item row view type.</typeparam>
    /// <param name="entries">The history entries to display.</param>
    /// <param name="template">The per-row template.</param>
    /// <param name="layout">The virtualizing layout.</param>
    /// <param name="itemAutomation">Builds UI Automation metadata for each row.</param>
    /// <param name="itemContextFlyout">Builds a fresh context menu for each row.</param>
    /// <param name="onItemInvoked">Optional callback raised with the invoked row index.</param>
    /// <returns>The configured non-selecting <see cref="Sprout.Controls.ItemsView"/>.</returns>
    public static ItemsView Create<TView>(
        IReadOnlyList<TimerEntry> entries,
        Func<TimerEntry, TView> template,
        VirtualizingLayout layout,
        Func<TimerEntry, AutomationInfo> itemAutomation,
        Func<TimerEntry, IFlyout> itemContextFlyout,
        Action<int>? onItemInvoked = null)
        where TView : IView
    {
        ItemsView view = ItemsView(
            entries,
            static entry => entry.Id,
            template,
            layout,
            accessibleName: static entry => entry.Title,
            itemAutomation: itemAutomation,
            itemContextFlyout: itemContextFlyout)
        .Padding(8f)
        .SelectionMode(SelectionMode.None);

        if (onItemInvoked is not null)
        {
            view.OnItemInvoked(onItemInvoked);
        }

        return view;
    }
}
