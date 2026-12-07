// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Presentation;

namespace Rodel.Timer.Tests.Presentation;

[TestClass]
public sealed class FolderIconCatalogTests
{
    [TestMethod]
    public void Catalog_CoversEveryLegacyFolderIconExactlyOnce()
    {
        TimerFolderIcon[] expected = Enum.GetValues<TimerFolderIcon>();

        Assert.HasCount(expected.Length, FolderIconCatalog.All);
        Assert.HasCount(
            expected.Length,
            FolderIconCatalog.All.Select(static option => option.Icon).Distinct());

        foreach (TimerFolderIcon icon in expected)
        {
            Assert.IsTrue(
                FolderIconCatalog.All.Any(option => option.Icon == icon),
                $"Missing Fluent icon mapping for {icon}.");
        }
    }

    /// <summary>Changing the selected icon must preserve catalog key order and only change the two affected cells.</summary>
    [TestMethod]
    public void Choices_SelectionChangePreservesKeysAndFlipsOnlyTwoCells()
    {
        IReadOnlyList<IconChoice> before = FolderIconCatalog.Choices(TimerFolderIcon.Folder);
        IReadOnlyList<IconChoice> after = FolderIconCatalog.Choices(TimerFolderIcon.Book);

        CollectionAssert.AreEqual(
            before.Select(static c => c.Icon).ToArray(),
            after.Select(static c => c.Icon).ToArray());

        int changed = 0;
        for (int i = 0; i < before.Count; i++)
        {
            if (before[i] != after[i])
            {
                changed++;
            }
        }

        Assert.AreEqual(2, changed);
        Assert.AreEqual(TimerFolderIcon.Book, after.Single(static c => c.IsSelected).Icon);
    }
}
