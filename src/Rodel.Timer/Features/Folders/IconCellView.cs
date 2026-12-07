// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Core.Folders;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Controls;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Folders;

/// <summary>
/// One icon cell of the folder icon picker — a fixed-size glyph button that highlights with the paint-time accent
/// scheme when selected and resolves its localized UI Automation metadata directly from <see cref="FolderIcon"/>.
/// </summary>
/// <param name="FolderIcon">The persisted folder icon represented by this cell.</param>
/// <param name="Symbol">The Fluent glyph the cell paints.</param>
/// <param name="IsSelected">Whether this icon is currently selected.</param>
/// <param name="OnPick">Selects this icon.</param>
[View]
public readonly partial record struct IconCellView(
    TimerFolderIcon FolderIcon,
    FluentSymbol Symbol,
    bool IsSelected,
    Action OnPick)
{
    /// <summary>A square glyph button sized for the picker grid, centered in its stretched grid cell.</summary>
    public Ui Body => Overlay([
        Button(
            Icon.Fluent(Symbol, FluentIconVariant.Regular, TimerVisuals.IconSize.Medium),
            OnPick,
            IsSelected ? ButtonColorScheme.Accent : ButtonColorScheme.Standard)
            .Style(TimerVisuals.Buttons.Icon)
            .Width(44f)
            .Height(44f)
            .HAlign(HorizontalAlignment.Center)
            .Automation(new AutomationInfo
            {
                Name = FolderIconNames.Resolve(FolderIcon),
                AutomationId = $"RodelTimer.Icon.{FolderIcon}",
                ItemStatus = IsSelected ? Resources.SelectedIconStatus : null,
            })
    ]);
}
