// Copyright (c) Richasy. All rights reserved.

using System.Globalization;

using Rodel.Timer.Core.Settings;

namespace Rodel.Timer.Presentation;

/// <summary>A selectable concrete UI language with its canonical BCP-47 tag and native display name.</summary>
/// <param name="Tag">The canonical language tag persisted in <see cref="TimerPreferences.Language"/>.</param>
/// <param name="DisplayName">The language's native endonym shown in the language selector.</param>
public readonly record struct LanguageOption(string Tag, string DisplayName);

/// <summary>
/// Maps between the stored language preference (one of the 15 supported concrete tags or the
/// <see cref="TimerPreferences.SystemLanguage"/> sentinel), the effective concrete language, and its flow direction.
/// </summary>
public static class LanguageResolver
{
    /// <summary>All fifteen concrete UI languages in settings picker order, using native endonyms.</summary>
    public static IReadOnlyList<LanguageOption> Options { get; } = Array.AsReadOnly<LanguageOption>(
    [
        new(TimerPreferences.EnglishLanguage, "English"),
        new(TimerPreferences.ChineseLanguage, "简体中文"),
        new(TimerPreferences.TraditionalChineseLanguage, "繁體中文"),
        new(TimerPreferences.JapaneseLanguage, "日本語"),
        new(TimerPreferences.KoreanLanguage, "한국어"),
        new(TimerPreferences.GermanLanguage, "Deutsch"),
        new(TimerPreferences.FrenchLanguage, "Français"),
        new(TimerPreferences.SpanishLanguage, "Español"),
        new(TimerPreferences.PortugueseBrazilLanguage, "Português (Brasil)"),
        new(TimerPreferences.RussianLanguage, "Русский"),
        new(TimerPreferences.ItalianLanguage, "Italiano"),
        new(TimerPreferences.PolishLanguage, "Polski"),
        new(TimerPreferences.TurkishLanguage, "Türkçe"),
        new(TimerPreferences.IndonesianLanguage, "Bahasa Indonesia"),
        new(TimerPreferences.ArabicLanguage, "العربية"),
    ]);

    /// <summary>Whether a stored preference means "follow the OS preferred UI language".</summary>
    /// <param name="language">The stored language value.</param>
    /// <returns><see langword="true"/> for the follow-system sentinel; otherwise <see langword="false"/>.</returns>
    public static bool IsFollowSystem(string? language) =>
        string.Equals(language, TimerPreferences.SystemLanguage, StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether <paramref name="language"/> uses a right-to-left reading direction (such as Arabic).</summary>
    /// <param name="language">A concrete BCP-47 language tag.</param>
    /// <returns><see langword="true"/> when the language's script flows right-to-left; otherwise <see langword="false"/>.</returns>
    public static bool IsRightToLeft(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return false;
        }

        try
        {
            return CultureInfo.GetCultureInfo(language).TextInfo.IsRightToLeft;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    /// <summary>
    /// Resolves an OS culture to the nearest supported app language across all 15 shipped translations, preserving
    /// Chinese script distinctions and falling back to English for unsupported languages.
    /// </summary>
    /// <param name="culture">The OS culture to resolve.</param>
    /// <returns>A canonical supported concrete language tag.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="culture"/> is <see langword="null"/>.</exception>
    public static string ResolveSupported(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        for (CultureInfo current = culture; !string.IsNullOrEmpty(current.Name); current = current.Parent)
        {
            if (current.Name.Equals("zh-Hant", StringComparison.OrdinalIgnoreCase))
            {
                return TimerPreferences.TraditionalChineseLanguage;
            }

            if (current.Name.Equals("zh-Hans", StringComparison.OrdinalIgnoreCase))
            {
                return TimerPreferences.ChineseLanguage;
            }
        }

        string iso = culture.TwoLetterISOLanguageName.ToLowerInvariant();
        return iso switch
        {
            "zh" => TimerPreferences.ChineseLanguage,
            "pt" => TimerPreferences.PortugueseBrazilLanguage,
            "ja" => TimerPreferences.JapaneseLanguage,
            "ko" => TimerPreferences.KoreanLanguage,
            "de" => TimerPreferences.GermanLanguage,
            "fr" => TimerPreferences.FrenchLanguage,
            "es" => TimerPreferences.SpanishLanguage,
            "ru" => TimerPreferences.RussianLanguage,
            "it" => TimerPreferences.ItalianLanguage,
            "pl" => TimerPreferences.PolishLanguage,
            "tr" => TimerPreferences.TurkishLanguage,
            "id" => TimerPreferences.IndonesianLanguage,
            "ar" => TimerPreferences.ArabicLanguage,
            _ => TimerPreferences.EnglishLanguage,
        };
    }

    /// <summary>
    /// Resolves the effective concrete language to apply for a stored preference: the OS-resolved language when the
    /// preference is the follow-system sentinel, otherwise the preference itself.
    /// </summary>
    /// <param name="preferenceLanguage">The stored language preference.</param>
    /// <param name="osCulture">The OS culture to resolve against when following the system.</param>
    /// <returns>The concrete language tag to apply.</returns>
    public static string ResolveEffective(string preferenceLanguage, CultureInfo osCulture) =>
        IsFollowSystem(preferenceLanguage) ? ResolveSupported(osCulture) : preferenceLanguage;
}
