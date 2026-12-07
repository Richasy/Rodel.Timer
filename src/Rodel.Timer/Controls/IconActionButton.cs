// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Controls;

/// <summary>
/// A reusable subtle icon-only command button with centered glyph, tooltip, optional access key, and UIA metadata.
/// </summary>
/// <param name="Symbol">The Fluent glyph to paint.</param>
/// <param name="OnClick">The command invoked on click or keyboard activation.</param>
/// <param name="ToolTip">The tooltip text shown on hover.</param>
/// <param name="Automation">The UI Automation identity and optional access key.</param>
/// <param name="Size">The square footprint in effective pixels.</param>
[View]
public readonly partial record struct IconActionButton(
    FluentSymbol Symbol,
    Action OnClick,
    string ToolTip,
    AutomationInfo Automation,
    float Size = TimerVisuals.Height.Icon)
{
    /// <summary>The subtle square icon button.</summary>
    public Ui Body => Overlay([
        Button(
            Icon.Fluent(Symbol, FluentIconVariant.Regular, GlyphSize),
            OnClick,
            TimerVisuals.GhostPalette)
            .Style(TimerVisuals.Buttons.Icon)
            .Width(Size)
            .Height(Size)
            .VAlign(VerticalAlignment.Center)
            .AccessKey(Automation.AccessKey!)
            .ToolTip(ToolTip)
            .Automation(Automation)
    ]);

    internal float GlyphSize =>
        Size <= TimerVisuals.Height.CompactIcon ? TimerVisuals.IconSize.Small : TimerVisuals.IconSize.Medium;
}
