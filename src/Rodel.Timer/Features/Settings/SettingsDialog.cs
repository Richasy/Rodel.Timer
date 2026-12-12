// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;

using Sprout.Controls;
using Sprout.Semantics;

namespace Rodel.Timer.Features.Settings;

/// <summary>
/// Owns presentation of the live Settings dialog over <see cref="WindowSession"/>, <see cref="TimerAppStore"/>,
/// and <see cref="WindowPreferences"/>.
/// </summary>
public sealed class SettingsDialog
{
    private readonly WindowSession _session;
    private readonly TimerAppStore _store;
    private readonly WindowPreferences _preferences;
    private readonly IReadOnlyList<FontChoice> _fonts;

    /// <summary>Creates the settings dialog coordinator.</summary>
    /// <param name="session">The window session used to host the dialog and report save errors.</param>
    /// <param name="store">The reactive application store owning persisted preferences.</param>
    /// <param name="preferences">The window preference applier that persists and applies live presentation settings.</param>
    /// <param name="fonts">The available UI font choices shown in the font picker.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public SettingsDialog(
        WindowSession session,
        TimerAppStore store,
        WindowPreferences preferences,
        IReadOnlyList<FontChoice> fonts)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        _fonts = fonts ?? throw new ArgumentNullException(nameof(fonts));
    }

    /// <summary>Opens the settings dialog (theme, background, layout, clock animation, font, daily target, and language apply immediately).</summary>
    public async void Show()
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        try
        {
            ContentDialog dialog = null!;

            // On an in-dialog language switch, relabel the dialog's live-settable chrome (title + close button) so the
            // whole surface follows the new language without a hide/reopen. The dialog Pane keeps a stable AutomationId
            // (below) and no explicit Name, so it is named by the live-updating Title.
            dialog = new ContentDialog()
                .Title(Resources.Settings)
                .Content(() => new SettingsControl(
                    _store,
                    _preferences,
                    _fonts,
                    () =>
                    {
                        _ = dialog
                            .Title(Resources.Settings)
                            .CloseButtonText(Resources.Done);
                    }))
                .CloseButtonText(Resources.Done)
                .DefaultButton(ContentDialogButton.Close)
                .Automation(new AutomationInfo { AutomationId = TimerAutomationIds.SettingsDialog });
            await dialog.ShowAsync(_session.Window).ConfigureAwait(true);
        }
        catch (Exception exception) when (IsDataException(exception))
        {
            _session.ShowSaveError(exception.Message);
        }
    }

    private static bool IsDataException(Exception exception) =>
        exception is TimerDataException or IOException or UnauthorizedAccessException;
}
