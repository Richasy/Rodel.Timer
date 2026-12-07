// Copyright (c) Richasy. All rights reserved.

namespace Rodel.Timer.Core.Settings;

/// <summary>
/// The immutable set of user-configurable preferences attached to a <see cref="Workspace.TimerWorkspace"/>:
/// theme, window background, language, font, the daily time target used to track progress toward a day's goal, the
/// shell layout, and whether the clock rolls its digits.
/// </summary>
public sealed record TimerPreferences
{
    /// <summary>The daily time target, in minutes, applied when no explicit value is supplied.</summary>
    public const int DefaultDailyTargetMinutes = 360;

    /// <summary>The largest daily time target allowed, in minutes (24 hours).</summary>
    public const int MaximumDailyTargetMinutes = 1440;

    /// <summary>The font family applied when no explicit value is supplied.</summary>
    public const string DefaultFontFamily = "Microsoft YaHei UI";

    /// <summary>The supported English language tag.</summary>
    public const string EnglishLanguage = "en-US";

    /// <summary>The supported Simplified Chinese language tag.</summary>
    public const string ChineseLanguage = "zh-CN";

    /// <summary>The supported Traditional Chinese language tag.</summary>
    public const string TraditionalChineseLanguage = "zh-Hant";

    /// <summary>The supported Japanese language tag.</summary>
    public const string JapaneseLanguage = "ja";

    /// <summary>The supported Korean language tag.</summary>
    public const string KoreanLanguage = "ko";

    /// <summary>The supported German language tag.</summary>
    public const string GermanLanguage = "de";

    /// <summary>The supported French language tag.</summary>
    public const string FrenchLanguage = "fr";

    /// <summary>The supported Spanish language tag.</summary>
    public const string SpanishLanguage = "es";

    /// <summary>The supported Brazilian Portuguese language tag.</summary>
    public const string PortugueseBrazilLanguage = "pt-BR";

    /// <summary>The supported Russian language tag.</summary>
    public const string RussianLanguage = "ru";

    /// <summary>The supported Italian language tag.</summary>
    public const string ItalianLanguage = "it";

    /// <summary>The supported Polish language tag.</summary>
    public const string PolishLanguage = "pl";

    /// <summary>The supported Turkish language tag.</summary>
    public const string TurkishLanguage = "tr";

    /// <summary>The supported Indonesian language tag.</summary>
    public const string IndonesianLanguage = "id";

    /// <summary>The supported Arabic (RTL) language tag.</summary>
    public const string ArabicLanguage = "ar";

    /// <summary>
    /// The fifteen canonical concrete UI languages supported by Working Timer (matching Rodel.MinecraftLauncher).
    /// </summary>
    public static IReadOnlyList<string> SupportedLanguages { get; } = Array.AsReadOnly(
    [
        EnglishLanguage,
        ChineseLanguage,
        TraditionalChineseLanguage,
        JapaneseLanguage,
        KoreanLanguage,
        GermanLanguage,
        FrenchLanguage,
        SpanishLanguage,
        PortugueseBrazilLanguage,
        RussianLanguage,
        ItalianLanguage,
        PolishLanguage,
        TurkishLanguage,
        IndonesianLanguage,
        ArabicLanguage,
    ]);

    /// <summary>
    /// The sentinel <see cref="Language"/> value meaning "follow the OS preferred UI language" — the language twin of
    /// <see cref="TimerThemeMode.System"/>. Not a BCP-47 tag: the app resolves it to a supported concrete language at
    /// apply time (and re-resolves live when the OS language changes), so the localizer never sees this value.
    /// </summary>
    public const string SystemLanguage = "system";

    /// <summary>Creates a preferences record, normalizing <paramref name="language"/> and <paramref name="fontFamily"/>.</summary>
    /// <param name="theme">The preferred theme.</param>
    /// <param name="background">The preferred window background/material.</param>
    /// <param name="language">The preferred language. Must be <see cref="SystemLanguage"/>, <see cref="EnglishLanguage"/>, <see cref="ChineseLanguage"/>, or <see cref="TraditionalChineseLanguage"/> (case-insensitive).</param>
    /// <param name="fontFamily">The preferred font family. Must not be null, empty, or whitespace-only.</param>
    /// <param name="dailyTargetMinutes">The daily time target, in minutes. Must be between 1 and <see cref="MaximumDailyTargetMinutes"/>.</param>
    /// <param name="lastSeenVersion">The application version that last wrote these preferences, or <see langword="null"/> if unknown.</param>
    /// <param name="layoutMode">Where the folders and history lists are hosted.</param>
    /// <param name="clockAnimationEnabled">Whether the clock rolls its digits when the elapsed time changes.</param>
    /// <exception cref="ArgumentException"><paramref name="language"/> is not a supported language, or <paramref name="fontFamily"/> is null, empty, or whitespace-only.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="theme"/>, <paramref name="background"/>, or <paramref name="layoutMode"/> is undefined, or <paramref name="dailyTargetMinutes"/> is outside the valid range.</exception>
    public TimerPreferences(
        TimerThemeMode theme,
        TimerBackgroundMode background,
        string language,
        string fontFamily,
        int dailyTargetMinutes,
        string? lastSeenVersion = null,
        TimerLayoutMode layoutMode = TimerLayoutMode.Flyout,
        bool clockAnimationEnabled = true)
    {
        Theme = theme;
        Background = background;
        LayoutMode = layoutMode;
        Language = language;
        FontFamily = fontFamily;
        ClockAnimationEnabled = clockAnimationEnabled;
        DailyTargetMinutes = dailyTargetMinutes;
        LastSeenVersion = lastSeenVersion;
    }

    /// <summary>The default preferences: system theme, English language, the default font, the default daily target, the flyout layout, and a rolling clock.</summary>
    public static TimerPreferences Default { get; } = new(
        TimerThemeMode.System,
        TimerBackgroundMode.Mica,
        EnglishLanguage,
        DefaultFontFamily,
        DefaultDailyTargetMinutes);

    /// <summary>The preferred theme.</summary>
    public TimerThemeMode Theme
    {
        get;
        init => field = Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    /// <summary>The preferred window background/material, independent of <see cref="Theme"/>.</summary>
    public TimerBackgroundMode Background
    {
        get;
        init => field = Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    /// <summary>The preferred language: <see cref="SystemLanguage"/>, <see cref="EnglishLanguage"/>, <see cref="ChineseLanguage"/>, or <see cref="TraditionalChineseLanguage"/>.</summary>
    public string Language
    {
        get;
        init => field = NormalizeLanguage(value);
    }

    /// <summary>The preferred, trimmed, non-empty font family.</summary>
    public string FontFamily
    {
        get;
        init => field = NormalizeFontFamily(value);
    }

    /// <summary>The daily time target, in minutes; between 1 and <see cref="MaximumDailyTargetMinutes"/>.</summary>
    public int DailyTargetMinutes
    {
        get;
        init => field = value is >= 1 and <= MaximumDailyTargetMinutes
            ? value
            : throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                $"The daily target must be between 1 and {MaximumDailyTargetMinutes} minutes.");
    }

    /// <summary>Where the folders and history lists are hosted (title-bar flyouts or footer-launched side panels).</summary>
    public TimerLayoutMode LayoutMode
    {
        get;
        init => field = Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    /// <summary>
    /// Whether the clock rolls its digits when the elapsed time changes. Turning it off draws a plain, still label —
    /// the per-second motion is the single most distracting element on the stage for some users.
    /// </summary>
    public bool ClockAnimationEnabled { get; init; }

    /// <summary>The application version that last wrote these preferences, or <see langword="null"/> if unknown.</summary>
    public string? LastSeenVersion
    {
        get;
        init => field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string NormalizeLanguage(string language)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        string trimmed = language.Trim();

        if (string.Equals(trimmed, SystemLanguage, StringComparison.OrdinalIgnoreCase))
        {
            return SystemLanguage;
        }

        if (string.Equals(trimmed, "en", StringComparison.OrdinalIgnoreCase))
        {
            return EnglishLanguage;
        }

        if (string.Equals(trimmed, "zh-TW", StringComparison.OrdinalIgnoreCase))
        {
            return TraditionalChineseLanguage;
        }

        foreach (string supported in SupportedLanguages)
        {
            if (string.Equals(trimmed, supported, StringComparison.OrdinalIgnoreCase))
            {
                return supported;
            }
        }

        throw new ArgumentException($"Unsupported language '{language}'.", nameof(language));
    }

    private static string NormalizeFontFamily(string fontFamily)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fontFamily);
        return fontFamily.Trim();
    }
}
