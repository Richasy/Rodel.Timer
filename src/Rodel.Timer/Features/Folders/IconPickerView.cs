// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Controls;
using Sprout.Reconcile;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// The scrolling, uniform-grid icon picker of the folder editor — a <c>[View]</c> value view hosting the 40-glyph
/// repeater keyed by <see cref="IconChoice.Icon"/> so selection changes rebind only the affected cells while
/// preserving grid identity, scroll position, and keyboard focus.
/// </summary>
/// <param name="Choices">The icon choices to render, each flagged with whether it is the selected icon.</param>
/// <param name="Template">The cell template resolving each choice to an <see cref="IconCellView"/>.</param>
[View]
public readonly partial record struct IconPickerView(
    IReadOnlyList<IconChoice> Choices,
    Func<IconChoice, IconCellView> Template)
{
    /// <summary>A vertically scrolling uniform grid of icon cells.</summary>
    public Ui Body => Overlay([
        ScrollView(
            ItemsRepeater(
                Choices,
                static c => c.Icon,
                Template,
                new UniformGridLayout
                {
                    ItemWidth = 44f,
                    ItemHeight = 44f,
                    ColumnSpacing = 8f,
                    RowSpacing = 8f,
                    ItemsStretch = UniformGridItemsStretch.Fill,
                }))
            .Vertical(ScrollMode.Auto)
            .HorizontalScrollBar(ScrollBarVisibility.Hidden)
            .Height(260f)
    ]);
}
