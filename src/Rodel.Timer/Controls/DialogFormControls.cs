// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Theming;

using Sprout;
using Sprout.Graphics;
using Sprout.Reconcile;

using static Sprout.Markup;

namespace Rodel.Timer.Controls;

/// <summary>A secondary form field label used inside dialogs.</summary>
/// <param name="Label">The localized field caption.</param>
[View]
public readonly partial record struct DialogFieldLabel(string Label)
{
    /// <summary>The muted form label.</summary>
    public Ui Body => Text(Label, TimerVisuals.TextFormats.FieldLabel)
        .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary));
}

/// <summary>A single key/value row inside a read-only dialog summary card.</summary>
/// <param name="Label">The muted metadata label.</param>
/// <param name="Value">The emphasized metadata value.</param>
[View]
public readonly partial record struct MetadataRowView(string Label, string Value)
{
    /// <summary>A two-column row with leading muted label and trailing emphasized value.</summary>
    public Ui Body => Row([
        Text(Label, TimerVisuals.TextFormats.FieldLabel)
            .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary))
            .Weight(1f),
        Text(Value, TimerVisuals.TextFormats.FieldValue)
    ]).Spacing(TimerVisuals.Spacing.Medium);
}
