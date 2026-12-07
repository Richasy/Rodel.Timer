// Copyright (c) Richasy. All rights reserved.

using System.Globalization;

using Rodel.Timer.AppData;
using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Localization;
using Sprout.Theming;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Single owner for applying presentation preferences (language, theme, font family, backdrop, and layout mode)
/// to the live window and persisting user-initiated changes to <see cref="TimerAppStore"/>.
/// </summary>
public sealed class WindowPreferences
{
    private readonly WindowSession _session;
    private readonly TimerAppStore _store;
    private readonly Action _onLayoutChanging;

    /// <summary>Creates the preference applier for the product window.</summary>
    /// <param name="session">The window session hosting the native window and backdrop.</param>
    /// <param name="store">The reactive application store.</param>
    /// <param name="onLayoutChanging">Called before switching shell layout modes (e.g., to dismiss open panels).</param>
    public WindowPreferences(WindowSession session, TimerAppStore store, Action onLayoutChanging)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _onLayoutChanging = onLayoutChanging ?? throw new ArgumentNullException(nameof(onLayoutChanging));
    }

    /// <summary>
    /// Gets the reactive formatting culture derived from <see cref="Localizer.CurrentLanguage"/>.
    /// Reading this inside a control body or item template subscribes to live language changes.
    /// </summary>
    public static CultureInfo FormatCulture
    {
        get
        {
            string language = Localizer.CurrentLanguage;
            try
            {
                return CultureInfo.GetCultureInfo(language);
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.CurrentCulture;
            }
        }
    }

    /// <summary>
    /// Resolves and applies the startup UI language before the first window opens so the initial frame renders
    /// in the right language and flow direction without flashing.
    /// </summary>
    /// <returns>The effective concrete startup language tag.</returns>
    public static string ApplyStartupLanguage()
    {
        string preference = StartupLanguagePreference.Read(AppDataPaths.TimerDataFile())
            ?? TimerPreferences.SystemLanguage;
        string effective = LanguageResolver.ResolveEffective(preference, ResolveOsCulture());
        Localizer.CurrentLanguage = effective;
        return effective;
    }

    /// <summary>
    /// Reads the OS preferred UI language from <see cref="Application.SystemLanguage"/> when running,
    /// falling back to <see cref="CultureInfo.CurrentUICulture"/> in headless environments.
    /// </summary>
    /// <returns>The OS UI culture.</returns>
    public static CultureInfo ResolveOsCulture()
    {
        try
        {
            string tag = Application.Current.SystemLanguage;
            if (!string.IsNullOrWhiteSpace(tag))
            {
                return CultureInfo.GetCultureInfo(tag);
            }
        }
        catch (Exception exception)
            when (exception is InvalidOperationException or CultureNotFoundException)
        {
        }

        return CultureInfo.CurrentUICulture;
    }

    /// <summary>Applies all loaded preferences to the window without writing back to the store.</summary>
    /// <param name="preferences">The persisted preferences to apply.</param>
    public void ApplyLoaded(TimerPreferences preferences)
    {
        ArgumentNullException.ThrowIfNull(preferences);
        ApplyLanguageCore(preferences.Language);
        ApplyThemeCore(preferences.Theme);
        ApplyFontFamilyCore(preferences.FontFamily);
        ApplyBackgroundCore(preferences.Background);
    }

    /// <summary>Persists and applies a theme preference.</summary>
    /// <param name="theme">The chosen theme mode.</param>
    public void ApplyTheme(TimerThemeMode theme)
    {
        _store.UpdateTheme(theme);
        ApplyThemeCore(theme);
    }

    /// <summary>Persists and applies a window backdrop preference.</summary>
    /// <param name="background">The chosen background mode.</param>
    public void ApplyBackground(TimerBackgroundMode background)
    {
        _store.UpdateBackground(background);
        ApplyBackgroundCore(background);
    }

    /// <summary>Persists and applies the window default font family.</summary>
    /// <param name="fontFamily">The chosen font family.</param>
    public void ApplyFontFamily(string fontFamily)
    {
        _store.UpdateFontFamily(fontFamily);
        ApplyFontFamilyCore(fontFamily);
    }

    /// <summary>Persists and applies a language preference.</summary>
    /// <param name="language">The supported language tag or follow-system sentinel.</param>
    public void ApplyLanguage(string language)
    {
        _store.UpdateLanguage(language);
        ApplyLanguageCore(language);
    }

    /// <summary>Persists a layout mode change after closing any active side panel.</summary>
    /// <param name="layoutMode">The chosen layout mode.</param>
    public void ApplyLayoutMode(TimerLayoutMode layoutMode)
    {
        _onLayoutChanging();
        _store.UpdateLayoutMode(layoutMode);
    }

    /// <summary>Re-resolves the active language on an OS language change when following the system.</summary>
    public void OnSystemLanguageChanged()
    {
        string preference = _store.Bootstrap.IsSuccess
            ? _store.Preferences.Language
            : StartupLanguagePreference.Read(AppDataPaths.TimerDataFile()) ?? TimerPreferences.SystemLanguage;

        if (LanguageResolver.IsFollowSystem(preference))
        {
            ApplyLanguageCore(TimerPreferences.SystemLanguage);
        }
    }

    /// <summary>Updates the native window caption to match the active language.</summary>
    public void SyncWindowTitle() => _session.Window.Title = Resources.AppName;

    private void ApplyLanguageCore(string preferenceLanguage)
    {
        string effective = LanguageResolver.ResolveEffective(preferenceLanguage, ResolveOsCulture());
        _session.Window.FlowDirection = LanguageResolver.IsRightToLeft(effective)
            ? Sprout.Graphics.FlowDirection.RightToLeft
            : Sprout.Graphics.FlowDirection.LeftToRight;
        Localizer.CurrentLanguage = effective;
        SyncWindowTitle();
    }

    private void ApplyThemeCore(TimerThemeMode theme) =>
        _session.Window.RequestedTheme = theme switch
        {
            TimerThemeMode.Light => ThemeRequest.Light,
            TimerThemeMode.Dark => ThemeRequest.Dark,
            _ => null,
        };

    private void ApplyFontFamilyCore(string fontFamily) =>
        _session.Window.DefaultFontFamilyOverride = fontFamily;

    private void ApplyBackgroundCore(TimerBackgroundMode background) =>
        _session.Background.Apply(background);
}
