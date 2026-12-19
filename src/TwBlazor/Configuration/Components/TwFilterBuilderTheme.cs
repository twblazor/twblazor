// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;

namespace TwBlazor.Configuration.Components;

/// <summary>
/// Theme configuration for the filter builder (<see cref="TwBlazor.Components.TwFilterBuilder"/>) and the conditions
/// in the column filters of <see cref="TwBlazor.Components.TwDataTable{TItem}"/> and the table filters of
/// <see cref="TwBlazor.Components.TwSpreadsheet"/>, which share their fields and And or Or choice. Override any
/// property to customize them globally.
/// </summary>
/// <remarks>
/// The root is a size container (<c>@container</c>), so <see cref="Rule"/> can lay a condition's fields out in a row,
/// and <see cref="ColumnFilterFields"/> can put a comparison beside its value, once the filter itself is wide enough,
/// whatever the width of the screen. The properties starting <c>ColumnFilter</c> style only the column filters.
/// </remarks>
[ExcludeFromCodeCoverage]
public class TwFilterBuilderTheme
{
    /// <summary>
    /// Gets or sets the classes for the root element of the builder and of a column filter.
    /// </summary>
    public required string Base { get; set; }

    /// <summary>
    /// Gets or sets the classes for the outermost group, which holds every condition.
    /// </summary>
    public required string Group { get; set; }

    /// <summary>
    /// Gets or sets the classes for a group nested in another, such as its border and tinted background.
    /// </summary>
    public required string NestedGroup { get; set; }

    /// <summary>
    /// Gets or sets the classes for the row at the top of a group holding its title, its And or Or choice and the
    /// button that removes it.
    /// </summary>
    public required string GroupHeader { get; set; }

    /// <summary>
    /// Gets or sets the classes for the visible title of a nested group, such as "Group 1", which also names the
    /// group for screen readers.
    /// </summary>
    public required string GroupTitle { get; set; }

    /// <summary>
    /// Gets or sets whether the visible headings, the group titles and the column filters' condition headings, are shown
    /// in uppercase. Off by default, so they follow the theme's sentence case headings; a component's
    /// <c>UppercaseLabels</c> parameter overrides it.
    /// </summary>
    public bool LabelUppercase { get; set; }

    /// <summary>
    /// Gets or sets the classes added to the visible headings when they are shown in uppercase.
    /// </summary>
    public required string Uppercase { get; set; }

    /// <summary>
    /// Gets or sets extra classes for the And or Or toggle group of a builder's group or a column filter.
    /// </summary>
    public string LogicGroup { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the list of a group's conditions and nested groups, such as the rule drawn down
    /// its start edge.
    /// </summary>
    public required string List { get; set; }

    /// <summary>
    /// Gets or sets the classes for each item of a group's list: a condition or a nested group.
    /// </summary>
    public required string Item { get; set; }

    /// <summary>
    /// Gets or sets the classes for the "and" or "or" shown between the items of a group when
    /// <see cref="TwBlazor.Components.TwFilterBuilder.ShowConnectors"/> is on.
    /// </summary>
    public required string Connector { get; set; }

    /// <summary>
    /// Gets or sets the classes for a condition's row of fields: the field, the comparison, the value and the button
    /// that removes it.
    /// </summary>
    public required string Rule { get; set; }

    /// <summary>
    /// Gets or sets the classes added to a condition's row when the builder has a single field, so it shows no field
    /// list, such as columns for only the comparison, the value and the remove button.
    /// </summary>
    public required string RuleSingleField { get; set; }

    /// <summary>
    /// Gets or sets the classes for the root of a condition's field list.
    /// </summary>
    public string FieldSelect { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the root of a condition's comparison field, in the builder and the column filters.
    /// </summary>
    public string OperatorField { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the root of a condition's value field, in the builder and the column filters.
    /// </summary>
    public string ValueField { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes for the empty space left in place of a value field, for a comparison such as "is
    /// empty", so the columns of a group's conditions stay aligned.
    /// </summary>
    public string ValueSpacer { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classes added to the button that removes a condition or a group, such as a danger color on
    /// hover.
    /// </summary>
    public required string RemoveButton { get; set; }

    /// <summary>
    /// Gets or sets the size of the button that removes a condition or a group, matching the height of the fields.
    /// </summary>
    public required string RemoveButtonSize { get; set; }

    /// <summary>
    /// Gets or sets the size of the button that removes a condition or a group when
    /// <see cref="TwBlazor.Components.TwFilterComponentBase.Dense"/> is on, matching the compact fields.
    /// </summary>
    public required string RemoveButtonDenseSize { get; set; }

    /// <summary>
    /// Gets or sets the classes for the element around a condition's remove button, which places it: at the end of
    /// the stacked fields when the builder is narrow, and in the last column of the row when it is wide.
    /// </summary>
    public required string RemoveCell { get; set; }

    /// <summary>
    /// Gets or sets the classes for the row of buttons under a group that add a condition or a group.
    /// </summary>
    public required string Actions { get; set; }

    /// <summary>
    /// Gets or sets the classes for the end of the outermost group's row of buttons, holding the button that removes
    /// every condition and <c>ActionsContent</c>.
    /// </summary>
    public required string Footer { get; set; }

    /// <summary>
    /// Gets or sets the classes for the message shown in a group with no conditions.
    /// </summary>
    public required string Empty { get; set; }

    /// <summary>
    /// Gets or sets the classes for each condition of a column filter: its heading and its fields.
    /// </summary>
    public required string ColumnFilterCondition { get; set; }

    /// <summary>
    /// Gets or sets the classes for the visible heading of each condition of a column filter, such as "First
    /// condition", which also names the condition for screen readers.
    /// </summary>
    public required string ColumnFilterConditionLabel { get; set; }

    /// <summary>
    /// Gets or sets the classes for the element holding a column filter condition's comparison and value fields.
    /// </summary>
    public required string ColumnFilterFields { get; set; }

    /// <summary>
    /// Gets or sets the classes for the row between a column filter's two conditions that holds the And or Or choice,
    /// such as the lines drawn either side of it.
    /// </summary>
    public required string ColumnFilterLogic { get; set; }
}
