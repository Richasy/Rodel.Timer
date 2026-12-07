// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>The controlled title-bar toggle for full-window always-on-top pinning.</summary>
/// <param name="IsPinned">Whether the window is currently pinned above other windows.</param>
/// <param name="OnSetPinned">Applies the toggled pin state.</param>
[View]
public readonly partial record struct WindowPinToggleView(
    bool IsPinned,
    Action<bool?> OnSetPinned)
{
    /// <summary>The subtle Pin/PinOff toggle button with state-dependent tooltip and UIA metadata.</summary>
    public Ui Body => Overlay([
        ToggleButton(
            Icon.Fluent(
                IsPinned ? FluentSymbol.PinOff : FluentSymbol.Pin,
                IsPinned ? FluentIconVariant.Filled : FluentIconVariant.Regular,
                TimerVisuals.IconSize.Medium),
            IsPinned,
            TimerVisuals.GhostTogglePalette)
            .OnToggled(OnSetPinned)
            .Style(TimerVisuals.ToggleButtons.Icon)
            .Width(TimerVisuals.Height.Icon)
            .Height(TimerVisuals.Height.Icon)
            .VAlign(VerticalAlignment.Center)
            .AccessKey("P")
            .ToolTip(IsPinned ? Resources.UnpinWindow : Resources.PinWindow)
            .Automation(PinAutomation)
    ]);

    internal AutomationInfo PinAutomation => new()
    {
        Name = IsPinned ? Resources.UnpinWindow : Resources.PinWindow,
        HelpText = IsPinned ? Resources.UnpinWindowHelp : Resources.PinWindowHelp,
        AutomationId = TimerAutomationIds.PinWindow,
        AccessKey = "P",
    };
}

/// <summary>The trailing title-bar window commands: compact overlay, pin toggle, and settings.</summary>
/// <param name="PinBehavior">Resolved pin/maximize visibility rules.</param>
/// <param name="IsWindowPinned">Whether the window is currently pinned.</param>
/// <param name="OnToggleCompact">Enters compact overlay mode.</param>
/// <param name="OnSetPinned">Applies the toggled pin state.</param>
/// <param name="OnShowSettings">Opens the settings dialog.</param>
[View]
public readonly partial record struct TitleBarWindowCommands(
    TimerWindowPinBehavior PinBehavior,
    bool IsWindowPinned,
    Action OnToggleCompact,
    Action<bool?> OnSetPinned,
    Action OnShowSettings)
{
    /// <summary>The responsive cluster of trailing window commands.</summary>
    public Ui Body => Row([
        When(
            PinBehavior.ShowCompactOverlayButton,
            new IconActionButton(
                FluentSymbol.ContractUpRight,
                OnToggleCompact,
                Resources.CompactOverlay,
                CompactAutomation)),
        When(
            PinBehavior.ShowPinButton,
            new WindowPinToggleView(IsWindowPinned, OnSetPinned)),
        new IconActionButton(
            FluentSymbol.Settings,
            OnShowSettings,
            Resources.Settings,
            SettingsAutomation)
    ]).Spacing(TimerVisuals.Spacing.Small);

    internal static AutomationInfo CompactAutomation => new()
    {
        Name = Resources.CompactOverlay,
        HelpText = Resources.CompactOverlayHelp,
        AutomationId = TimerAutomationIds.Compact,
    };

    internal static AutomationInfo SettingsAutomation => new()
    {
        Name = Resources.Settings,
        HelpText = Resources.SettingsHelp,
        AutomationId = TimerAutomationIds.Settings,
        AccessKey = "S",
    };
}
