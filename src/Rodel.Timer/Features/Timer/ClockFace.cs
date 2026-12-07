// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Theming;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// Shared elapsed-time clock readout rendered as either a rolling animated counter or a static label.
/// </summary>
/// <param name="Elapsed">The elapsed duration formatted as <c>HH:MM:SS</c>.</param>
/// <param name="FontSize">The font size in effective pixels.</param>
/// <param name="AnimateClock">Whether digit changes animate with a rolling transition.</param>
/// <param name="Centered">
/// <see langword="true"/> for normal-stage bold centered typography; <see langword="false"/> for compact semi-bold
/// leading typography.
/// </param>
[View]
public readonly partial record struct ClockFace(
    TimeSpan Elapsed,
    float FontSize,
    bool AnimateClock,
    bool Centered)
{
    /// <summary>The rolling or still formatted clock text, forced left-to-right so <c>HH:MM:SS</c> digits never reverse in RTL.</summary>
    public Ui Body => Flow(
        FlowDirection.LeftToRight,
        Overlay([
            When(
                AnimateClock,
                AnimatedText(TimerFormat.Clock(Elapsed), ClockStyle),
                Text(TimerFormat.Clock(Elapsed), ClockStyle))
        ]));

    internal TextFormat ClockStyle => new(
        TextFormat.DefaultFontFamily,
        FontSize,
        Centered ? TextFormat.BoldWeight : TextFormat.SemiBoldWeight,
        Centered ? TextAlignment.Center : TextAlignment.Leading);
}

/// <summary>
/// The hero clock display for the normal stage: radial accent backlight, optional broken axis rule,
/// shared <see cref="ClockFace"/>, and the localized running/ready caption below it.
/// </summary>
/// <param name="Layout">Resolved normal-workspace metrics for glow, axis, and clock sizing.</param>
/// <param name="Appearance">Captured theme appearance used to build the glow and axis gradients.</param>
/// <param name="Clock">The shared clock readout view.</param>
/// <param name="IsRunning">Whether a timing session is currently running.</param>
[View]
public readonly partial record struct NormalClockBlockView(
    TimerNormalLayout Layout,
    TimerAppearance Appearance,
    ClockFace Clock,
    bool IsRunning)
{
    /// <summary>The backlit clock over the fading axis rule, followed by its centered status caption.</summary>
    public Ui Body => Column([
        Overlay([
            Rectangle(ClockGlowBrush(Appearance.Colors, Appearance.IsDark), new Size(Layout.GlowWidth, Layout.GlowHeight))
                .HAlign(HorizontalAlignment.Center)
                .VAlign(VerticalAlignment.Center),
            Rectangle(AxisFadeBrush(Appearance.Colors), new Size(Layout.AxisTotalWidth, 1f))
                .HAlign(HorizontalAlignment.Center)
                .VAlign(VerticalAlignment.Center)
                .Visible(Layout.ShowAxisDecoration),
            Clock.HAlign(HorizontalAlignment.Center).VAlign(VerticalAlignment.Center)
        ]).Padding(0f, -(Layout.GlowHeight - (Layout.ClockSize * 1.5f)) / 2f),
        Text(
            IsRunning ? Resources.TimerRunning : Resources.TimerReady,
            new TextFormat(TextFormat.DefaultFontFamily, 13f, TextFormat.NormalWeight, TextAlignment.Center))
            .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            .HAlign(HorizontalAlignment.Center)
    ]).Spacing(TimerVisuals.Spacing.Medium).HAlign(HorizontalAlignment.Center);

    /// <summary>
    /// The fading axis rule line behind the clock: a bounds-relative horizontal gradient that fades in from
    /// transparent, holds the subtle divider color, cuts to a transparent center gap for the digits, then mirrors on
    /// the far side.
    /// </summary>
    internal static Brush AxisFadeBrush(ThemeColors colors)
    {
        Color line = colors.DividerStrokeColorDefault;
        Color clear = line.MultiplyAlpha(0f);
        return Brush.CreateLinearRelative(
            new Point(0f, 0.5f),
            new Point(1f, 0.5f),
            [
                new GradientStop(0f, clear),
                new GradientStop(0.05f, line),
                new GradientStop(0.13f, line),
                new GradientStop(0.18f, clear),
                new GradientStop(0.82f, clear),
                new GradientStop(0.87f, line),
                new GradientStop(0.95f, line),
                new GradientStop(1f, clear),
            ]);
    }

    /// <summary>
    /// The soft radial backlight behind the clock: a theme-aware bounds-relative accent glow fading through a long
    /// diffuse tail to transparent.
    /// </summary>
    internal static Brush ClockGlowBrush(ThemeColors colors, bool dark)
    {
        Color accent = colors.AccentFillColorDefault;
        float peak = dark ? 0.24f : 0.40f;
        return Brush.CreateRadialRelative(
            new Point(0.5f, 0.5f),
            0.5f,
            0.5f,
            [
                new GradientStop(0f, accent.MultiplyAlpha(peak)),
                new GradientStop(0.26f, accent.MultiplyAlpha(peak * 0.62f)),
                new GradientStop(0.56f, accent.MultiplyAlpha(peak * 0.24f)),
                new GradientStop(0.82f, accent.MultiplyAlpha(peak * 0.07f)),
                new GradientStop(1f, accent.MultiplyAlpha(0f)),
            ]);
    }
}
