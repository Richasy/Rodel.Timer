// Copyright (c) Richasy. All rights reserved.

using Sprout;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Full-surface loading overlay shown while workspace bootstrap is in flight.
/// </summary>
[View]
public readonly partial record struct TimerLoadingView
{
    /// <summary>Centered indeterminate progress ring over a localized status caption.</summary>
    public Ui Body => Overlay([
        Column([
            ProgressRing(new Size(48f, 48f)).Indeterminate().Active(),
            Text(
                Resources.PreparingData,
                new TextFormat(TextFormat.DefaultFontFamily, 14f, TextFormat.NormalWeight))
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
        ]).Spacing(16f).HAlign(HorizontalAlignment.Center).VAlign(VerticalAlignment.Center)
    ]).Background(Brush.Theme(ThemeColorToken.SolidBackgroundFillColorBase));
}
