// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.History;
using Rodel.Timer.Core.Settings;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// Reactive timer surface owning the in-progress session title, the 1-second display tick timer,
/// start/stop orchestration, and the live branch between <see cref="NormalTimerView"/> and
/// <see cref="CompactTimerView"/>.
/// </summary>
public sealed partial class TimerSurface : Control
{
    private readonly WindowSession _session;
    private readonly TimerAppStore _store;
    private readonly Action _onShowFoldersPanel;
    private readonly Action _onShowHistoryPanel;
    private readonly Action _onStartOrStop;
    private readonly Action<string> _onSetSessionTitle;

    /// <summary>Creates the reactive timer surface.</summary>
    /// <param name="session">The window session providing viewport metrics, presenter state, and announcements.</param>
    /// <param name="store">The reactive application store owning timing and workspace state.</param>
    /// <param name="onShowFoldersPanel">Opens the Folders side panel from the footer.</param>
    /// <param name="onShowHistoryPanel">Opens the History side panel from the footer.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TimerSurface(
        WindowSession session,
        TimerAppStore store,
        Action onShowFoldersPanel,
        Action onShowHistoryPanel)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _onShowFoldersPanel = onShowFoldersPanel ?? throw new ArgumentNullException(nameof(onShowFoldersPanel));
        _onShowHistoryPanel = onShowHistoryPanel ?? throw new ArgumentNullException(nameof(onShowHistoryPanel));
        _onStartOrStop = StartOrStop;
        _onSetSessionTitle = SetSessionTitle;
        SessionTitle = string.Empty;
    }

    /// <summary>The in-progress session title being edited; UI-only until a running session stops.</summary>
    public partial string SessionTitle { get; private set; }

    /// <summary>The compact or full timer workspace, chosen by the live compact-overlay presenter flag.</summary>
    public Ui Body => Overlay([
        When(
            _session.IsCompactPresenter,
            new CompactTimerView(
                CompactLayout,
                new CompactContextView(SelectedFolderName, _store.IsRunning, CompactLayout.ClockSize),
                new ClockFace(_store.Elapsed, CompactLayout.ClockSize, IsClockAnimated, Centered: false),
                new StartStopButton(_store.IsRunning, CompactLayout.ActionSize, _onStartOrStop, ShowLabel: false)),
            new NormalTimerView(
                new NormalTimerStageView(
                    NormalLayout,
                    new NormalClockBlockView(
                        NormalLayout,
                        TimerAppearance.Capture(),
                        new ClockFace(_store.Elapsed, NormalLayout.ClockSize, IsClockAnimated, Centered: true),
                        _store.IsRunning),
                    new SessionTitleField(SessionTitle, _onSetSessionTitle),
                    new StartStopButton(_store.IsRunning, TimerVisuals.Height.PrimaryAction, _onStartOrStop, ShowLabel: true)),
                new NormalTimerFooterView(
                    NormalLayout,
                    SelectedFolderName,
                    FocusSummary,
                    FallbackStatus,
                    new FooterPanelActions(ShowPanelCommands, _onShowFoldersPanel, _onShowHistoryPanel))))
    ]);

    /// <summary>Updates the in-progress session title being edited.</summary>
    /// <param name="title">The edited title text.</param>
    public void SetSessionTitle(string title) => SessionTitle = title ?? string.Empty;

    /// <summary>Starts or stops the timer, clearing the session title on stop and announcing the transition.</summary>
    public void StartOrStop()
    {
        if (!_store.Bootstrap.IsSuccess)
        {
            return;
        }

        if (_store.IsRunning)
        {
            string title = string.IsNullOrWhiteSpace(SessionTitle)
                ? Resources.UntitledSession
                : SessionTitle.Trim();
            TimerEntry entry = _store.StopTimer(title);
            SessionTitle = string.Empty;
            string clock = TimerFormat.Clock(TimeSpan.FromSeconds(entry.DurationSeconds));
            _session.Announce(string.Format(
                WindowPreferences.FormatCulture,
                Resources.TimerStoppedAnnouncement,
                clock));
        }
        else
        {
            _store.StartTimer();
            _session.Announce(Resources.TimerStartedAnnouncement);
        }
    }

    /// <inheritdoc/>
    protected override IDisposable? OnMounted()
    {
        DispatcherQueueTimer timer = DispatcherQueue.GetForCurrentThread().CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.IsRepeating = true;
        timer.Tick += OnTick;
        timer.Start();
        return new TickSubscription(timer, OnTick);
    }

    private void OnTick(object? sender, EventArgs e) => _store.Tick();

    private TimerNormalLayout NormalLayout =>
        TimerNormalLayoutResolver.Resolve(_session.ViewportWidth, _session.ViewportHeight);

    private TimerCompactLayout CompactLayout =>
        TimerCompactLayoutResolver.Resolve(_session.ViewportWidth, _session.ViewportHeight);

    private TimerPreferences Preferences =>
        _store.Bootstrap.IsSuccess ? _store.Preferences : TimerPreferences.Default;

    private string SelectedFolderName =>
        _store.Bootstrap.IsSuccess ? _store.SelectedFolder.Name : string.Empty;

    private TimeSpan TodayTotal =>
        _store.Bootstrap.IsSuccess ? _store.TodayTotal : TimeSpan.Zero;

    private bool IsClockAnimated => Preferences.ClockAnimationEnabled;

    private bool ShowPanelCommands =>
        _store.Bootstrap.IsSuccess && _store.Preferences.LayoutMode == TimerLayoutMode.SidePanel;

    private string FocusSummary => string.Format(
        WindowPreferences.FormatCulture,
        "\u2066{0} / {1}\u2069 {2}",
        TimerFormat.WholeMinutes(TodayTotal),
        Preferences.DailyTargetMinutes,
        Resources.MinutesUnit);

    private string FallbackStatus =>
        _session.IsBackgroundFallback ? _session.FormatBackgroundStatus(Preferences.Background) : string.Empty;

    private sealed class TickSubscription(DispatcherQueueTimer timer, EventHandler handler) : IDisposable
    {
        private DispatcherQueueTimer? _timer = timer;

        public void Dispose()
        {
            if (_timer is null)
            {
                return;
            }

            _timer.Stop();
            _timer.Tick -= handler;
            _timer = null;
        }
    }
}
