// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Core.History;
using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout.Controls;
using Sprout.Popups;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.History;

/// <summary>
/// Owns history context menus and session dialogs (details/edit, move to folder, and delete confirmation) directly
/// over <see cref="WindowSession"/> and <see cref="TimerAppStore"/>.
/// </summary>
public sealed class HistoryDialogs
{
    private readonly WindowSession _session;
    private readonly TimerAppStore _store;

    /// <summary>Creates the history dialog and menu coordinator.</summary>
    /// <param name="session">The window session used to show dialogs, report save errors, and announce actions.</param>
    /// <param name="store">The reactive application store owning history and folder state.</param>
    /// <exception cref="ArgumentNullException"><paramref name="session"/> or <paramref name="store"/> is <see langword="null"/>.</exception>
    public HistoryDialogs(WindowSession session, TimerAppStore store)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    /// <summary>Builds a fresh per-session context menu from the latest store state.</summary>
    /// <param name="entryId">The history entry the menu acts on.</param>
    /// <returns>The owned child menu for the row context gesture.</returns>
    public MenuFlyout BuildContextMenu(Guid entryId)
    {
        TimerEntry entry = _store.Entries.FirstOrDefault(candidate => candidate.Id == entryId)
            ?? throw new KeyNotFoundException($"History entry '{entryId}' does not exist.");
        var edit = new MenuFlyoutItem(Resources.EditHistory, () => ShowDetails(entryId))
        {
            Automation = new AutomationInfo { AutomationId = TimerAutomationIds.HistoryEdit(entryId) },
        };
        var move = new MenuFlyoutItem(Resources.MoveHistory, () => ShowMove(entryId))
        {
            IsEnabled = _store.Folders.Count > 1,
            Automation = new AutomationInfo { AutomationId = TimerAutomationIds.HistoryMove(entryId) },
        };
        var delete = new MenuFlyoutItem(Resources.DeleteHistory, () => ConfirmDelete(entryId))
        {
            Automation = new AutomationInfo { AutomationId = TimerAutomationIds.HistoryDelete(entryId) },
        };
        return new MenuFlyout(edit, move, delete)
        {
            Placement = PopupPlacement.RightEdgeAlignedTop,
        }
            .Automation(new AutomationInfo
            {
                Name = FormatOne(Resources.MoreActions, entry.Title),
                AutomationId = TimerAutomationIds.HistoryMenu(entryId),
            });
    }

    /// <summary>Opens the session-details dialog and applies the edited title and comment on commit.</summary>
    /// <param name="entryId">The history entry to show and edit.</param>
    public async void ShowDetails(Guid entryId)
    {
        if (!_store.Bootstrap.IsSuccess || !TryGetEntry(entryId, out TimerEntry entry))
        {
            return;
        }

        try
        {
            string folderName = TryGetFolder(entry.FolderId, out TimerFolder folder) ? folder.Name : string.Empty;
            var content = new HistoryDetailsContent(entry, folderName);
            var dialog = new ContentDialog
            {
                Title = Resources.HistoryDetails,
                ContentComponent = () => content,
                PrimaryButtonText = Resources.Save,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Primary,
                IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(entry.Title),
            }.Automation(new AutomationInfo { AutomationId = "RodelTimer.HistoryDetails.Dialog" });
            content.TitleChanged += title => dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(title);
            dialog.PrimaryButtonClick += args =>
            {
                if (string.IsNullOrWhiteSpace(content.Title))
                {
                    args.Cancel = true;
                }
            };

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary)
            {
                _store.UpdateEntry(entryId, content.Title.Trim(), content.Comment);
                _session.Announce(Resources.HistoryUpdatedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception))
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    /// <summary>Opens the move-session dialog and moves the entry to the chosen folder on commit.</summary>
    /// <param name="entryId">The history entry to move.</param>
    public async void ShowMove(Guid entryId)
    {
        if (!_store.Bootstrap.IsSuccess || !TryGetEntry(entryId, out TimerEntry entry))
        {
            return;
        }

        try
        {
            var content = new MoveHistoryContent(_store.Folders, entry.FolderId);
            var dialog = new ContentDialog
            {
                Title = Resources.MoveHistory,
                ContentComponent = () => content,
                PrimaryButtonText = Resources.Done,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Primary,
            }.Automation(new AutomationInfo { AutomationId = TimerAutomationIds.MoveHistoryDialog });

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary
                && content.SelectedFolderId != Guid.Empty
                && content.SelectedFolderId != entry.FolderId)
            {
                _store.MoveEntry(entryId, content.SelectedFolderId);
                _session.Announce(Resources.HistoryMovedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception))
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    /// <summary>Confirms and deletes a history entry.</summary>
    /// <param name="entryId">The history entry to delete.</param>
    public async void ConfirmDelete(Guid entryId)
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        try
        {
            var dialog = new ContentDialog
            {
                Title = Resources.DeleteHistoryTitle,
                Content = () => Text(Resources.DeleteHistoryMessage, TimerVisuals.TextFormats.DialogBody),
                PrimaryButtonText = Resources.Delete,
                CloseButtonText = Resources.Cancel,
                DefaultButton = ContentDialogButton.Close,
            };

            if (await dialog.ShowAsync(_session.Window).ConfigureAwait(true) == ContentDialogResult.Primary)
            {
                _store.RemoveEntry(entryId);
                _session.Announce(Resources.HistoryDeletedAnnouncement);
            }
        }
        catch (Exception exception) when (IsDataException(exception))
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

    private bool TryGetEntry(Guid entryId, out TimerEntry entry)
    {
        foreach (TimerEntry candidate in _store.Entries)
        {
            if (candidate.Id == entryId)
            {
                entry = candidate;
                return true;
            }
        }

        entry = null!;
        return false;
    }
}
