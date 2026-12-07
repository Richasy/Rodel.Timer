// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Bootstrap;
using Rodel.Timer.Core.Persistence;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Shell;

/// <summary>
/// Presents one-shot startup notices (legacy migration warnings and What's New release notes) after bootstrap.
/// </summary>
internal static class StartupNotices
{
    /// <summary>The current product version compared against the persisted last-seen version.</summary>
    internal const string CurrentVersion = "2.2609.2.0";

    /// <summary>The release described by <see cref="Resources.WhatsNewBody"/>.</summary>
    internal const string WhatsNewVersion = "2.2609.2.0";

    /// <summary>Four-part version string shown on the About surface.</summary>
    internal static string DisplayVersion { get; } = ResolveDisplayVersion();

    /// <summary>Shows any applicable migration warnings and What's New dialog in sequence.</summary>
    /// <param name="window">The hosting window.</param>
    /// <param name="store">The loaded application store.</param>
    /// <param name="onSaveError">Callback invoked if recording the seen version fails.</param>
    public static async Task ShowAsync(Window window, TimerAppStore store, Action<string> onSaveError)
    {
        if (!store.Bootstrap.IsSuccess)
        {
            return;
        }

        try
        {
            TimerBootstrapResult bootstrap = store.Bootstrap.Value!;
            if (bootstrap.Origin == TimerBootstrapOrigin.Migrated && bootstrap.Warnings.Count > 0)
            {
                await ShowMigrationWarningsAsync(window, bootstrap.Warnings).ConfigureAwait(true);
            }

            await ApplyWhatsNewAsync(window, store, bootstrap.Origin).ConfigureAwait(true);
        }
        catch (Exception exception) when (
            exception is TimerDataException or IOException or UnauthorizedAccessException)
        {
            onSaveError(exception.Message);
        }
    }

    private static async Task ShowMigrationWarningsAsync(Window window, IReadOnlyList<string> warnings)
    {
        string countText = warnings.Count.ToString(WindowPreferences.FormatCulture);
        string header = string.Format(WindowPreferences.FormatCulture, Resources.MigrationWarnings, countText);
        string body = string.Join(
            Environment.NewLine,
            new[] { header }.Concat(warnings.Select(static warning => "\u2022 " + warning)));

        var dialog = new ContentDialog
        {
            Title = Resources.MigrationWarningsTitle,
            Content = () => Text(body, TimerVisuals.TextFormats.DialogBody),
            CloseButtonText = Resources.Done,
            DefaultButton = ContentDialogButton.Close,
        };
        await dialog.ShowAsync(window).ConfigureAwait(true);
    }

    private static async Task ApplyWhatsNewAsync(Window window, TimerAppStore store, TimerBootstrapOrigin origin)
    {
        WhatsNewAction action = WhatsNewPolicy.Decide(
            origin,
            store.Preferences.LastSeenVersion,
            CurrentVersion,
            WhatsNewVersion);

        switch (action)
        {
            case WhatsNewAction.Show:
                var dialog = new ContentDialog
                {
                    Title = Resources.WhatsNewTitle,
                    Content = () => Text(Resources.WhatsNewBody, TimerVisuals.TextFormats.DialogBody),
                    CloseButtonText = Resources.Done,
                    DefaultButton = ContentDialogButton.Close,
                };
                await dialog.ShowAsync(window).ConfigureAwait(true);
                store.UpdateLastSeenVersion(CurrentVersion);
                break;

            case WhatsNewAction.RecordOnly:
                store.UpdateLastSeenVersion(CurrentVersion);
                break;

            case WhatsNewAction.None:
            default:
                break;
        }
    }

    private static string ResolveDisplayVersion()
    {
        if (PackageIdentity.IsPackaged)
        {
            Windows.ApplicationModel.PackageVersion version = Windows.ApplicationModel.Package.Current.Id.Version;
            return $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
        }

        Version parsed = Version.Parse(CurrentVersion);
        return $"{parsed.Major}.{parsed.Minor}.{(parsed.Build < 0 ? 0 : parsed.Build)}.{(parsed.Revision < 0 ? 0 : parsed.Revision)}";
    }
}
