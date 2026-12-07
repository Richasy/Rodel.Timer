// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.History;
using Rodel.Timer.Features.Shell;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Graphics;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.History;

/// <summary>
/// The live content of the session-details dialog — the editable title and note over the read-only folder, recorded
/// time, and duration of one history entry. It owns the edited title and comment as reactive state; the host reads
/// <see cref="Title"/> and <see cref="Comment"/> on commit.
/// </summary>
public sealed partial class HistoryDetailsContent : Control
{
    private readonly TimerEntry _entry;
    private readonly string _folderName;
    private readonly string _duration;
    private readonly Action<string> _onTitleChanged;
    private readonly Action<string> _onCommentChanged;

    /// <summary>Creates the details content for one entry.</summary>
    /// <param name="entry">The history entry to show and edit.</param>
    /// <param name="folderName">The display name of the entry's owning folder.</param>
    /// <exception cref="ArgumentNullException"><paramref name="entry"/> is <see langword="null"/>.</exception>
    public HistoryDetailsContent(TimerEntry entry, string folderName)
    {
        ArgumentNullException.ThrowIfNull(entry);

        _entry = entry;
        Title = entry.Title;
        Comment = entry.Comment ?? string.Empty;
        _folderName = folderName ?? string.Empty;
        _duration = TimerFormat.Clock(entry.Duration);
        _onTitleChanged = SetTitle;
        _onCommentChanged = SetComment;
    }

    /// <summary>The edited session title (read by the host on commit).</summary>
    public partial string Title { get; private set; }

    /// <summary>Raised (with the new title) whenever the edited title changes, so the host can enable/disable its commit button.</summary>
    public event Action<string>? TitleChanged;

    /// <summary>The edited session note, trimmed by the entry on commit (read by the host on commit).</summary>
    public partial string Comment { get; private set; }

    /// <summary>The title editor, read-only session metadata summary card, and multiline comment editor.</summary>
    public Ui Body => Overlay([
        Column([
            Column([
                new DialogFieldLabel(Resources.SessionTitle),
                TextBox()
                    .Text(Title)
                    .OnTextChanged(_onTitleChanged)
                    .Placeholder(Resources.SessionTitlePlaceholder)
                    .Automation(TitleAutomation)
            ]).Spacing(TimerVisuals.Spacing.XSmall),
            Border(
                Column([
                    new MetadataRowView(Resources.Folders, _folderName),
                    new MetadataRowView(Resources.RecordedAt, RecordedAt),
                    new MetadataRowView(Resources.Duration, _duration)
                ]).Spacing(TimerVisuals.Spacing.Small))
                .Background(Brush.Theme(ThemeColorToken.CardBackgroundFillColorDefault))
                .CornerRadius(TimerVisuals.Radius.Control)
                .Padding(14f, 12f, 14f, 12f),
            Column([
                new DialogFieldLabel(Resources.Comment),
                TextBox()
                    .Text(Comment)
                    .OnTextChanged(_onCommentChanged)
                    .Placeholder(Resources.CommentPlaceholder)
                    .AcceptsReturn()
                    .Height(96f)
                    .Automation(CommentAutomation)
            ]).Spacing(TimerVisuals.Spacing.XSmall)
        ]).Spacing(TimerVisuals.Spacing.Medium).Width(TimerVisuals.MaxWidth.FolderDialog)
    ]);

    internal static AutomationInfo TitleAutomation => new()
    {
        Name = Resources.SessionTitle,
        AutomationId = "RodelTimer.HistoryDetails.Title",
    };

    internal static AutomationInfo CommentAutomation => new()
    {
        Name = Resources.Comment,
        AutomationId = "RodelTimer.HistoryDetails.Comment",
    };

    private string RecordedAt =>
        _entry.CreatedAt.LocalDateTime.ToString("f", WindowPreferences.FormatCulture);

    private void SetTitle(string value)
    {
        Title = value ?? string.Empty;
        TitleChanged?.Invoke(Title);
    }

    private void SetComment(string value) =>
        Comment = value ?? string.Empty;
}
