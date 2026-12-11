// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;

namespace TwBlazor.Configuration.Components;

/// <summary>
/// Theme configuration for the filter editor (<see cref="TwBlazor.Components.TwFilterEditor"/>), also
/// shown in the column filters of <see cref="TwBlazor.Components.TwDataTable{TItem}"/> and the table filters of
/// <see cref="TwBlazor.Components.TwSpreadsheet"/>. Override any property to customize the editor globally.
/// </summary>
/// <remarks>
/// The root is a size container (<c>@container</c>), so <see cref="Fields"/> can put a comparison and its value side
/// by side once the editor itself is wide enough, whatever the width of the screen.
/// </remarks>
[ExcludeFromCodeCoverage]
public class TwFilterEditorTheme
{
    /// <summary>
    /// Gets or sets the classes for the root element, which stacks the conditions and the And or Or choice.
    /// </summary>
    public required string Base { get; set; }

    /// <summary>
    /// Gets or sets the classes for each condition: its heading and its fields.
    /// </summary>
    public required string Condition { get; set; }

    /// <summary>
    /// Gets or sets the classes for the visible heading of each condition, such as "First condition", which also
    /// names the condition's group for screen readers.
    /// </summary>
    public required string ConditionLabel { get; set; }

    /// <summary>
    /// Gets or sets whether the condition headings are shown in uppercase. Off by default, so they follow the theme's sentence case
    /// headings; a component's <c>UppercaseLabels</c> parameter overrides it.
    /// </summary>
    public bool LabelUppercase { get; set; }

    /// <summary>
    /// Gets or sets the classes added to the condition headings when they are shown in uppercase.
    /// </summary>
    public required string Uppercase { get; set; }

    /// <summary>
    /// Gets or sets the classes for the element holding a condition's comparison and value fields.
    /// </summary>
    public required string Fields { get; set; }

    /// <summary>
    /// Gets or sets the classes for the root of a comparison field.
    /// </summary>
    public string OperatorField { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the root of a value field.
    /// </summary>
    public string ValueField { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the row between the two conditions that holds the And or Or choice, such as the
    /// rules drawn either side of it.
    /// </summary>
    public required string Logic { get; set; }

    /// <summary>
    /// Gets or sets extra classes for the And or Or toggle group.
    /// </summary>
    public string LogicGroup { get; set; } = string.Empty;
}
