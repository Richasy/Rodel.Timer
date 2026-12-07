// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.Settings;
using Rodel.Timer.Presentation;

using Sprout;
using Sprout.Graphics;
using Sprout.Popups;
using Sprout.Reactive;
using Sprout.Reconcile;
using Sprout.Semantics;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Owns the single active chrome-less side-panel popup (handle, anchor bounds, enter/exit slide timing, and cleanup).
/// </summary>
[Store]
public sealed partial class PanelHost
{
    private static readonly TimeSpan FrameDelay = TimeSpan.FromMilliseconds(16);

    private readonly WindowSession _session;
    private readonly TimerAppStore _store;

    private PopupHandle? _handle;
    private DispatcherQueueTimer? _timer;
    private bool _exiting;

    /// <summary>Creates the side-panel popup host.</summary>
    /// <param name="session">The window session providing viewport bounds and the popup host.</param>
    /// <param name="store">The application store checked for layout mode and readiness.</param>
    public PanelHost(WindowSession session, TimerAppStore store)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    /// <summary>Whether the active panel has settled on screen, driving its slide and fade transitions.</summary>
    public partial bool IsShown { get; private set; }

    /// <summary>Resolves the live client-space footprint for <paramref name="side"/>, mirroring edges in RTL.</summary>
    /// <param name="side">The logical docked edge (Left = Folders, Right = History).</param>
    /// <returns>The resolved physical panel footprint.</returns>
    public TimerSidePanelLayout ResolveLayout(TimerSidePanelSide side) =>
        TimerSidePanelLayoutResolver.Resolve(
            _session.ViewportWidth,
            _session.ViewportHeight,
            _session.Window.TitleBarHeight,
            TimerNormalLayoutResolver.Resolve(_session.ViewportWidth, _session.ViewportHeight).FooterHeight,
            TimerSidePanelLayoutResolver.ResolvePhysicalSide(
                side,
                _session.Window.FlowDirection == FlowDirection.RightToLeft));

    /// <summary>Opens a side panel docked to <paramref name="side"/> hosting the view built by <paramref name="createContent"/>.</summary>
    /// <param name="side">The docked edge.</param>
    /// <param name="createContent">Factory that receives a close callback and returns the inner pane view.</param>
    public void Show(TimerSidePanelSide side, Func<Action, AnyView> createContent)
    {
        ArgumentNullException.ThrowIfNull(createContent);

        if (!_store.Bootstrap.IsSuccess
            || _session.IsCompactPresenter
            || _store.Preferences.LayoutMode != TimerLayoutMode.SidePanel
            || _handle is not null
            || !CanShow())
        {
            return;
        }

        AnyView content = createContent(Close);
        var frame = new SidePanelFrame(this, side, () => content);

        _exiting = false;
        IsShown = false;
        _handle = _session.Window.Popups.OpenLive(
            frame,
            new SidePanelAnchorProvider(this, side),
            PopupPlacement.Full,
            isLightDismissEnabled: true,
            gap: 0f,
            chrome: null,
            onClosing: OnPanelClosing,
            takeFocus: true,
            automation: new PopupAutomation(SemanticsRole.Pane, SidePanelAutomation(side)));
        _handle.Closed += ClearState;

        ScheduleStep(FrameDelay, () => IsShown = true);
    }

    /// <summary>Requests panel closure through its exit slide transition.</summary>
    public void Close() => _handle?.Close();

    /// <summary>Closes any open panel immediately without running its exit transition.</summary>
    public void CloseImmediately()
    {
        if (_handle is null)
        {
            return;
        }

        _exiting = true;
        _handle.Close();
        ClearState();
    }

    private bool CanShow() => TimerSidePanelLayoutResolver.CanShow(
        _session.ViewportWidth,
        _session.ViewportHeight,
        _session.Window.TitleBarHeight,
        TimerNormalLayoutResolver.Resolve(_session.ViewportWidth, _session.ViewportHeight).FooterHeight);

    private bool OnPanelClosing()
    {
        if (_exiting)
        {
            return false;
        }

        _exiting = true;
        IsShown = false;
        ScheduleStep(SidePanelCard.SlideDuration, () => _handle?.Close());
        return true;
    }

    private void ClearState()
    {
        _timer?.Stop();
        _timer = null;
        _handle = null;
        _exiting = false;
        IsShown = false;
    }

    private void ScheduleStep(TimeSpan delay, Action step)
    {
        _timer?.Stop();
        DispatcherQueueTimer timer = DispatcherQueue.GetForCurrentThread().CreateTimer();
        _timer = timer;
        timer.Interval = delay;
        timer.IsRepeating = false;
        timer.Tick += OnTick;
        timer.Start();

        void OnTick(object? sender, EventArgs e)
        {
            timer.Tick -= OnTick;
            timer.Stop();
            if (!ReferenceEquals(_timer, timer))
            {
                return;
            }

            _timer = null;
            step();
        }
    }

    private static AutomationInfo SidePanelAutomation(TimerSidePanelSide side) =>
        side == TimerSidePanelSide.Left
            ? new AutomationInfo { Name = Resources.Folders, AutomationId = TimerAutomationIds.FoldersPanel }
            : new AutomationInfo { Name = Resources.History, AutomationId = TimerAutomationIds.HistoryPanel };

    partial void OnDispose() => CloseImmediately();

    private sealed class SidePanelAnchorProvider(PanelHost owner, TimerSidePanelSide side) : IPopupAnchorProvider
    {
        public PopupAnchorSnapshot? GetSnapshot()
        {
            if (!owner.CanShow())
            {
                return null;
            }

            TimerSidePanelLayout layout = owner.ResolveLayout(side);
            Rect bounds = Rect.FromXywh(layout.Left, layout.Top, layout.Width, layout.Height);
            return new PopupAnchorSnapshot(bounds, bounds);
        }
    }
}
