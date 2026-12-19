// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using TwBlazor.Enums;
using TwBlazor.Filtering;
using TwBlazor.Localization;
using TwBlazor.Models;

namespace TwBlazor.Components;

/// <summary>
/// The parts <see cref="TwFilterBuilder"/> and the column filters of <see cref="TwDataTable{TItem}"/> and
/// <see cref="TwSpreadsheet"/> share: the parameters that style their fields, and the comparison and value fields of
/// one condition.
/// </summary>
public abstract partial class TwFilterComponentBase : TwBlazorComponentBase
{
    /// <summary>
    /// Gets or sets whether the fields use their compact height, for a filter shown in a small panel. Defaults to
    /// <see langword="false"/>.
    /// </summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>
    /// Gets or sets the style of the fields, or <see langword="null"/> for the theme's default input variant.
    /// </summary>
    [Parameter] public InputVariant? Variant { get; set; }

    /// <summary>
    /// Gets or sets whether every field and button is disabled, such as while results load.
    /// </summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets whether each field shows its label, such as "Comparison" and "Value", above it. Defaults to
    /// <see langword="false"/>: the labels are still read by screen readers, and each condition keeps its own visible
    /// heading.
    /// </summary>
    [Parameter] public bool ShowFieldLabels { get; set; }

    /// <summary>
    /// Gets or sets a field to render for a condition's value in place of the built-in one, such as an autocomplete of
    /// known values. Give the field the context's <see cref="FilterValueContext.Id"/> and
    /// <see cref="FilterValueContext.Label"/>, and call <see cref="FilterValueContext.ValueChanged"/> when it changes.
    /// It is not shown for comparisons that need no value, such as "is empty".
    /// </summary>
    [Parameter] public RenderFragment<FilterValueContext>? ValueTemplate { get; set; }

    /// <summary>
    /// Gets or sets a function that names a comparison, such as "after" in place of "is greater than" for dates.
    /// Return <see langword="null"/> to keep the localized name.
    /// </summary>
    [Parameter] public Func<FilterOperator, string?>? OperatorText { get; set; }

    /// <summary>
    /// Gets or sets the text shown in a value field before anything is typed, or <see langword="null"/> for the
    /// localized "Enter a value". Set it to an empty string to show none. Lists of values, such as Yes and No, keep
    /// the select's own placeholder.
    /// </summary>
    [Parameter] public string? ValuePlaceholder { get; set; }

    /// <summary>
    /// Gets or sets whether the visible headings, such as condition and group titles, are shown in uppercase, or
    /// <see langword="null"/> to follow the component theme's <c>LabelUppercase</c>.
    /// </summary>
    [Parameter] public bool? UppercaseLabels { get; set; }

    /// <summary>
    /// A comparison offered in a list, with its name.
    /// </summary>
    /// <param name="Operator">The comparison.</param>
    /// <param name="Text">The text shown for it.</param>
    protected sealed record OperatorOption(FilterOperator Operator, string Text);

    /// <summary>
    /// A value offered for a true or false, or list, condition.
    /// </summary>
    /// <param name="Value">The value stored in the condition.</param>
    /// <param name="Text">The text shown for it.</param>
    protected sealed record ChoiceOption(string Value, string Text);

    /// <summary>
    /// Everything the comparison and value fields of one condition need.
    /// </summary>
    /// <param name="IdPrefix">What the fields' ids start with: <c>{IdPrefix}-operator</c> and
    /// <c>{IdPrefix}-value</c>.</param>
    /// <param name="Type">The kind of values compared.</param>
    /// <param name="Operators">The comparisons offered.</param>
    /// <param name="Choices">The values offered for a true or false, or list, condition.</param>
    /// <param name="Operator">The chosen comparison.</param>
    /// <param name="Value">The value compared with.</param>
    /// <param name="SetOperator">Changes the comparison.</param>
    /// <param name="SetValue">Changes the value.</param>
    /// <param name="Field">The field filtered in a builder, or <see langword="null"/>.</param>
    /// <param name="OperatorClass">Classes for the comparison field's root.</param>
    /// <param name="ValueClass">Classes for the value field's root.</param>
    /// <param name="ValueSpacerClass">Classes for the empty space left where a value field would be, so the columns
    /// of a list of conditions stay aligned, or <see langword="null"/> to leave no space.</param>
    protected sealed record ConditionFields(
        string IdPrefix,
        FilterType Type,
        IReadOnlyList<OperatorOption> Operators,
        IReadOnlyList<ChoiceOption> Choices,
        FilterOperator Operator,
        string? Value,
        Func<FilterOperator, Task> SetOperator,
        Func<string?, Task> SetValue,
        FilterField? Field = null,
        string? OperatorClass = null,
        string? ValueClass = null,
        string? ValueSpacerClass = null);

    /// <summary>
    /// A condition's value field being rendered.
    /// </summary>
    /// <param name="Fields">The condition's fields.</param>
    /// <param name="Id">The id of the value field.</param>
    /// <param name="Label">The accessible name of the value field.</param>
    /// <param name="RootClass">Classes for the value field's root.</param>
    private sealed record ValueFieldContext(ConditionFields Fields, string Id, string Label, string RootClass);

    /// <summary>
    /// Gets the classes that hide a field's label from view while screen readers still read it, unless
    /// <see cref="ShowFieldLabels"/> is set.
    /// </summary>
    protected string fieldLabelClass => ShowFieldLabels ? string.Empty : options.Theme.Display.ScreenReaderOnly;

    /// <summary>
    /// Gets the placeholder of value fields.
    /// </summary>
    protected string valuePlaceholder => ValuePlaceholder ?? localizer[TwStrings.Filter_ValuePlaceholder];

    /// <summary>
    /// Gets the comparisons offered for a kind of values.
    /// </summary>
    /// <param name="type">The kind of values.</param>
    /// <param name="chosen">The comparisons chosen by the app, or <see langword="null"/> for the default ones.</param>
    /// <returns>The comparisons, with their names.</returns>
    protected List<OperatorOption> BuildOperatorOptions(FilterType type, IReadOnlyList<FilterOperator>? chosen)
    {
        var operators = chosen is { Count: > 0 } ? chosen : ColumnFilterEvaluator.OperatorsFor(type);
        return [.. operators.Select(op => new OperatorOption(op, OperatorName(op)))];
    }

    /// <summary>
    /// Gets the name shown for a comparison: <see cref="OperatorText"/>'s, or the localized one.
    /// </summary>
    /// <param name="op">The comparison.</param>
    /// <returns>Its name.</returns>
    protected string OperatorName(FilterOperator op) => OperatorText?.Invoke(op) ?? localizer[$"DataTable_Operator{op}"];

    /// <summary>
    /// Gets the values offered for a true or false, or list, condition.
    /// </summary>
    /// <param name="type">The kind of values.</param>
    /// <param name="choices">The values chosen by the app, or <see langword="null"/>.</param>
    /// <returns><paramref name="choices"/>, Yes and No for a <see cref="FilterType.Boolean"/>, or none.</returns>
    protected List<ChoiceOption> BuildChoiceOptions(FilterType type, IReadOnlyList<KeyValuePair<string, string>>? choices)
    {
        if (choices is not null)
        {
            return [.. choices.Select(c => new ChoiceOption(c.Key, c.Value))];
        }

        return type == FilterType.Boolean
            ? [new("true", localizer[TwStrings.DataTable_Yes]), new("false", localizer[TwStrings.DataTable_No])]
            : [];
    }

    /// <summary>
    /// Gets the value context handed to <see cref="ValueTemplate"/>.
    /// </summary>
    private FilterValueContext ValueContext(ConditionFields fields, string id, string label) =>
        new(id, label, fields.Type, fields.Operator, fields.Value, EventCallback.Factory.Create<string?>(this, fields.SetValue), fields.Field, Disabled);
}
