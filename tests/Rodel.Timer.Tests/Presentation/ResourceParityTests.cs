// Copyright (c) Richasy. All rights reserved.

using System.Globalization;
using System.Xml.Linq;

using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

namespace Rodel.Timer.Tests.Presentation;

/// <summary>
/// Parity coverage of all 15 localized string tables: every supported language must expose the same key set with
/// non-empty values, cover every folder-icon display key, and keep composite format placeholders intact.
/// </summary>
[TestClass]
public sealed class ResourceParityTests
{
    private static IReadOnlyList<string> Languages => TimerPreferences.SupportedLanguages;

    private static Dictionary<string, string> Load(string language)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Strings", language, "Resources.resw");
        Assert.IsTrue(File.Exists(path), $"missing resource file: {path}");

        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (XElement data in XDocument.Load(path).Root!.Elements("data"))
        {
            string? name = data.Attribute("name")?.Value;
            if (name is not null)
            {
                map[name] = data.Element("value")?.Value ?? string.Empty;
            }
        }

        return map;
    }

    /// <summary>Every localized table must declare the exact same key set as en-US with no blank translations.</summary>
    [TestMethod]
    public void EveryLanguageMatchesEnglishKeysWithNonEmptyValues()
    {
        Dictionary<string, string> english = Load("en-US");
        Assert.IsNotEmpty(english);

        foreach (string language in Languages)
        {
            Dictionary<string, string> table = Load(language);
            if (!string.Equals(language, "en-US", StringComparison.Ordinal))
            {
                string[] missing = english.Keys.Except(table.Keys, StringComparer.Ordinal).OrderBy(static k => k).ToArray();
                string[] extra = table.Keys.Except(english.Keys, StringComparer.Ordinal).OrderBy(static k => k).ToArray();
                Assert.IsEmpty(missing, $"keys missing from {language}: {string.Join(", ", missing)}");
                Assert.IsEmpty(extra, $"extra keys in {language}: {string.Join(", ", extra)}");
            }

            foreach ((string key, string value) in table)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(value), $"{language} value for '{key}' is empty.");
            }
        }
    }

    /// <summary>Every icon catalog entry must have a localized display name and a dedicated selected-icon status.</summary>
    [TestMethod]
    public void EveryFolderIconHasLocalizedNameAndDedicatedSelectionStatus()
    {
        foreach (string language in Languages)
        {
            Dictionary<string, string> table = Load(language);
            foreach (FolderIconOption option in FolderIconCatalog.All)
            {
                string key = $"FolderIcon{option.Icon}";
                Assert.IsTrue(table.TryGetValue(key, out string? label), $"{language} is missing '{key}'.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(label), $"{language} label for '{key}' is empty.");
            }

            Assert.AreNotEqual(
                table["CurrentFolder"],
                table["SelectedIconStatus"],
                $"{language} icon status must stay distinct from CurrentFolder.");
        }
    }

    /// <summary>History accessible-description format must retain title, duration, and timestamp placeholders in every language.</summary>
    [TestMethod]
    public void HistoryAccessibleDescriptionFormatCarriesAllThreeFields()
    {
        foreach (string language in Languages)
        {
            string format = Load(language)["HistoryItemAccessibleDescription"];
            string rendered = string.Format(
                CultureInfo.InvariantCulture,
                format,
                "Deep work",
                "01:23:45",
                "2026-07-14 09:00");

            Assert.Contains("Deep work", rendered, StringComparison.Ordinal);
            Assert.Contains("01:23:45", rendered, StringComparison.Ordinal);
            Assert.Contains("2026-07-14 09:00", rendered, StringComparison.Ordinal);
        }
    }
}
