// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Controls;

/// <summary>
/// The shared two-line list row content (leading glyph tile + title + secondary detail) used by folder and history rows.
/// Selection, focus, context menus, and UIA live on the enclosing <c>ItemsView</c> container.
/// </summary>
/// <param name="Symbol">The Fluent glyph shown inside the leading tile.</param>
/// <param name="Title">The primary row label.</param>
/// <param name="Detail">The secondary metadata line.</param>
/// <param name="Appearance">The captured theme appearance for the translucent tile tint.</param>
/// <param name="InsetForSelection">Whether to add extra leading padding to clear the single-select pill indicator.</param>
[View]
public readonly partial record struct ListRowTile(
    FluentSymbol Symbol,
    string Title,
    string Detail,
    TimerAppearance Appearance,
    bool InsetForSelection)
{
    /// <summary>The transparent row content inset appropriately for its list container.</summary>
    public Ui Body => Border(
        Row([
            Border(
                Icon.Fluent(
                    Symbol,
                    FluentIconVariant.Regular,
                    TimerVisuals.IconSize.Medium,
                    Brush.Theme(ThemeColorToken.AccentTextFillColorPrimary))
                    .HAlign(HorizontalAlignment.Center)
                    .VAlign(VerticalAlignment.Center))
                .Background(TileBrush)
                .CornerRadius(TimerVisuals.Radius.App)
                .Width(TimerVisuals.IconSize.Tile)
                .Height(TimerVisuals.IconSize.Tile),
            Column([
                Text(Title, TimerVisuals.TextFormats.RowTitle),
                Text(Detail, TimerVisuals.TextFormats.RowDetail)
                    .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            ]).Spacing(2f).VAlign(VerticalAlignment.Center).Weight(1f)
        ]).Spacing(10f).VAlign(VerticalAlignment.Center))
        .Padding(LeadingPadding, 7f, 7f, 7f);

    internal float LeadingPadding => InsetForSelection ? 16f : 9f;

    internal Brush TileBrush => Brush.CreateSolid(
        Appearance.IsHighContrast
            ? Appearance.Colors.ControlFillColorDefault
            : Appearance.Colors.AccentFillColorDefault.MultiplyAlpha(0.14f));
}
