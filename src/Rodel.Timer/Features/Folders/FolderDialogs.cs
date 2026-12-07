// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout.Controls;
using Sprout.Popups;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// Owns folder context menus and CRUD dialogs (add, edit, and delete confirmation) directly over
/// <see cref="WindowSession"/> and <see cref="TimerAppStore"/>.
/// </summary>
public sealed class FolderDialogs
{
    private readonly WindowSession _session;
    private readonly TimerAppStore _store;

    /// <summary>Creates the folder dialog and menu coordinator.</summary>
    /// <param name="session">The window session used to show dialogs, report save errors, and announce actions.</param>
    /// <param name="store">The reactive application store owning folder state and mutations.</param>
    /// <exception cref="ArgumentNullException"><paramref name="session"/> or <paramref name="store"/> is <see langword="null"/>.</exception>
    public FolderDialogs(WindowSession session, TimerAppStore store)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    /// <summary>Builds a fresh per-folder context menu from the latest store state.</summary>
    /// <param name="folderId">The folder the menu acts on.</param>
    /// <returns>The owned child menu for the row context gesture.</returns>
    public MenuFlyout BuildContextMenu(Guid folderId)
    {
        TimerFolder folder = _store.Folders.FirstOrDefault(candidate => candidate.Id == folderId)
            ?? throw new KeyNotFoundException($"Folder '{folderId}' does not exist.");
        var edit = new MenuFlyoutItem(Resources.EditFolder, () => ShowEdit(folderId))
        {
            Automation = new AutomationInfo { AutomationId = TimerAutomationIds.FolderEdit(folderId) },
        };
        var delete = new MenuFlyoutItem(Resources.DeleteFolder, () => ConfirmDelete(folderId))
        {
            IsEnabled = _store.Folders.Count > 1,
            Automation = new AutomationInfo { AutomationId = TimerAutomationIds.FolderDelete(folderId) },
        };
        return new MenuFlyout(edit, delete)
        {
            Placement = PopupPlacement.RightEdgeAlignedTop,
        }
            .Automation(new AutomationInfo
            {
                Name = FormatOne(Resources.MoreActions, folder.Name),
                AutomationId = TimerAutomationIds.FolderMenu(folderId),
            });
    }

    /// <summary>Opens the add-folder dialog and adds the folder on commit.</summary>
    public async void ShowAdd()
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        try
        {
            var content = new FolderEditContent(string.Empty, TimerFolderIcon.Folder);
            var dialog = new ContentDialog
            {
                Title = Resources.AddFolder,
                ContentComponent = () => content,
                PrimaryButtonText = Resources.Save,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Primary,
                IsPrimaryButtonEnabled = false,
            };
            content.NameChanged += name => dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(name);
            dialog.PrimaryButtonClick += args =>
            {
                if (string.IsNullOrWhiteSpace(content.FolderName))
                {
                    args.Cancel = true;
                }
            };

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary)
            {
                _store.AddFolder(content.FolderName.Trim(), content.SelectedIcon);
                _session.Announce(Resources.FolderAddedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception))
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    /// <summary>Opens the edit-folder dialog for a folder and applies the change on commit.</summary>
    /// <param name="folderId">The folder to edit.</param>
    public async void ShowEdit(Guid folderId)
    {
        if (!_store.Bootstrap.IsSuccess || !TryGetFolder(folderId, out TimerFolder folder))
        {
            return;
        }

        try
        {
            var content = new FolderEditContent(folder.Name, folder.Icon);
            var dialog = new ContentDialog
            {
                Title = Resources.EditFolder,
                ContentComponent = () => content,
                PrimaryButtonText = Resources.Save,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Primary,
                IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(folder.Name),
            };
            content.NameChanged += name => dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(name);
            dialog.PrimaryButtonClick += args =>
            {
                if (string.IsNullOrWhiteSpace(content.FolderName))
                {
                    args.Cancel = true;
                }
            };

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary)
            {
                _store.UpdateFolder(folderId, content.FolderName.Trim(), content.SelectedIcon);
                _session.Announce(Resources.FolderUpdatedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception))
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    /// <summary>Confirms and deletes a folder (rejecting deletion of the last remaining folder).</summary>
    /// <param name="folderId">The folder to delete.</param>
    public async void ConfirmDelete(Guid folderId)
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        if (_store.Folders.Count <= 1)
        {
            var notice = new ContentDialog
            {
                Title = Resources.DeleteFolder,
                Content = () => Text(Resources.LastFolderError, TimerVisuals.TextFormats.DialogBody),
                CloseButtonText = Resources.Done,
                DefaultButton = ContentDialogButton.Close,
            };
            await notice.ShowAsync(_session.Window).ConfigureAwait(true);
            return;
        }

        try
        {
            var dialog = new ContentDialog
            {
                Title = Resources.DeleteFolderTitle,
                Content = () => Text(Resources.DeleteFolderMessage, TimerVisuals.TextFormats.DialogBody),
                PrimaryButtonText = Resources.Delete,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Close,
            };

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary)
            {
                _store.RemoveFolder(folderId);
                _session.Announce(Resources.FolderDeletedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception) || exception is InvalidOperationException)
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    private static bool IsDataException(Exception exception) =>
        exception is TimerDataException or IOException or UnauthorizedAccessException;

    private static string FormatOne(string format, string argument) =>
        string.Format(WindowPreferences.FormatCulture, format, argument);

    private bool TryGetFolder(Guid folderId, out TimerFolder folder)
    {
        foreach (TimerFolder candidate in _store.Folders)
        {
            if (candidate.Id == folderId)
            {
                folder = candidate;
                return true;
            }
        }

        folder = null!;
        return false;
    }
}
