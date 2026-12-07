// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Settings;

/// <summary>
/// The About settings section: an expander (app icon, name, and version) whose expanded row shows the app
/// description and a link to the open-source repository. Uses paint-time theme tokens so theme changes repaint
/// in place without threading theme snapshots.
/// </summary>
[View]
public readonly partial record struct AboutSettingsView
{
    internal const string OpenSourceUri = "https://github.com/Richasy/Rodel.Timer";

    /// <summary>The About expander.</summary>
    public Ui Body => SettingsExpander(Resources.AppName)
        .Icon(new ImageIcon(TimerAssets.AppLogoHandle()) { Size = new Size(20f, 20f) })
        .WrapThreshold(SettingsControl.CardWrapThreshold)
        .Content(
            Text(
                $"v{StartupNotices.DisplayVersion}",
                new TextFormat(TextFormat.DefaultFontFamily, 13f, TextFormat.NormalWeight))
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary)))
        .Items(
            SettingsCard(
                Resources.AppDescription,
                HyperlinkButton(Resources.OpenOnGitHub)
                    .OnClick(() => TimerLauncher.OpenUrl(OpenSourceUri)))
                .Automation(OpenSourceAutomation));

    internal static AutomationInfo OpenSourceAutomation => new()
    {
        Name = Resources.AppDescription,
        HelpText = Resources.OpenSourceHelp,
        AutomationId = TimerAutomationIds.SettingsOpenSource,
    };
}
