// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Core.History;
using Rodel.Timer.Presentation;

using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Input;
using Sprout.Layout;
using Sprout.Popups;
using Sprout.Semantics;
using Sprout.Theming;
using Sprout.Widgets;

using static Sprout.Markup;

namespace Rodel.Timer.Tests.Accessibility;

/// <summary>Mounted product projections for the folder/history ListItem context-menu contract.</summary>
[TestClass]
public sealed class RowContextProjectionTests
{
    private static readonly Color Primary = new(240, 240, 240, 255);
    private static readonly Size Viewport = new(336f, 240f);

    [TestMethod]
    public void FolderList_MountsSelectableRowsWithFreshContextMenus()
    {
        Guid firstId = Guid.ParseExact("11111111111111111111111111111111", "N");
        Guid secondId = Guid.ParseExact("22222222222222222222222222222222", "N");
        FolderRowData[] rows =
        [
            new(new TimerFolder(firstId, "Focus", DateTimeOffset.UnixEpoch, TimerFolderIcon.Folder), true),
            new(new TimerFolder(secondId, "Reading", DateTimeOffset.UnixEpoch, TimerFolderIcon.Book), false),
        ];
        var builds = 0;
        using ItemsView mounted = Mount(FolderItems.Create(
            rows,
            static _ => Rectangle(Primary, new Size(300f, 64f)),
            new StackLayout { ItemExtent = 72f, Spacing = 4f },
            data => new AutomationInfo
            {
                AutomationId = TimerAutomationIds.FolderSelect(data.Folder.Id),
                ItemStatus = data.IsSelected ? "Current folder" : null,
                HelpText = "Open the context menu for Edit and Delete",
            },
            data =>
            {
                builds++;
                return new MenuFlyout(
                    new MenuFlyoutItem("Edit"),
                    new MenuFlyoutItem("Delete"))
                    .Automation(new AutomationInfo
                    {
                        AutomationId = TimerAutomationIds.FolderMenu(data.Folder.Id),
                    });
            },
            [0],
            static _ => { }));

        SemanticsNode listNode = FindRole(mounted.Semantics!, SemanticsRole.List)!;
        SemanticsNode[] items = listNode.Children.Where(static node => node.Role == SemanticsRole.ListItem).ToArray();
        ItemContainerInteraction[] interactions = FindItemInteractions(mounted.Interaction!).ToArray();

        Assert.IsTrue(listNode.IsSelectionContainer);
        Assert.HasCount(2, items);
        Assert.IsTrue(items[0].SupportsSelectionItem);
        Assert.AreEqual(TimerAutomationIds.FolderSelect(firstId), items[0].AutomationId);
        Assert.HasCount(2, interactions);
        Assert.IsTrue(interactions.All(static item => item.Focusable && item.ContextFlyout is not null));

        IFlyout? first = interactions[0].ContextFlyout!();
        IFlyout? second = interactions[0].ContextFlyout!();
        Assert.IsNotNull(first);
        Assert.IsNotNull(second);
        Assert.AreNotSame(first, second);
        Assert.AreEqual(2, builds);
    }

    [TestMethod]
    public void HistoryList_MountsHonestFocusableRowsAndRebuildsDynamicMenuState()
    {
        Guid folderId = Guid.ParseExact("11111111111111111111111111111111", "N");
        Guid entryId = Guid.ParseExact("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "N");
        TimerEntry[] entries =
        [
            new(entryId, folderId, "Deep work", 300, DateTimeOffset.UnixEpoch),
        ];
        bool canMove = false;
        int invokedIndex = -1;
        using ItemsView mounted = Mount(HistoryItems.Create(
            entries,
            static _ => Rectangle(Primary, new Size(300f, 72f)),
            new StackLayout { ItemExtent = 76f, Spacing = 4f },
            static entry => new AutomationInfo
            {
                AutomationId = TimerAutomationIds.HistoryItem(entry.Id),
                HelpText = "Open the context menu for Move and Delete",
            },
            entry => new MenuFlyout(
                new MenuFlyoutItem("Move") { IsEnabled = canMove },
                new MenuFlyoutItem("Delete"))
                .Automation(new AutomationInfo
                {
                    AutomationId = TimerAutomationIds.HistoryMenu(entry.Id),
                }),
            index => invokedIndex = index));

        SemanticsNode listNode = FindRole(mounted.Semantics!, SemanticsRole.List)!;
        SemanticsNode item = listNode.Children.Single(static node => node.Role == SemanticsRole.ListItem);
        ItemContainerInteraction interaction = FindItemInteractions(mounted.Interaction!).Single();

        Assert.IsFalse(listNode.IsSelectionContainer);
        Assert.IsFalse(item.SupportsSelectionItem);
        Assert.AreEqual(TimerAutomationIds.HistoryItem(entryId), item.AutomationId);
        Assert.IsTrue(interaction.Focusable);
        Assert.IsNotNull(item.Invoked);
        Assert.IsNotNull(interaction.ContextFlyout);

        item.Invoked();
        Assert.AreEqual(0, invokedIndex);
        Assert.IsFalse(item.SupportsSelectionItem);

        var first = (MenuFlyout?)interaction.ContextFlyout();
        Assert.IsNotNull(first);
        Assert.IsFalse(((MenuFlyoutItem)first.Items[0]).IsEnabled);
        canMove = true;
        var second = (MenuFlyout?)interaction.ContextFlyout();
        Assert.IsNotNull(second);
        Assert.AreNotSame(first, second);
        Assert.IsTrue(((MenuFlyoutItem)second.Items[0]).IsEnabled);
    }

    /// <summary>Moving selection across projected folder rows must preserve order and change only the two affected rows.</summary>
    [TestMethod]
    public void FolderProjection_SelectionMoveChangesOnlyTwoRows()
    {
        Guid a = Guid.ParseExact("11111111111111111111111111111111", "N");
        Guid b = Guid.ParseExact("22222222222222222222222222222222", "N");
        Guid c = Guid.ParseExact("33333333333333333333333333333333", "N");
        TimerFolder[] folders =
        [
            new(a, "Focus", DateTimeOffset.UnixEpoch, TimerFolderIcon.Book),
            new(b, "Reading", DateTimeOffset.UnixEpoch, TimerFolderIcon.Folder),
            new(c, "Work", DateTimeOffset.UnixEpoch, TimerFolderIcon.Clock),
        ];

        IReadOnlyList<FolderRowData> before = FolderRowProjector.Project(folders, a);
        IReadOnlyList<FolderRowData> after = FolderRowProjector.Project(folders, b);

        Assert.AreNotEqual(before[0], after[0]);
        Assert.AreNotEqual(before[1], after[1]);
        Assert.AreEqual(before[2], after[2]);
        Assert.IsTrue(after[1].IsSelected);
        Assert.IsFalse(after[0].IsSelected);
    }

    private static ItemsView Mount(ItemsView view)
    {
        using Sprout.Theming.Environment.Scope theme = Sprout.Theming.Environment.Push(
            Theme.Key,
            new Theme(SystemThemeSnapshot.Default));
        view.SetRootId(ElementId.Of(1));
        view.SetInvalidationSink(static () => { });
        view.Mount();
        LayoutPass.Run(view.Render, BoxConstraints.Tight(Viewport), new LayoutContext(null, 0f));
        view.SyncGeometry();
        return view;
    }

    private static IEnumerable<ItemContainerInteraction> FindItemInteractions(InteractionNode node)
    {
        if (node is ItemContainerInteraction item)
        {
            yield return item;
        }

        foreach (InteractionNode child in node.Children)
        {
            foreach (ItemContainerInteraction descendant in FindItemInteractions(child))
            {
                yield return descendant;
            }
        }
    }

    private static SemanticsNode? FindRole(SemanticsNode node, SemanticsRole role)
    {
        if (node.Role == role)
        {
            return node;
        }

        foreach (SemanticsNode child in node.Children)
        {
            if (FindRole(child, role) is { } match)
            {
                return match;
            }
        }

        return null;
    }
}
