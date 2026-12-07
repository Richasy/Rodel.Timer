// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.AppData;
using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Reactive;
using Sprout.Semantics;
using Sprout.Theming;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Owns window-level reactive state (viewport size, presenter mode, pin/maximize state, save-error status)
/// and coordinates native window commands without coupling features to a monolithic root control.
/// </summary>
[Store]
public sealed partial class WindowSession
{
    private readonly Window _window;
    private readonly TimerWindowBackground _background;

    /// <summary>Creates the window session bound to <paramref name="window"/>.</summary>
    /// <param name="window">The hosting product window.</param>
    public WindowSession(Window window)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _background = new TimerWindowBackground(window);
        ViewportWidth = 1100d;
        ViewportHeight = 720d;
        IsWindowMaximized = window.State == WindowState.Maximized;
        SaveErrorMessage = string.Empty;
    }

    /// <summary>The hosting product window.</summary>
    public Window Window => _window;

    /// <summary>The window backdrop material owner.</summary>
    public TimerWindowBackground Background => _background;

    /// <summary>The current client width in effective pixels.</summary>
    public partial double ViewportWidth { get; private set; }

    /// <summary>The current client height in effective pixels.</summary>
    public partial double ViewportHeight { get; private set; }

    /// <summary>Whether the window is currently in the compact overlay presenter.</summary>
    public partial bool IsCompactPresenter { get; private set; }

    /// <summary>Whether the full timer window is pinned above other windows.</summary>
    public partial bool IsWindowPinned { get; private set; }

    /// <summary>Whether the overlapped window is currently maximized.</summary>
    public partial bool IsWindowMaximized { get; private set; }

    /// <summary>A blocking save-failure message, or <see cref="string.Empty"/> when none is active.</summary>
    public partial string SaveErrorMessage { get; private set; }

    /// <summary>Raised when the window enters the compact overlay presenter.</summary>
    public event Action? CompactEntered;

    /// <summary>Whether the requested backdrop is currently showing its opaque policy fallback.</summary>
    public bool IsBackgroundFallback
    {
        get
        {
            _ = MaterialPolicy.Current.System;
            return _background.IsFallback;
        }
    }

    /// <summary>Formats the localized background status text for <paramref name="mode"/>.</summary>
    /// <param name="mode">The persisted background preference.</param>
    /// <returns>The localized material name and active/fallback status.</returns>
    public string FormatBackgroundStatus(TimerBackgroundMode mode)
    {
        _ = MaterialPolicy.Current.System;
        string background = mode switch
        {
            TimerBackgroundMode.Mica => Resources.BackgroundStatusMica,
            TimerBackgroundMode.MicaAlt => Resources.BackgroundStatusMicaAlt,
            TimerBackgroundMode.Acrylic => Resources.BackgroundStatusAcrylic,
            TimerBackgroundMode.AcrylicThin => Resources.BackgroundStatusAcrylicThin,
            _ => throw new InvalidOperationException("The persisted background mode is not supported."),
        };
        string state = _background.IsFallback
            ? Resources.BackgroundStatusFallback
            : Resources.BackgroundStatusActive;
        return $"{background} \u00B7 {state}";
    }

    /// <summary>Updates the effective-pixel viewport size.</summary>
    /// <param name="width">The client width.</param>
    /// <param name="height">The client height.</param>
    public void SetViewportSize(double width, double height)
    {
        ViewportWidth = width;
        ViewportHeight = height;
    }

    /// <summary>Records whether the compact overlay presenter is active and synchronizes the title bar height.</summary>
    /// <param name="isCompact">Whether the compact overlay presenter is active.</param>
    public void SetCompactPresenter(bool isCompact)
    {
        IsCompactPresenter = isCompact;
        if (isCompact)
        {
            CompactEntered?.Invoke();
        }

        _window.TitleBarHeight = isCompact ? TitleBarHeight.Standard : TitleBarHeight.Tall;
    }

    /// <summary>Records whether the overlapped window is currently maximized.</summary>
    /// <param name="isMaximized">Whether the window is maximized.</param>
    public void SetWindowMaximized(bool isMaximized) => IsWindowMaximized = isMaximized;

    /// <summary>Applies or removes full-window always-on-top pinning.</summary>
    /// <param name="isPinned">The controlled two-state value emitted by the title-bar toggle.</param>
    public void SetWindowPinned(bool? isPinned)
    {
        bool pin = isPinned ?? throw new ArgumentNullException(nameof(isPinned));
        if (_window.Presenter is not OverlappedPresenter presenter)
        {
            throw new InvalidOperationException("Window pinning is only available in the overlapped presenter.");
        }

        TimerWindowPinBehavior behavior = TimerWindowPinPolicy.Resolve(pin, IsWindowMaximized);
        presenter.IsResizable = behavior.IsResizable;
        presenter.IsMaximizable = behavior.IsMaximizable;
        presenter.IsAlwaysOnTop = behavior.IsAlwaysOnTop;
        IsWindowPinned = pin;
    }

    /// <summary>Toggles between overlapped and compact overlay presenters while preserving mode-specific bounds.</summary>
    public void ToggleCompact()
    {
        if (IsCompactPresenter)
        {
            WindowPlacementCoordinator.SaveCurrent(_window);
            _window.SetPresenter(WindowPresenterKind.Overlapped);
            return;
        }

        WindowPlacementCoordinator.SaveCurrent(_window);
        CompactOverlayPresenter presenter = CompactOverlayPresenter.Create();
        presenter.InitialSize = TimerCompactLayoutResolver.DefaultInitialSize;
        presenter.MinSize = TimerCompactLayoutResolver.MinimumClientSize;
        presenter.MaxSize = TimerCompactLayoutResolver.MaximumClientSize;
        _window.SetPresenter(presenter);
        WindowPlacementCoordinator.Restore(_window, TimerWindowPlacementMode.CompactOverlay);
    }

    /// <summary>Displays a blocking save-failure message.</summary>
    /// <param name="message">The failure message.</param>
    public void ShowSaveError(string message) => SaveErrorMessage = message;

    /// <summary>Clears any active blocking save-failure message.</summary>
    public void ClearSaveError() => SaveErrorMessage = string.Empty;

    /// <summary>Announces a localized message to assistive technology.</summary>
    /// <param name="message">The message to announce.</param>
    public void Announce(string message) =>
        _window.Announce(message, AutomationNotificationKind.ActionCompleted);
}
