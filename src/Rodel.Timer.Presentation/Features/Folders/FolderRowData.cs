// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;

namespace Rodel.Timer.Presentation;

/// <summary>
/// One folder row's projection input: the folder and whether it is the currently selected folder. The folder list's
/// <c>ItemsView</c> keys rows by <see cref="TimerFolder.Id"/>, so a rename or selection move rebinds only the affected
/// rows in place while keeping row identity, scroll position, and keyboard focus intact.
/// </summary>
/// <param name="Folder">The folder to render.</param>
/// <param name="IsSelected">Whether this folder is the currently selected folder.</param>
public readonly record struct FolderRowData(
    TimerFolder Folder,
    bool IsSelected);

/// <summary>
/// Pure projection from loaded folders to the per-row data bound by the folder list.
/// </summary>
public static class FolderRowProjector
{
    /// <summary>Projects the folders to per-row data, flagging the selected folder.</summary>
    /// <param name="folders">The folders to project.</param>
    /// <param name="selectedFolderId">The currently selected folder's id.</param>
    /// <returns>One <see cref="FolderRowData"/> per folder, in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="folders"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<FolderRowData> Project(
        IReadOnlyList<TimerFolder> folders,
        Guid selectedFolderId)
    {
        ArgumentNullException.ThrowIfNull(folders);

        var rows = new FolderRowData[folders.Count];
        for (int i = 0; i < folders.Count; i++)
        {
            TimerFolder folder = folders[i];
            rows[i] = new FolderRowData(folder, folder.Id == selectedFolderId);
        }

        return rows;
    }
}
