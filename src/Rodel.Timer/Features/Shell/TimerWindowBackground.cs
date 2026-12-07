// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Settings;

using Sprout;
using Sprout.Graphics;
using Sprout.Theming;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Owns the window's backdrop material and applies persisted background modes without leaking compositor details.
/// </summary>
public sealed class TimerWindowBackground
{
    private readonly Window _window;
    private readonly WindowBackdropMaterial _acrylicThin;

    /// <summary>Creates the background owner for <paramref name="window"/>.</summary>
    /// <param name="window">The product window.</param>
    public TimerWindowBackground(Window window)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _acrylicThin = WindowBackdropMaterial.Custom(ResolveAcrylicThin);
    }

    /// <summary>Whether the requested backdrop is currently showing its opaque fallback.</summary>
    public bool IsFallback => !_window.IsBackdropActive;

    /// <summary>Applies <paramref name="mode"/> live to the window.</summary>
    /// <param name="mode">The persisted background choice.</param>
    public void Apply(TimerBackgroundMode mode)
    {
        switch (mode)
        {
            case TimerBackgroundMode.Mica:
                ApplySystemBackdrop(SystemBackdrop.Mica);
                break;
            case TimerBackgroundMode.MicaAlt:
                ApplySystemBackdrop(SystemBackdrop.MicaAlt);
                break;
            case TimerBackgroundMode.Acrylic:
                ApplySystemBackdrop(SystemBackdrop.Acrylic);
                break;
            case TimerBackgroundMode.AcrylicThin:
                ApplyMaterial(_acrylicThin);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    private AcrylicMaterial ResolveAcrylicThin(ThemeMode mode) =>
        AcrylicMaterial.Thin(mode == ThemeMode.Dark) with
        {
            FallbackColor = _window.Theme.Colors.SolidBackgroundFillColorBase with { A = byte.MaxValue },
        };

    private void ApplyMaterial(WindowBackdropMaterial material)
    {
        _window.BackdropMaterial = material;
        _window.SystemBackdrop = SystemBackdrop.None;
    }

    private void ApplySystemBackdrop(SystemBackdrop backdrop)
    {
        _window.SystemBackdrop = backdrop;
        _window.BackdropMaterial = null;
    }
}
