// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Settings;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Settings;

/// <summary>
/// The live content of the settings dialog — appearance, focus, regional, and about settings. Every change
/// applies immediately to <see cref="TimerAppStore"/> and <see cref="WindowPreferences"/>, and every editor reads
/// its current selection directly from the reactive store without shadow state.
/// </summary>
public sealed partial class SettingsControl : Control
{
    // Keep each settings row in its horizontal layout (content on the right) at the dialog's ~500 epx content width:
    // the card's inner width there (500 - 2*16 padding = 468) sits just under SettingsCard's default 476 wrap
    // threshold, which would otherwise push the editor below the header. Lowering the threshold pins the mature
    // right-aligned layout while still wrapping if the dialog is ever made much narrower.
    internal const float CardWrapThreshold = 360f;

    // Every settings combo box sizes to its own selected item, bounded to a shared [min, max] band so the column
    // stays tidy without trimming typical font names like "Microsoft YaHei UI".
    internal const float SettingsEditorMinWidth = 120f;
    internal const float SettingsEditorMaxWidth = 300f;

    // The daily-target NumberBox stretches rather than sizing to a selected item, so it gets a tight fixed width.
    internal const float SettingsNumberBoxWidth = 150f;

    private readonly TimerAppStore _store;
    private readonly WindowPreferences _preferences;
    private readonly IReadOnlyList<FontChoice> _fonts;
    private readonly string[] _fontNames;
    private readonly Action _onLanguageChanged;
    private readonly Action<int> _onThemeChanged;
    private readonly Action<int> _onBackgroundChanged;
    private readonly Action<int> _onLayoutChanged;
    private readonly Action<bool> _onClockAnimationChanged;
    private readonly Action<int> _onFontChanged;
    private readonly Action<NumberBoxValueChangedEventArgs> _onTargetChanged;
    private readonly Action<int> _onLanguageSelected;

    /// <summary>Creates the live settings content bound to the store and window preference applier.</summary>
    /// <param name="store">The reactive application store owning persisted preferences.</param>
    /// <param name="preferences">The window preference applier that persists and applies live presentation settings.</param>
    /// <param name="fonts">The available UI font choices shown in the font picker.</param>
    /// <param name="onLanguageChanged">
    /// Invoked after a live in-dialog language switch so the host dialog can relabel its chrome in the new language.
    /// </param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public SettingsControl(
        TimerAppStore store,
        WindowPreferences preferences,
        IReadOnlyList<FontChoice> fonts,
        Action onLanguageChanged)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        _fonts = fonts ?? throw new ArgumentNullException(nameof(fonts));
        _onLanguageChanged = onLanguageChanged ?? throw new ArgumentNullException(nameof(onLanguageChanged));
        _fontNames = [.. _fonts.Select(static font => font.DisplayName)];
        _onThemeChanged = OnThemeChanged;
        _onBackgroundChanged = OnBackgroundChanged;
        _onLayoutChanged = OnLayoutChanged;
        _onClockAnimationChanged = OnClockAnimationChanged;
        _onFontChanged = OnFontChanged;
        _onTargetChanged = OnTargetChanged;
        _onLanguageSelected = OnLanguageChanged;
    }

    // Resources is generated in the same compilation. The explicit string casts below select Description(string)
    // before those accessors exist, so the DSL can retain and update each SettingsCard fluent chain.
    /// <summary>Appearance, Focus, Regional, and About cards in reading order.</summary>
    public Ui Body => Column([
        SettingsCard(
            Resources.Theme,
            ComboBox([Resources.ThemeSystem, Resources.ThemeLight, Resources.ThemeDark])
                .SelectedIndex(ThemeIndex)
                .OnSelectionChanged(_onThemeChanged)
                .FaceplateSizing(ComboBoxFaceplateSizing.SelectedItem)
                .Automation(ThemeAutomation)
                .LayoutBox(minWidth: SettingsEditorMinWidth, maxWidth: SettingsEditorMaxWidth))
            .Description((string)Resources.ThemeDescription)
            .Icon(new FluentIcon(FluentSymbol.WeatherMoon))
            .WrapThreshold(CardWrapThreshold),
        SettingsCard(
            Resources.WindowBackground,
            ComboBox(
                [
                    Resources.BackgroundMica,
                    Resources.BackgroundMicaAlt,
                    Resources.BackgroundAcrylic,
                    Resources.BackgroundAcrylicThin,
                ])
                .SelectedIndex(BackgroundIndex)
                .OnSelectionChanged(_onBackgroundChanged)
                .FaceplateSizing(ComboBoxFaceplateSizing.SelectedItem)
                .Automation(BackgroundAutomation)
                .LayoutBox(minWidth: SettingsEditorMinWidth, maxWidth: SettingsEditorMaxWidth))
            .Description((string)Resources.WindowBackgroundDescription)
            .Icon(new FluentIcon(FluentSymbol.Color))
            .WrapThreshold(CardWrapThreshold),
        SettingsCard(
            Resources.Layout,
            ComboBox([Resources.LayoutFlyout, Resources.LayoutSidePanel])
                .SelectedIndex(LayoutIndex)
                .OnSelectionChanged(_onLayoutChanged)
                .FaceplateSizing(ComboBoxFaceplateSizing.SelectedItem)
                .Automation(LayoutAutomation)
                .LayoutBox(minWidth: SettingsEditorMinWidth, maxWidth: SettingsEditorMaxWidth))
            .Description((string)Resources.LayoutDescription)
            .Icon(new FluentIcon(FluentSymbol.PanelLeft))
            .WrapThreshold(CardWrapThreshold),
        SettingsCard(
            Resources.ClockAnimation,
            ToggleSwitch()
                .IsOn(IsClockAnimated)
                .OnToggled(_onClockAnimationChanged))
            .Description((string)Resources.ClockAnimationDescription)
            .Icon(new FluentIcon(FluentSymbol.Timer))
            .WrapThreshold(CardWrapThreshold)
            .Automation(ClockAnimationAutomation),
        SettingsCard(
            Resources.Font,
            ComboBox(_fontNames)
                .SelectedIndex(FontIndex)
                .OnSelectionChanged(_onFontChanged)
                .MaxDropDownHeight(320f)
                .FaceplateSizing(ComboBoxFaceplateSizing.SelectedItem)
                .Automation(FontAutomation)
                .LayoutBox(minWidth: SettingsEditorMinWidth, maxWidth: SettingsEditorMaxWidth))
            .Description((string)Resources.FontDescription)
            .Icon(new FluentIcon(FluentSymbol.TextFont))
            .WrapThreshold(CardWrapThreshold),
        SettingsCard(
            Resources.DailyTarget,
            NumberBox(TargetMinutes, _onTargetChanged)
                .Minimum(1d)
                .Maximum(TimerPreferences.MaximumDailyTargetMinutes)
                .SmallChange(30d)
                .LargeChange(60d)
                .AcceptsOnlyNumericInput()
                .Formatter(new DecimalNumberFormatter { MaxFractionDigits = 0 })
                .Automation(DailyTargetAutomation)
                .LayoutBox(width: SettingsNumberBoxWidth))
            .Description((string)Resources.DailyTargetDescription)
            .Icon(new FluentIcon(FluentSymbol.Target))
            .WrapThreshold(CardWrapThreshold),
        SettingsCard(
            Resources.Language,
            ComboBox(LanguageChoices)
                .SelectedIndex(LanguageIndex)
                .OnSelectionChanged(_onLanguageSelected)
                .MaxDropDownHeight(320f)
                .FaceplateSizing(ComboBoxFaceplateSizing.SelectedItem)
                .Automation(LanguageAutomation)
                .LayoutBox(minWidth: SettingsEditorMinWidth, maxWidth: SettingsEditorMaxWidth))
            .Description((string)Resources.LanguageDescription)
            .Icon(new FluentIcon(FluentSymbol.LocalLanguage))
            .WrapThreshold(CardWrapThreshold),
        new AboutSettingsView()
    ]).Spacing(TimerVisuals.Spacing.Small).Width(TimerVisuals.MaxWidth.Dialog);

    internal static AutomationInfo ThemeAutomation => new()
    {
        Name = Resources.Theme,
        AutomationId = TimerAutomationIds.SettingsTheme,
    };

    internal static AutomationInfo BackgroundAutomation => new()
    {
        Name = Resources.WindowBackground,
        AutomationId = TimerAutomationIds.SettingsBackground,
    };

    internal static AutomationInfo LanguageAutomation => new()
    {
        Name = Resources.Language,
        AutomationId = TimerAutomationIds.SettingsLanguage,
    };

    internal static AutomationInfo FontAutomation => new()
    {
        Name = Resources.Font,
        AutomationId = TimerAutomationIds.SettingsFont,
    };

    internal static AutomationInfo DailyTargetAutomation => new()
    {
        Name = Resources.DailyTarget,
        AutomationId = TimerAutomationIds.SettingsDailyTarget,
    };

    internal static AutomationInfo LayoutAutomation => new()
    {
        Name = Resources.Layout,
        AutomationId = TimerAutomationIds.SettingsLayout,
    };

    internal static AutomationInfo ClockAnimationAutomation => new()
    {
        Name = Resources.ClockAnimation,
        HelpText = Resources.ClockAnimationDescription,
        AutomationId = TimerAutomationIds.SettingsClockAnimation,
    };

    private TimerPreferences Preferences =>
        _store.Bootstrap.IsSuccess ? _store.Preferences : TimerPreferences.Default;

    private int ThemeIndex => (int)Preferences.Theme;

    private int BackgroundIndex => (int)Preferences.Background;

    private int LayoutIndex => (int)Preferences.LayoutMode;

    private bool IsClockAnimated => Preferences.ClockAnimationEnabled;

    private int FontIndex => ResolveFontIndex(Preferences.FontFamily);

    private double TargetMinutes => Preferences.DailyTargetMinutes;

    private static string[] LanguageChoices =>
    [
        Resources.LanguageSystem,
        .. LanguageResolver.Options.Select(static option => option.DisplayName),
    ];

    private int LanguageIndex
    {
        get
        {
            string current = Preferences.Language;
            for (int i = 0; i < LanguageResolver.Options.Count; i++)
            {
                if (string.Equals(LanguageResolver.Options[i].Tag, current, StringComparison.OrdinalIgnoreCase))
                {
                    return i + 1;
                }
            }

            return 0;
        }
    }

    private int ResolveFontIndex(string fontFamily)
    {
        for (int i = 0; i < _fonts.Count; i++)
        {
            if (string.Equals(_fonts[i].FamilyName, fontFamily, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return _fonts.Count > 0 ? 0 : -1;
    }

    private void OnThemeChanged(int index)
    {
        if (index < 0 || !Enum.IsDefined((TimerThemeMode)index))
        {
            return;
        }

        _preferences.ApplyTheme((TimerThemeMode)index);
    }

    private void OnBackgroundChanged(int index)
    {
        if (index < 0 || !Enum.IsDefined((TimerBackgroundMode)index))
        {
            return;
        }

        _preferences.ApplyBackground((TimerBackgroundMode)index);
    }

    private void OnLayoutChanged(int index)
    {
        if (index < 0 || !Enum.IsDefined((TimerLayoutMode)index))
        {
            return;
        }

        _preferences.ApplyLayoutMode((TimerLayoutMode)index);
    }

    private void OnClockAnimationChanged(bool isOn) =>
        _store.UpdateClockAnimation(isOn);

    private void OnFontChanged(int index)
    {
        if (index < 0 || index >= _fonts.Count)
        {
            return;
        }

        _preferences.ApplyFontFamily(_fonts[index].FamilyName);
    }

    private void OnTargetChanged(NumberBoxValueChangedEventArgs args)
    {
        if (double.IsNaN(args.NewValue))
        {
            return;
        }

        int minutes = Math.Clamp((int)Math.Round(args.NewValue), 1, TimerPreferences.MaximumDailyTargetMinutes);
        _store.UpdateDailyTarget(minutes);
    }

    private void OnLanguageChanged(int index)
    {
        if (index < 0 || index > LanguageResolver.Options.Count)
        {
            return;
        }

        string language = index == 0
            ? TimerPreferences.SystemLanguage
            : LanguageResolver.Options[index - 1].Tag;
        _preferences.ApplyLanguage(language);
        _onLanguageChanged();
    }
}
