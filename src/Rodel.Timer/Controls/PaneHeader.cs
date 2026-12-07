// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Theming;

using Sprout;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Controls;

/// <summary>
/// A standard pane section header (title + muted subtitle) over a horizontal divider.
/// </summary>
/// <param name="Title">The section heading.</param>
/// <param name="Subtitle">The secondary context line.</param>
[View]
public readonly partial record struct PaneHeader(string Title, string Subtitle)
{
    /// <summary>The padded heading block over a full-width horizontal divider.</summary>
    public Ui Body => Column([
        Column([
            Text(Title, TimerVisuals.TextFormats.SectionHeading),
            Text(Subtitle, TimerVisuals.TextFormats.RowDetail)
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
        ]).Spacing(2f).Padding(16f, 13f, 14f, 11f),
        Divider.Horizontal()
    ]).Spacing(0f);
}

/// <summary>
/// A pane section header with a trailing icon action button over a horizontal divider.
/// </summary>
/// <param name="Title">The section heading.</param>
/// <param name="Subtitle">The secondary context line.</param>
/// <param name="Action">The trailing icon action button.</param>
[View]
public readonly partial record struct ActionPaneHeader(
    string Title,
    string Subtitle,
    IconActionButton Action)
{
    /// <summary>The padded heading row with trailing command over a full-width horizontal divider.</summary>
    public Ui Body => Column([
        Row([
            Column([
                Text(Title, TimerVisuals.TextFormats.SectionHeading),
                Text(Subtitle, TimerVisuals.TextFormats.RowDetail)
                    .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            ]).Spacing(2f).VAlign(VerticalAlignment.Center).Weight(1f),
            Action
        ]).Spacing(TimerVisuals.Spacing.Small).Padding(16f, 13f, 14f, 11f),
        Divider.Horizontal()
    ]).Spacing(0f);
}
