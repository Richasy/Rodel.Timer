// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// The folder name and running-state caption shown above the clock in Balanced and Wide compact layouts.
/// </summary>
/// <param name="FolderName">The active folder name.</param>
/// <param name="IsRunning">Whether a timing session is currently running.</param>
/// <param name="ClockSize">The compact clock font size used to proportion the status caption.</param>
[View]
public readonly partial record struct CompactContextView(
    string FolderName,
    bool IsRunning,
    float ClockSize)
{
    /// <summary>The muted folder label over the localized running/ready state.</summary>
    public Ui Body => Column([
        Text(
            FolderName,
            new TextFormat(TextFormat.DefaultFontFamily, 9f, TextFormat.SemiBoldWeight))
            .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary)),
        Text(
            IsRunning ? Resources.TimerRunning : Resources.TimerReady,
            new TextFormat(TextFormat.DefaultFontFamily, MathF.Max(11f, ClockSize * 0.3f), TextFormat.SemiBoldWeight))
    ]).Spacing(2f);
}

/// <summary>
/// Adaptive compact-overlay workspace: one stable two-column grid whose tracks adapt across Tight, Balanced, and Wide
/// states while keeping the shared <see cref="ClockFace"/> and <see cref="StartStopButton"/> identity intact.
/// </summary>
/// <param name="Layout">Resolved compact-overlay layout metrics.</param>
/// <param name="Context">The optional folder/status context block mounted in Balanced and Wide modes.</param>
/// <param name="Clock">The shared clock readout view.</param>
/// <param name="PrimaryAction">The circular accent start/stop button.</param>
[View]
public readonly partial record struct CompactTimerView(
    TimerCompactLayout Layout,
    CompactContextView Context,
    ClockFace Clock,
    StartStopButton PrimaryAction)
{
    internal static readonly GridLength[] Columns = [GridLength.Star(1f), GridLength.Auto];
    internal static readonly GridLength[] TightRows = [GridLength.Auto];
    internal static readonly GridLength[] DetailedRows = [GridLength.Auto, GridLength.Auto];

    /// <summary>The capped compact-overlay content band over one adaptive two-column grid.</summary>
    public Ui Body => Overlay([
        Grid(
            Columns,
            RowTracks,
            [
                When(Layout.ShowContext, Context).Cell(0, 0),
                Clock.HAlign(HorizontalAlignment.Left).VAlign(VerticalAlignment.Center).Cell(0, ClockRow),
                PrimaryAction.HAlign(HorizontalAlignment.Right).VAlign(VerticalAlignment.Center).Cell(1, 0, rowSpan: ActionRowSpan)
            ])
            .ColumnSpacing(Layout.ColumnGap)
            .RowSpacing(2f)
            .Padding(Layout.HorizontalPadding, 0f)
            .VAlign(VerticalAlignment.Center)
    ]).Padding(Layout.OuterHorizontalPadding, 8f);

    internal GridLength[] RowTracks =>
        Layout.ShowContext ? DetailedRows : TightRows;

    internal int ClockRow => Layout.ShowContext ? 1 : 0;

    internal int ActionRowSpan => Layout.ShowContext ? 2 : 1;
}
