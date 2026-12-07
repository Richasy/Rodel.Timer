// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Layout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// The open-canvas normal timer stage: backlit clock block, centered session title editor, and circular primary action.
/// </summary>
/// <param name="Layout">Resolved normal-workspace metrics controlling stage vertical padding.</param>
/// <param name="ClockBlock">The backlit hero clock and status caption.</param>
/// <param name="TitleField">The centered session title text box.</param>
/// <param name="PrimaryAction">The circular start/stop button and action caption.</param>
[View]
public readonly partial record struct NormalTimerStageView(
    TimerNormalLayout Layout,
    NormalClockBlockView ClockBlock,
    SessionTitleField TitleField,
    StartStopButton PrimaryAction)
{
    /// <summary>The centered stage arranged directly on the window canvas.</summary>
    public Ui Body => Overlay([
        Column([
            ClockBlock,
            TitleField,
            PrimaryAction.HAlign(HorizontalAlignment.Center)
        ]).Spacing(TimerVisuals.Spacing.Medium).HAlign(HorizontalAlignment.Center).VAlign(VerticalAlignment.Center)
    ]).Padding(TimerVisuals.Spacing.XLarge, Layout.StageVerticalPadding);
}
