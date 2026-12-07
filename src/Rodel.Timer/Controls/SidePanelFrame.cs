// Copyright (c) Richasy. All rights reserved.

using System.Numerics;

using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Animation;
using Sprout.Graphics;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Controls;

/// <summary>Shared timing and visual recipe for edge-docked side panels.</summary>
internal static class SidePanelCard
{
    /// <summary>Duration of the edge slide enter and exit animation.</summary>
    internal static readonly TimeSpan SlideDuration = TimeSpan.FromMilliseconds(250);

    /// <summary>Implicit slide transform transition.</summary>
    internal static TransformTransition SlideTransition { get; } = new(SlideDuration);

    /// <summary>Creates the flyout-elevation shadow for the active theme.</summary>
    internal static DropShadow Shadow(bool isDark) =>
        new(new Color(0, 0, 0, isDark ? (byte)66 : (byte)36), 6f, new Vector2(0f, 8f));
}

/// <summary>Pure sliding acrylic card view wrapping a panel content slot.</summary>
/// <param name="Layout">The resolved panel footprint and slide offset.</param>
/// <param name="IsShown">Whether the panel has settled on screen.</param>
/// <param name="Appearance">Captured theme appearance for the acrylic fill, border, and shadow.</param>
/// <param name="Content">The inner pane view (Folders or History).</param>
[View]
public readonly partial record struct SidePanelCardView(
    TimerSidePanelLayout Layout,
    bool IsShown,
    TimerAppearance Appearance,
    AnyView Content)
{
    /// <summary>The translated and faded acrylic surface wrapping <see cref="Content"/>.</summary>
    public Ui Body => Overlay([
        Transform(
            Opacity(
                Border(Content)
                    .Background(Brush.CreateAcrylic(AcrylicMaterial.Default(Appearance.IsDark)))
                    .BorderBrush(Brush.CreateSolid(Appearance.Colors.SurfaceStrokeColorFlyout))
                    .BorderThickness(1f)
                    .CornerRadius(TimerVisuals.Radius.Overlay)
                    .Shadow(SidePanelCard.Shadow(Appearance.IsDark))
                    .Width(Layout.Width)
                    .Height(Layout.Height))
                .Opacity(IsShown ? 1f : 0f)
                .OpacityTransition(OpacityTransition.Fast))
            .Translation(new Point(IsShown ? 0f : Layout.SlideOffset, 0f))
            .TransformTransition(SidePanelCard.SlideTransition)
    ]);
}

/// <summary>
/// Shared reactive sliding acrylic card frame for edge-docked side panels (Folders on the left, History on the right).
/// </summary>
public sealed partial class SidePanelFrame : Control
{
    private readonly PanelHost _host;
    private readonly TimerSidePanelSide _side;
    private readonly Func<AnyView> _buildContent;

    /// <summary>Creates a sliding acrylic panel frame hosting the view returned by <paramref name="buildContent"/>.</summary>
    /// <param name="host">The panel host providing layout metrics and visibility state.</param>
    /// <param name="side">The docked edge.</param>
    /// <param name="buildContent">Factory returning the inner pane view.</param>
    public SidePanelFrame(PanelHost host, TimerSidePanelSide side, Func<AnyView> buildContent)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
        _side = side;
        _buildContent = buildContent ?? throw new ArgumentNullException(nameof(buildContent));
    }

    /// <summary>The reactive sliding acrylic card hosting the inner pane.</summary>
    public Ui Body => Overlay([
        new SidePanelCardView(_host.ResolveLayout(_side), _host.IsShown, TimerAppearance.Capture(), _buildContent())
    ]);
}
