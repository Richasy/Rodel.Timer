// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Controls;
using Rodel.Timer.Core.Folders;
using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// The live content of the add/edit-folder dialog — a name text box and a 40-glyph icon picker. It owns the edited
/// name and selected icon as reactive state so the picker highlight follows selection and the host can read the final
/// values on commit.
/// </summary>
public sealed partial class FolderEditContent : Control
{
    private readonly Action<string> _onNameChanged;
    private readonly Func<IconChoice, IconCellView> _buildCell;

    /// <summary>Creates the folder editor seeded with an initial name and icon.</summary>
    /// <param name="initialName">The initial folder name (empty when adding).</param>
    /// <param name="initialIcon">The initially selected icon.</param>
    public FolderEditContent(string initialName, TimerFolderIcon initialIcon)
    {
        FolderName = initialName ?? string.Empty;
        SelectedIcon = initialIcon;
        _onNameChanged = SetName;
        _buildCell = BuildCell;
    }

    /// <summary>The edited folder name (read by the host on commit).</summary>
    public partial string FolderName { get; private set; }

    /// <summary>The selected folder icon (read by the host on commit).</summary>
    public partial TimerFolderIcon SelectedIcon { get; private set; }

    /// <summary>Raised (with the new name) whenever the edited name changes, so the host can enable/disable its commit button.</summary>
    public event Action<string>? NameChanged;

    /// <summary>The folder-name field over the uniform-grid icon picker.</summary>
    public Ui Body => Overlay([
        Column([
            TextBox()
                .Text(FolderName)
                .OnTextChanged(_onNameChanged)
                .Placeholder(Resources.FolderNamePlaceholder)
                .Automation(NameAutomation),
            new DialogFieldLabel(Resources.ChooseIcon),
            new IconPickerView(FolderIconCatalog.Choices(SelectedIcon), _buildCell)
        ]).Spacing(TimerVisuals.Spacing.Medium).Width(TimerVisuals.MaxWidth.FolderDialog)
    ]);

    internal static AutomationInfo NameAutomation => new()
    {
        Name = Resources.FolderName,
        AutomationId = "RodelTimer.FolderEdit.Name",
    };

    private IconCellView BuildCell(IconChoice choice) =>
        new(choice.Icon, choice.Symbol, choice.IsSelected, () => SelectedIcon = choice.Icon);

    private void SetName(string value)
    {
        FolderName = value ?? string.Empty;
        NameChanged?.Invoke(FolderName);
    }
}
