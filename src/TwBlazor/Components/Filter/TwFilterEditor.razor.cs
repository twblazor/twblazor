// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using System.ComponentModel;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Models;
using TwBlazor.Utilities;

namespace TwBlazor.Components.Internal;

/// <summary>
/// Edits a <see cref="ColumnFilter"/>: one or two conditions, each a comparison and the value to compare with, joined
/// by And or Or. Used only by the column filters of <see cref="TwDataTable{TItem}"/> and the table filters of
/// <see cref="TwSpreadsheet"/>, which add their own buttons to apply or clear the filter. Not supported for direct use:
/// apps use <see cref="TwFilterBuilder"/>, which filters a single field when given one.
/// </summary>
/// <remarks>
/// <para>
/// Razor components cannot be internal, so the editor is hidden instead: it lives in a namespace apps do not import
/// and is marked <see cref="EditorBrowsableState.Never"/>. The filter is edited in place, so the hosts pass a copy and
/// keep it only when the filter is applied.
/// </para>
/// <para>
/// Accessibility: each condition is a group named by its visible heading, and its fields keep their labels for screen
/// readers even when <see cref="TwFilterComponentBase.ShowFieldLabels"/> hides them from view. And and Or are a radio
/// group: Tab reaches the chosen one, and the arrow keys move between them.
/// </para>
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public partial class TwFilterEditor : TwFilterComponentBase
{
    private TwFilterBuilderTheme theme => options.Theme.Components.Require<TwFilterBuilderTheme>();

    /// <summary>
    /// Gets or sets the filter to edit. A missing second condition is added, starting with the first comparison
    /// offered, unless <see cref="ShowSecondCondition"/> is off.
    /// </summary>
    [Parameter] public ColumnFilter Filter { get; set; } = new();

    /// <summary>
    /// Gets or sets the kind of values the column holds, which decides the comparisons offered and the field the value
    /// is typed into. <see cref="FilterType.Auto"/> is treated as text.
    /// </summary>
    [Parameter] public FilterType Type { get; set; } = FilterType.Text;

    /// <summary>
    /// Gets or sets the comparisons offered, in order, or <see langword="null"/> for the ones that suit
    /// <see cref="Type"/>.
    /// </summary>
    [Parameter] public IReadOnlyList<FilterOperator>? Operators { get; set; }

    /// <summary>
    /// Gets or sets the values offered for <see cref="FilterType.Boolean"/> and <see cref="FilterType.Enum"/>, each a
    /// value and the text shown for it. <see langword="null"/> offers Yes and No for true or false values.
    /// </summary>
    [Parameter] public IReadOnlyList<KeyValuePair<string, string>>? Choices { get; set; }

    /// <summary>
    /// Gets or sets whether the second condition, and the And or Or choice before it, are shown. Defaults to
    /// <see langword="true"/>. Turn it off for a filter of one condition.
    /// </summary>
    [Parameter] public bool ShowSecondCondition { get; set; } = true;

    /// <summary>
    /// Gets or sets the heading of the first condition, or <see langword="null"/> for the localized "First condition".
    /// </summary>
    [Parameter] public string? FirstConditionLabel { get; set; }

    /// <summary>
    /// Gets or sets the heading of the second condition, or <see langword="null"/> for the localized "Second
    /// condition".
    /// </summary>
    [Parameter] public string? SecondConditionLabel { get; set; }

    /// <summary>
    /// Gets or sets the name screen readers give the And or Or choice, or <see langword="null"/> for the localized
    /// "Combine conditions".
    /// </summary>
    [Parameter] public string? LogicLabel { get; set; }

    /// <summary>
    /// Gets or sets what the ids of the fields start with, such as <c>{prefix}-first-value</c>. Defaults to
    /// <see cref="TwBlazorComponentBase.Id"/>.
    /// </summary>
    [Parameter] public string? FieldIdPrefix { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked after any part of the filter changes.
    /// </summary>
    [Parameter] public EventCallback OnChange { get; set; }

    private string fieldPrefix => string.IsNullOrEmpty(FieldIdPrefix) ? Id ?? string.Empty : FieldIdPrefix;

    private List<OperatorOption> operatorOptions = [];

    private List<ChoiceOption> choiceOptions = [];

    private bool showSecond => ShowSecondCondition && Filter.Second is not null;

    private bool hasAccessibleName => !string.IsNullOrEmpty(AriaLabel) || !string.IsNullOrEmpty(AriaLabelledBy);

    private string firstLabel => FirstConditionLabel ?? localizer[TwStrings.DataTable_FirstCondition];

    /// <summary>
    /// Gets the classes of the visible condition headings, uppercased when <see cref="TwFilterComponentBase.UppercaseLabels"/> or the theme asks.
    /// </summary>
    private string conditionLabelClasses => new ClassBuilder(theme.ColumnFilterConditionLabel)
        .AddClass(theme.Uppercase, UppercaseLabels ?? theme.LabelUppercase).Build();

    private string secondLabel => SecondConditionLabel ?? localizer[TwStrings.DataTable_SecondCondition];

    private string logicLabel => LogicLabel ?? localizer[TwStrings.DataTable_FilterLogic];

    private string rootClasses => new ClassBuilder(theme.Base).AddClass(Class).Build();

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        Filter ??= new ColumnFilter();
        operatorOptions = BuildOperatorOptions(Type, Operators);
        if (ShowSecondCondition)
        {
            Filter.Second ??= new FilterCondition { Operator = operatorOptions[0].Operator };
        }

        choiceOptions = BuildChoiceOptions(Type, Choices);
    }

    private Task SetLogicAsync(FilterLogic logic)
    {
        Filter.Logic = logic;
        return OnChange.InvokeAsync();
    }

    private Task SetOperatorAsync(FilterCondition condition, FilterOperator op)
    {
        condition.Operator = op;
        return OnChange.InvokeAsync();
    }

    private Task SetValueAsync(FilterCondition condition, string? value)
    {
        condition.Value = value;
        return OnChange.InvokeAsync();
    }
}
