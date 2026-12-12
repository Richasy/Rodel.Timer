// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.AppData;
using Rodel.Timer.Core.Bootstrap;
using Rodel.Timer.Core.Migration;
using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Features.Folders;
using Rodel.Timer.Features.History;
using Rodel.Timer.Features.Settings;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Features.Timer;
using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Backend.D2D;
using Sprout.Graphics;
using Sprout.Hosting;
using Sprout.Reconcile;

namespace Rodel.Timer;

/// <summary>
/// The Rodel Timer application entry point. It opens the main window, wires the window session,
/// preference coordinator, side-panel host, feature coordinators, and reactive <see cref="TimerAppStore"/>,
/// starts background bootstrap, and owns the save-on-close lifecycle.
/// </summary>
public sealed class App : Application, IDisposable
{
    private static readonly Size DefaultWindowSize = new(1100f, 720f);
    private static readonly Size MinimumWindowSize = new(480f, 460f);

    private Window _window = null!;
    private TimerAppStore _store = null!;
    private WindowSession _session = null!;
    private PanelHost _panelHost = null!;
    private WindowPreferences _preferences = null!;
    private ShellRoot _shellRoot = null!;
    private bool _forceClose;
    private bool _storeDisposed;

    /// <summary>Disposes owned stores and the root shell control.</summary>
    public void Dispose()
    {
        DisposeStore();
        _panelHost?.Dispose();
        _session?.Dispose();
        _shellRoot?.Dispose();
    }

    /// <inheritdoc/>
    protected override void OnLaunched(LaunchEventArgs e)
    {
        string startupLanguage = WindowPreferences.ApplyStartupLanguage();

        _window = OpenWindow(new WindowSpec
        {
            Title = Resources.AppName,
            Size = DefaultWindowSize,
            MinSize = MinimumWindowSize,
            TitleBarHeight = TitleBarHeight.Tall,
            SystemBackdrop = SystemBackdrop.Mica,
            FlowDirection = LanguageResolver.IsRightToLeft(startupLanguage)
                ? FlowDirection.RightToLeft
                : FlowDirection.LeftToRight,
            Placement = WindowPlacementCoordinator.LoadOverlappedForStartup(
                TimerCompactLayoutResolver.MaximumClientSize),
        });

        TimerDataBootstrapper bootstrapper = Services.GetRequiredService<TimerDataBootstrapper>();
        TimerDataRepository repository = Services.GetRequiredService<TimerDataRepository>();
        TimeProvider timeProvider = Services.GetRequiredService<TimeProvider>();

        _store = new TimerAppStore(
            bootstrapper.LoadAsync,
            repository.SaveAsync,
            timeProvider,
            TimeZoneInfo.Local,
            new DispatcherQueueScheduler(DispatcherQueue));

        _session = new WindowSession(_window);
        _panelHost = new PanelHost(_session, _store);
        _session.CompactEntered += _panelHost.CloseImmediately;
        _preferences = new WindowPreferences(_session, _store, _panelHost.CloseImmediately);

        var folderDialogs = new FolderDialogs(_session, _store);
        var historyDialogs = new HistoryDialogs(_session, _store);
        var settingsDialog = new SettingsDialog(_session, _store, _preferences, LoadFontChoices());

        var timerSurface = new TimerSurface(
            _session,
            _store,
            () => _panelHost.Show(TimerSidePanelSide.Left, close => new AnyView(new FolderPaneHostView(_store, folderDialogs, close))),
            () => _panelHost.Show(TimerSidePanelSide.Right, _ => new AnyView(new HistoryPaneHostView(_store, historyDialogs))));

        _shellRoot = new ShellRoot(_session, _preferences, _store, timerSurface);

        _window.SizeChanged += OnSizeChanged;
        _window.StateChanged += OnStateChanged;
        _window.PresenterChanged += OnPresenterChanged;
        _window.Closing += OnClosing;
        _window.Closed += OnClosed;
        SystemLanguageChanged += OnSystemLanguageChanged;

        _window.SetContent(_shellRoot);
        _window.SetTitleBarContent(new TimerTitleBarControl(
            _session,
            _store,
            close => new FolderPane(_store, folderDialogs, close),
            () => new HistoryPane(_store, historyDialogs),
            settingsDialog.Show));
        _window.Show();
        _session.SetViewportSize(_window.ClientSize.Width, _window.ClientSize.Height);

        LoadDataAsync();
    }

    /// <inheritdoc/>
    protected override void OnActivated(AppActivationArguments args)
    {
    }

    private async void LoadDataAsync()
    {
        try
        {
            await _store.LoadAsync().ConfigureAwait(true);
        }
        catch (Exception exception) when (
            exception is TimerDataException
                or LegacyDataMigrationException
                or LegacyDataAccessException
                or InvalidOperationException)
        {
            return;
        }

        if (_storeDisposed || !_store.Bootstrap.IsSuccess)
        {
            return;
        }

        _shellRoot.OnDataLoaded();
    }

    private void OnSizeChanged(object? sender, WindowSizeChangedEventArgs e) =>
        _session.SetViewportSize(e.Size.Width, e.Size.Height);

    private void OnStateChanged(object? sender, EventArgs e) =>
        _session.SetWindowMaximized(_window.State == WindowState.Maximized);

    private void OnPresenterChanged(object? sender, EventArgs e) =>
        _session.SetCompactPresenter(_window.Presenter.Kind == WindowPresenterKind.CompactOverlay);

    private void OnSystemLanguageChanged(object? sender, SystemLanguageChangedEventArgs e) =>
        _preferences.OnSystemLanguageChanged();

    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        WindowPlacementCoordinator.SaveCurrent(_window);

        if (_forceClose)
        {
            return;
        }

        e.Cancel = true;

        try
        {
            await _store.CloseAsync().ConfigureAwait(true);
        }
        catch (Exception exception) when (
            exception is TimerDataException or IOException or UnauthorizedAccessException)
        {
            _session.ShowSaveError(exception.Message);
            return;
        }

        _forceClose = true;
        DisposeStore();
        _window.Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _panelHost.CloseImmediately();
        DisposeStore();
    }

    private void DisposeStore()
    {
        if (_storeDisposed)
        {
            return;
        }

        _storeDisposed = true;
        _store.Dispose();
    }

    private static List<FontChoice> LoadFontChoices()
    {
        List<FontChoice> choices = [];
        foreach (SystemFontFamily family in SystemFontCatalog.GetFamilies())
        {
            choices.Add(new FontChoice(family.DisplayName, family.FamilyName));
        }

        return choices;
    }
}
