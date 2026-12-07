// Copyright (c) Richasy. All rights reserved.

using System.Reflection;

using Sprout.Graphics;

namespace Rodel.Timer.Theming;

/// <summary>
/// Loads and caches the app's embedded logo asset so packaged (MSIX) and loose builds resolve identically.
/// </summary>
internal static class TimerAssets
{
    private const string AppLogoResourceName = "Rodel.Timer.AppLogo.png";

    private static readonly Lock Gate = new();
    private static ImageSource? _appLogo;
    private static ImageHandle? _appLogoHandle;

    /// <summary>Gets the shared reference-stable logo handle for views that rebuild.</summary>
    /// <returns>The shared logo handle.</returns>
    public static ImageHandle AppLogoHandle()
    {
        lock (Gate)
        {
            return _appLogoHandle ??= new ImageHandle(_appLogo ??= LoadLogoSource());
        }
    }

    private static ImageSource LoadLogoSource()
    {
        Assembly assembly = typeof(TimerAssets).Assembly;
        using Stream stream = assembly.GetManifestResourceStream(AppLogoResourceName)
            ?? throw new InvalidOperationException($"The embedded app-logo resource '{AppLogoResourceName}' is missing.");

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return ImageSource.FromBytes(buffer.ToArray());
    }
}
