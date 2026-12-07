// Copyright (c) Richasy. All rights reserved.

using Sprout.Theming;

namespace Rodel.Timer.Theming;

/// <summary>An immutable palette and mode snapshot captured inside a reactive control body for pure view inputs.</summary>
/// <param name="Colors">The resolved semantic theme colors.</param>
/// <param name="Mode">The resolved theme mode.</param>
public readonly record struct TimerAppearance(ThemeColors Colors, ThemeMode Mode)
{
    /// <summary>Whether the resolved theme is dark.</summary>
    public bool IsDark => Mode == ThemeMode.Dark;

    /// <summary>Whether a Windows high-contrast theme is active.</summary>
    public bool IsHighContrast => Colors.HighContrast is not null;

    /// <summary>Captures the live theme inside a reactive control body or tracked item template.</summary>
    /// <returns>The immutable appearance snapshot.</returns>
    public static TimerAppearance Capture()
    {
        Theme theme = Theme.Resolve();
        return new(theme.Colors, theme.Mode);
    }
}
