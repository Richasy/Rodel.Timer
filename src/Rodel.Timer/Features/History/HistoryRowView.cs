// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.History;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Reconcile;

namespace Rodel.Timer.Features.History;

/// <summary>
/// The visual content of a history <c>ListItem</c>. The enclosing <c>ItemsView</c> container owns focus, invocation,
/// context gestures, and UI Automation; this view composes the shared <see cref="ListRowTile"/> with a clock icon,
/// the entry's title, and its formatted duration and timestamp.
/// </summary>
/// <param name="Entry">The history entry to display.</param>
/// <param name="Detail">The culture-formatted duration and timestamp summary.</param>
/// <param name="Appearance">The captured theme appearance for the leading icon tile.</param>
[View]
public readonly partial record struct HistoryRowView(
    TimerEntry Entry,
    string Detail,
    TimerAppearance Appearance)
{
    /// <summary>The two-line history row tile without a selection-pill inset.</summary>
    public Ui Body => new ListRowTile(
        FluentSymbol.Clock,
        Entry.Title,
        Detail,
        Appearance,
        InsetForSelection: false);
}
