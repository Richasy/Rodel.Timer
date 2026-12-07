// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Graphics;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.History;

/// <summary>
/// Renders one folder choice (leading Fluent icon + ellipsized folder name) inside both the closed faceplate
/// and drop-down rows of <see cref="MoveHistoryContent"/>'s target-folder combo box.
/// </summary>
/// <param name="Folder">The folder to display.</param>
[View]
internal readonly partial record struct MoveFolderItemView(TimerFolder Folder)
{
    internal static readonly TextFormat LabelFormat = new TextFormat(
        TextFormat.DefaultFontFamily,
        14f,
        TextFormat.NormalWeight) with
    {
        Trimming = TextTrimming.CharacterEllipsis,
    };

    public Ui Body => Row([
        Icon.Fluent(FolderIconCatalog.Resolve(Folder.Icon), FluentIconVariant.Regular, 14f)
            .VAlign(VerticalAlignment.Center),
        Text(Folder.Name, LabelFormat)
            .Weight(1f)
            .MinContentWidth(0f)
            .VAlign(VerticalAlignment.Center)
    ]).Spacing(TimerVisuals.Spacing.Small).VAlign(VerticalAlignment.Center);
}

/// <summary>
/// The live content of the move-session dialog — a single combo box listing every folder the session can be moved to.
/// It owns the chosen folder index as reactive state; the host reads <see cref="SelectedFolderId"/> on commit.
/// </summary>
public sealed partial class MoveHistoryContent : Control
{
    private static readonly TextFormat HeadingFormat = new(
        TextFormat.DefaultFontFamily,
        13f,
        TextFormat.SemiBoldWeight);

    private readonly IReadOnlyList<TimerFolder> _folders;
    private readonly Action<int> _onSelectionChanged;

    /// <summary>Creates the move-session content over the current folders.</summary>
    /// <param name="folders">The folders the session can be moved to.</param>
    /// <param name="currentFolderId">The folder the session currently lives in (the initial selection).</param>
    /// <exception cref="ArgumentNullException"><paramref name="folders"/> is <see langword="null"/>.</exception>
    public MoveHistoryContent(IReadOnlyList<TimerFolder> folders, Guid currentFolderId)
    {
        _folders = folders ?? throw new ArgumentNullException(nameof(folders));
        _onSelectionChanged = OnSelectionChanged;

        int index = 0;
        for (int i = 0; i < _folders.Count; i++)
        {
            if (_folders[i].Id == currentFolderId)
            {
                index = i;
                break;
            }
        }

        SelectedIndex = index;
    }

    /// <summary>The selected target-folder index into the offered folders.</summary>
    public partial int SelectedIndex { get; private set; }

    /// <summary>The selected target folder's id, or <see cref="Guid.Empty"/> when there are no folders.</summary>
    public Guid SelectedFolderId =>
        SelectedIndex >= 0 && SelectedIndex < _folders.Count ? _folders[SelectedIndex].Id : Guid.Empty;

    /// <summary>The move-to heading over the target-folder combo box.</summary>
    public Ui Body => Overlay([
        Column([
            Text(Resources.MoveToFolder, HeadingFormat)
                .Foreground(Brush.Theme(ThemeColorToken.TextFillColorSecondary)),
            ComboBox(_folders, static f => f.Name, static f => new MoveFolderItemView(f))
                .SelectedIndex(SelectedIndex)
                .OnSelectionChanged(_onSelectionChanged)
                .MaxDropDownHeight(320f)
                .Automation(FolderAutomation)
        ]).Spacing(TimerVisuals.Spacing.Small).Width(TimerVisuals.MaxWidth.Caption)
    ]);

    internal static AutomationInfo FolderAutomation => new()
    {
        Name = Resources.MoveToFolder,
        AutomationId = TimerAutomationIds.MoveHistoryFolder,
    };

    private void OnSelectionChanged(int index) => SelectedIndex = index;
}
