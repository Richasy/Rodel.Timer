// Copyright (c) Richasy. All rights reserved.

using Sprout.Graphics;
using Sprout.Input;
using Sprout.Reconcile;
using Sprout.Styling;

namespace Rodel.Timer.Theming;

/// <summary>
/// App-local visual tokens and paint-time theme-token palettes for Rodel Timer.
/// </summary>
internal static class TimerVisuals
{
    private static readonly ToggleButtonStatePalette GhostToggleUnchecked = new(
        new ToggleButtonVisualState(
            ThemeColorToken.SubtleFillColorTransparent,
            ThemeColorToken.TextFillColorPrimary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ToggleButtonVisualState(
            ThemeColorToken.SubtleFillColorSecondary,
            ThemeColorToken.TextFillColorPrimary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ToggleButtonVisualState(
            ThemeColorToken.SubtleFillColorTertiary,
            ThemeColorToken.TextFillColorSecondary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ToggleButtonVisualState(
            ThemeColorToken.SubtleFillColorDisabled,
            ThemeColorToken.TextFillColorDisabled,
            ThemeColorToken.SubtleFillColorTransparent));

    /// <summary>Paint-time subtle/ghost button palette that follows Light, Dark, and High Contrast without rebuilds.</summary>
    internal static readonly ButtonPalette GhostPalette = new(
        new ButtonVisualState(
            ThemeColorToken.SubtleFillColorTransparent,
            ThemeColorToken.TextFillColorPrimary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ButtonVisualState(
            ThemeColorToken.SubtleFillColorSecondary,
            ThemeColorToken.TextFillColorPrimary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ButtonVisualState(
            ThemeColorToken.SubtleFillColorTertiary,
            ThemeColorToken.TextFillColorSecondary,
            ThemeColorToken.SubtleFillColorTransparent),
        new ButtonVisualState(
            ThemeColorToken.SubtleFillColorDisabled,
            ThemeColorToken.TextFillColorDisabled,
            ThemeColorToken.SubtleFillColorTransparent));

    /// <summary>Paint-time subtle toggle palette with transparent unchecked chrome and standard accent checked chrome.</summary>
    internal static readonly ToggleButtonPalette GhostTogglePalette = ToggleButtonPalette.Default with
    {
        Unchecked = GhostToggleUnchecked,
        Indeterminate = GhostToggleUnchecked,
    };

    /// <summary>Spacing rhythm tokens in effective pixels.</summary>
    internal static class Spacing
    {
        internal const float XSmall = 4f;
        internal const float Small = 8f;
        internal const float Medium = 12f;
        internal const float Large = 16f;
        internal const float XLarge = 24f;
        internal const float XXLarge = 32f;
    }

    /// <summary>Corner-radius tokens in effective pixels.</summary>
    internal static class Radius
    {
        internal const float App = 4f;
        internal const float Control = 8f;
        internal const float Overlay = 8f;
    }

    /// <summary>Standard control heights in effective pixels.</summary>
    internal static class Height
    {
        internal const float CompactIcon = 28f;
        internal const float Icon = 36f;
        internal const float PrimaryAction = 64f;
    }

    /// <summary>Icon glyph and tile sizes in effective pixels.</summary>
    internal static class IconSize
    {
        internal const float Small = 16f;
        internal const float Medium = 20f;
        internal const float Large = 24f;
        internal const float Tile = 36f;
    }

    /// <summary>Layout max-width constraints in effective pixels.</summary>
    internal static class MaxWidth
    {
        internal const float SessionField = 500f;
        internal const float Dialog = 500f;
        internal const float FolderDialog = 440f;
        internal const float Caption = 360f;
    }

    /// <summary>Fixed virtualized row extents in effective pixels.</summary>
    internal static class Row
    {
        internal const float Folder = 50f;
        internal const float History = 50f;
    }

    /// <summary>Shared text formats used across shell, panes, and dialogs.</summary>
    internal static class TextFormats
    {
        internal static readonly TextFormat SectionHeading = new(TextFormat.DefaultFontFamily, 14f, TextFormat.SemiBoldWeight);
        internal static readonly TextFormat RowTitle = new(TextFormat.DefaultFontFamily, 13f, TextFormat.SemiBoldWeight);
        internal static readonly TextFormat RowDetail = new(TextFormat.DefaultFontFamily, 11f, TextFormat.NormalWeight);
        internal static readonly TextFormat FieldLabel = new(TextFormat.DefaultFontFamily, 12f, TextFormat.NormalWeight);
        internal static readonly TextFormat FieldValue = new(TextFormat.DefaultFontFamily, 14f, TextFormat.SemiBoldWeight);
        internal static readonly TextFormat DialogBody = new(TextFormat.DefaultFontFamily, 14f, TextFormat.NormalWeight, TextAlignment.Leading, TextWrapping.Wrap);
    }

    /// <summary>Named button styles applied via <c>.Style(...)</c>.</summary>
    internal static class Buttons
    {
        internal static readonly ButtonStyle Icon = default(ButtonStyle).Padding(0f).CornerRadius(Radius.Control);
        internal static readonly ButtonStyle PrimaryAction = default(ButtonStyle).Padding(0f).CornerRadius(Height.PrimaryAction / 2f);
    }

    /// <summary>Named toggle-button styles applied via <c>.Style(...)</c>.</summary>
    internal static class ToggleButtons
    {
        internal static readonly ToggleButtonStyle Icon = default(ToggleButtonStyle).Padding(0f).CornerRadius(Radius.Control);
    }
}
