// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.Folders;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Reconcile;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// The visual content of a folder <c>ListItem</c>. The enclosing <c>ItemsView</c> container owns selection, focus,
/// context gestures, and UI Automation; this view composes the shared <see cref="ListRowTile"/> with the folder's
/// icon, name, and localized creation date.
/// </summary>
/// <param name="Folder">The folder to display.</param>
/// <param name="CreatedText">The culture-formatted creation date.</param>
/// <param name="Appearance">The captured theme appearance for the leading icon tile.</param>
[View]
public readonly partial record struct FolderRowView(
    TimerFolder Folder,
    string CreatedText,
    TimerAppearance Appearance)
{
    /// <summary>The two-line folder row tile inset to clear the single-select pill indicator.</summary>
    public Ui Body => new ListRowTile(
        FolderIconCatalog.Resolve(Folder.Icon),
        Folder.Name,
        CreatedText,
        Appearance,
        InsetForSelection: true);
}
