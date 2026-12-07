// Copyright (c) Richasy. All rights reserved.

using Rodel.Timer.Presentation;
using Rodel.Timer.Theming;

using Sprout;
using Sprout.Layout;
using Sprout.Reconcile;
using Sprout.Semantics;

using static Sprout.Markup;

namespace Rodel.Timer.Features.Timer;

/// <summary>
/// Centered in-progress session title editor shown on the normal timer stage.
/// </summary>
/// <param name="Value">The current session title text.</param>
/// <param name="OnChanged">Callback invoked whenever the edited text changes.</param>
[View]
public readonly partial record struct SessionTitleField(
    string Value,
    Action<string> OnChanged)
{
    /// <summary>The centered single-line text box for naming the active or upcoming timer session.</summary>
    public Ui Body => TextBox()
        .Text(Value)
        .OnTextChanged(OnChanged)
        .Placeholder(Resources.SessionTitlePlaceholder)
        .Centered()
        .FontSize(16f)
        .Padding(13f, 9f)
        .Automation(TitleAutomation)
        .MaxWidth(TimerVisuals.MaxWidth.SessionField)
        .HAlign(HorizontalAlignment.Center);

    internal static AutomationInfo TitleAutomation => new()
    {
        Name = Resources.SessionTitle,
        HelpText = Resources.SessionTitleHelp,
        AutomationId = TimerAutomationIds.Title,
    };
}
