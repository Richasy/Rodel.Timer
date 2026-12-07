// Copyright (c) Richasy. All rights reserved.

using Sprout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// The open normal workspace combining the centered <see cref="NormalTimerStageView"/> and the full-width
/// <see cref="NormalTimerFooterView"/>.
/// </summary>
/// <param name="Stage">The open-canvas timer stage.</param>
/// <param name="Footer">The full-width status and side-panel command footer.</param>
[View]
public readonly partial record struct NormalTimerView(
    NormalTimerStageView Stage,
    NormalTimerFooterView Footer)
{
    /// <summary>The open timer stage over the keyed full-width footer.</summary>
    /// <remarks>
    /// The footer is keyed on mount-only layout metrics (side-panel command visibility and vertical padding) so
    /// switching layout modes or crossing the short-window breakpoint remounts it with the exact gutter and definite
    /// height measured by <see cref="Presentation.TimerSidePanelLayoutResolver"/>.
    /// </remarks>
    public Ui Body => Column([
        Stage.Weight(1f),
        Keyed(
            (Footer.PanelActions.Show, Footer.Layout.FooterVerticalPadding),
            Footer)
    ]);
}
