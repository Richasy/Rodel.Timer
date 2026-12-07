// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Migration;
using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Features.Timer;
using Rodel.Timer.Presentation;

using Sprout;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// The thin root composition control that hosts the ready <see cref="TimerSurface"/> and overlays
/// the loading or blocking-error surface when workspace bootstrap or persistence fails.
/// </summary>
public sealed partial class ShellRoot : Control
{
    private readonly WindowSession _session;
    private readonly WindowPreferences _preferences;
    private readonly TimerAppStore _store;
    private readonly TimerSurface _timerSurface;

    /// <summary>Creates the shell root control.</summary>
    /// <param name="session">The window session owning save-error state and native window access.</param>
    /// <param name="preferences">The live preference applier.</param>
    /// <param name="store">The reactive application store.</param>
    /// <param name="timerSurface">The resident timer workspace surface.</param>
    public ShellRoot(
        WindowSession session,
        WindowPreferences preferences,
        TimerAppStore store,
        TimerSurface timerSurface)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _timerSurface = timerSurface ?? throw new ArgumentNullException(nameof(timerSurface));
    }

    /// <summary>The resident timer surface with conditional loading and blocking-message overlays.</summary>
    public Ui Body => Overlay([
        _timerSurface,
        When(IsBootstrapping, new TimerLoadingView()),
        When(HasBlockingMessage, new TimerMessageView(MessageTitle, MessageDetail, Retry))
    ]);

    /// <summary>Applies loaded preferences and shows any one-shot startup notices.</summary>
    public async void OnDataLoaded()
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        _session.ClearSaveError();
        _preferences.ApplyLoaded(_store.Preferences);
        await StartupNotices.ShowAsync(_session.Window, _store, _session.ShowSaveError).ConfigureAwait(true);
    }

    /// <summary>Retries a failed save flush or a failed workspace bootstrap.</summary>
    public async void Retry()
    {
        if (_session.SaveErrorMessage.Length > 0)
        {
            try
            {
                await _store.FlushSaveAsync().ConfigureAwait(true);
                _store.SaveState.Rethrow();
                _session.ClearSaveError();
            }
            catch (Exception exception) when (
                exception is TimerDataException or IOException or UnauthorizedAccessException)
            {
                _session.ShowSaveError(exception.Message);
            }

            return;
        }

        if (_store.Bootstrap.IsError)
        {
            try
            {
                await _store.LoadAsync().ConfigureAwait(true);
                OnDataLoaded();
            }
            catch (Exception exception) when (
                exception is TimerDataException
                    or LegacyDataMigrationException
                    or LegacyDataAccessException
                    or InvalidOperationException)
            {
            }
        }
    }

    private bool IsBootstrapping => !_store.Bootstrap.IsSuccess && !_store.Bootstrap.IsError;

    private bool HasBlockingMessage => _store.Bootstrap.IsError || _session.SaveErrorMessage.Length > 0;

    private string MessageTitle =>
        _session.SaveErrorMessage.Length > 0 ? Resources.SaveFailed : Resources.DataLoadErrorTitle;

    private string MessageDetail =>
        _session.SaveErrorMessage.Length > 0 ? _session.SaveErrorMessage : _store.Bootstrap.Error?.Message ?? string.Empty;
}
