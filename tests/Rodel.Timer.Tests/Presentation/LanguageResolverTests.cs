// Copyright (c) Richasy. All rights reserved.

using System.Globalization;

using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

namespace Rodel.Timer.Tests.Presentation;

/// <summary>
/// Unit coverage of <see cref="LanguageResolver"/> — the pure map between a stored language preference (a concrete tag
/// or the follow-system sentinel) and the effective concrete language, and the OS-culture → supported-language
/// resolution shared by the startup and runtime "follow system" paths.
/// </summary>
[TestClass]
public sealed class LanguageResolverTests
{
    [TestMethod]
    public void IsFollowSystem_TrueOnlyForTheSentinel()
    {
        Assert.IsTrue(LanguageResolver.IsFollowSystem(TimerPreferences.SystemLanguage));
        Assert.IsTrue(LanguageResolver.IsFollowSystem("SYSTEM"), "the check is case-insensitive.");
        Assert.IsFalse(LanguageResolver.IsFollowSystem(TimerPreferences.EnglishLanguage));
        Assert.IsFalse(LanguageResolver.IsFollowSystem(TimerPreferences.ChineseLanguage));
        Assert.IsFalse(LanguageResolver.IsFollowSystem(null));
    }

    [TestMethod]
    [DataRow("zh-Hant", TimerPreferences.TraditionalChineseLanguage)]
    [DataRow("zh-TW", TimerPreferences.TraditionalChineseLanguage)]
    [DataRow("zh-HK", TimerPreferences.TraditionalChineseLanguage)]
    [DataRow("zh-Hans", TimerPreferences.ChineseLanguage)]
    [DataRow("zh-Hans-CN", TimerPreferences.ChineseLanguage)]
    [DataRow("zh-CN", TimerPreferences.ChineseLanguage)]
    [DataRow("zh-SG", TimerPreferences.ChineseLanguage)]
    [DataRow("zh", TimerPreferences.ChineseLanguage)]
    [DataRow("en-US", TimerPreferences.EnglishLanguage)]
    [DataRow("en-GB", TimerPreferences.EnglishLanguage)]
    [DataRow("ja-JP", TimerPreferences.JapaneseLanguage)]
    [DataRow("ko-KR", TimerPreferences.KoreanLanguage)]
    [DataRow("de-DE", TimerPreferences.GermanLanguage)]
    [DataRow("fr-FR", TimerPreferences.FrenchLanguage)]
    [DataRow("es-ES", TimerPreferences.SpanishLanguage)]
    [DataRow("pt-PT", TimerPreferences.PortugueseBrazilLanguage)]
    [DataRow("pt-BR", TimerPreferences.PortugueseBrazilLanguage)]
    [DataRow("ru-RU", TimerPreferences.RussianLanguage)]
    [DataRow("it-IT", TimerPreferences.ItalianLanguage)]
    [DataRow("pl-PL", TimerPreferences.PolishLanguage)]
    [DataRow("tr-TR", TimerPreferences.TurkishLanguage)]
    [DataRow("id-ID", TimerPreferences.IndonesianLanguage)]
    [DataRow("ar-SA", TimerPreferences.ArabicLanguage)]
    [DataRow("ar-EG", TimerPreferences.ArabicLanguage)]
    [DataRow("ar", TimerPreferences.ArabicLanguage)]
    [DataRow("sv-SE", TimerPreferences.EnglishLanguage)]
    public void ResolveSupported_MapsOsCultureToTheNearestSupportedLanguage(string tag, string expected)
    {
        string resolved = LanguageResolver.ResolveSupported(CultureInfo.GetCultureInfo(tag));
        Assert.AreEqual(expected, resolved);
    }

    /// <summary>RTL detection must enable right-to-left layout for Arabic and keep LTR languages left-to-right.</summary>
    [TestMethod]
    [DataRow("ar", true)]
    [DataRow("ar-SA", true)]
    [DataRow("en-US", false)]
    [DataRow("zh-CN", false)]
    [DataRow("ja", false)]
    [DataRow("not-a-valid-culture-tag-xyz", false)]
    public void IsRightToLeft_DetectsRtlLanguagesOnly(string tag, bool expected) =>
        Assert.AreEqual(expected, LanguageResolver.IsRightToLeft(tag));

    /// <summary>The language picker options must match every supported concrete language in canonical order.</summary>
    [TestMethod]
    public void Options_MatchesSupportedLanguagesExactly() =>
        CollectionAssert.AreEqual(
            TimerPreferences.SupportedLanguages.ToArray(),
            LanguageResolver.Options.Select(static o => o.Tag).ToArray());

    [TestMethod]
    public void ResolveSupported_NullCulture_Throws() =>
        Assert.ThrowsExactly<ArgumentNullException>(static () => LanguageResolver.ResolveSupported(null!));

    [TestMethod]
    public void ResolveEffective_FollowSystem_ResolvesTheOsCulture()
    {
        string effective = LanguageResolver.ResolveEffective(
            TimerPreferences.SystemLanguage,
            CultureInfo.GetCultureInfo("zh-TW"));

        Assert.AreEqual(TimerPreferences.TraditionalChineseLanguage, effective);
    }

    [TestMethod]
    public void ResolveEffective_FollowSystem_EnglishPreferred_ResolvesEnglish()
    {
        // The regression this guards: "follow system" follows the OS *preferred* UI language (e.g. en-US on top of the
        // preferred-languages list, which App.OnLaunched reads from Application.SystemLanguage), NOT the Windows
        // display language. With English as the top preferred language, follow-system resolves to English even when the
        // display language is Chinese.
        string effective = LanguageResolver.ResolveEffective(
            TimerPreferences.SystemLanguage,
            CultureInfo.GetCultureInfo("en-US"));

        Assert.AreEqual(TimerPreferences.EnglishLanguage, effective);
    }

    [TestMethod]
    public void ResolveEffective_ConcretePreference_IsReturnedUnchanged_IgnoringTheOsCulture()
    {
        string effective = LanguageResolver.ResolveEffective(
            TimerPreferences.EnglishLanguage,
            CultureInfo.GetCultureInfo("zh-CN"));

        Assert.AreEqual(TimerPreferences.EnglishLanguage, effective, "a pinned concrete language ignores the OS culture.");
    }
}
