// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Extensions;
using TwBlazor.Localization;
using TwBlazor.Models;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// Builds a filter of conditions on several fields, such as "Status is Shipped and (Price is greater than 100 or
/// Name contains tea)": each group combines its conditions and nested groups with And or Or.
/// </summary>
/// <remarks>
/// <para>
/// The builder edits <see cref="Value"/> in place and raises <see cref="ValueChanged"/> after every change, so
/// <c>@bind-Value</c> works. A <see cref="FilterGroup"/> holds only plain values: save it, send it to a server, or test
/// items against it with <see cref="FilterGroup.Matches"/>, which compares values the same way as
/// <see cref="TwDataTable{TItem}"/> column filters. Given a single field, the builder hides its field list, so pass one
/// field with <see cref="MaxDepth"/> set to 1 to filter one value, such as a single column.
/// </para>
/// <para>
/// Accessibility: the builder, each nested group and each condition are groups with their own names, such as
/// "Group 1" and "Condition 2", and each group's conditions are a list, so screen readers say how many there are.
/// And and Or are a radio group. Adding a condition or a group moves focus to its first field, removing one moves
/// focus to the next condition or back to the group's add button, and each change is announced.
/// </para>
/// </remarks>
public partial class TwFilterBuilder : TwFilterComponentBase
{
    [Inject] private IJSRuntime jsRuntime { get; set; } = null!;

    private TwFilterBuilderTheme theme => options.Theme.Components.Require<TwFilterBuilderTheme>();

    /// <summary>
    /// Gets or sets the fields a person can filter on. The first one is where a new condition starts. With a single
    /// field, no field list is shown and the builder is named "Filter {field}" for screen readers, unless
    /// <see cref="TwBlazorComponentBase.AriaLabel"/> or <see cref="TwBlazorComponentBase.AriaLabelledBy"/> names it.
    /// </summary>
    [Parameter, EditorRequired] public IReadOnlyList<FilterField> Fields { get; set; } = [];

    /// <summary>
    /// Gets or sets the filter to edit. Defaults to an empty group.
    /// </summary>
    [Parameter] public FilterGroup Value { get; set; } = new();

    /// <summary>
    /// Gets or sets the callback invoked with <see cref="Value"/> after any part of the filter changes.
    /// </summary>
    [Parameter] public EventCallback<FilterGroup> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked after any part of the filter changes, after <see cref="ValueChanged"/>.
    /// </summary>
    [Parameter] public EventCallback OnChange { get; set; }

    /// <summary>
    /// Gets or sets how many levels of groups the filter can have, counting the outermost one. Defaults to 3. Set it
    /// to 1 for a flat list of conditions with no nested groups.
    /// </summary>
    [Parameter] public int MaxDepth { get; set; } = 3;

    /// <summary>
    /// Gets or sets whether "and" or "or" is shown between the items of each group. Defaults to
    /// <see langword="true"/>.
    /// </summary>
    [Parameter] public bool ShowConnectors { get; set; } = true;

    /// <summary>
    /// Gets or sets whether a button that removes every condition is shown while there are any. Defaults to
    /// <see langword="true"/>.
    /// </summary>
    [Parameter] public bool Clearable { get; set; } = true;

    /// <summary>
    /// Gets or sets content shown at the end of the outermost group's buttons, such as a button that applies the
    /// filter.
    /// </summary>
    [Parameter] public RenderFragment? ActionsContent { get; set; }

    /// <summary>
    /// Gets or sets the text of the button that adds a condition, or <see langword="null"/> for the localized "Add
    /// condition".
    /// </summary>
    [Parameter] public string? AddConditionText { get; set; }

    /// <summary>
    /// Gets or sets the text of the button that adds a group, or <see langword="null"/> for the localized "Add group".
    /// </summary>
    [Parameter] public string? AddGroupText { get; set; }

    /// <summary>
    /// Gets or sets the text of the button that removes every condition, or <see langword="null"/> for the localized
    /// "Clear all".
    /// </summary>
    [Parameter] public string? ClearText { get; set; }

    /// <summary>
    /// Gets or sets the message shown in a group with no conditions, or <see langword="null"/> for the localized one.
    /// </summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>
    /// Gets or sets the name screen readers give each group's And or Or choice, or <see langword="null"/> for the
    /// localized "Combine conditions".
    /// </summary>
    [Parameter] public string? LogicLabel { get; set; }

    /// <summary>
    /// A group being rendered: the group, the group it is nested in, how deep it is, and its place among its siblings.
    /// </summary>
    private sealed record GroupContext(FilterGroup Group, FilterGroup? Parent, int Depth, int Index)
    {
        /// <summary>
        /// Gets whether the group is nested in another, so it has a title and a remove button.
        /// </summary>
        public bool Nested => Parent is not null;

        /// <summary>
        /// Gets how many conditions and nested groups the group holds.
        /// </summary>
        public int Count => Group.Rules.Count + Group.Groups.Count;

        /// <summary>
        /// Gets whether the And or Or choice is shown, which it is once the group has two items to combine.
        /// </summary>
        public bool ShowLogic => Count > 1;
    }

    /// <summary>
    /// A condition being rendered: the condition, its group and its place in the group.
    /// </summary>
    private sealed record RuleContext(FilterRule Rule, FilterGroup Group, int Index);

    /// <summary>
    /// A field, with the comparisons and values it offers.
    /// </summary>
    private sealed record FieldInfo(FilterField Field, FilterType Type, IReadOnlyList<OperatorOption> Operators, IReadOnlyList<ChoiceOption> Choices);

    private readonly ConditionalWeakTable<object, string> _ids = [];

    private Dictionary<string, FieldInfo> fieldInfos = [];

    private int nextId;

    private string? pendingFocusId;

    private string statusMessage = string.Empty;

    private bool showClear => Clearable && Value.Rules.Count + Value.Groups.Count > 0;

    /// <summary>
    /// Gets the builder's accessible name: <see cref="TwBlazorComponentBase.AriaLabel"/>, none when
    /// <see cref="TwBlazorComponentBase.AriaLabelledBy"/> names it, "Filter {field}" with a single field, whose name is
    /// otherwise shown nowhere, or "Filter".
    /// </summary>
    private string? RootLabel()
    {
        if (AriaLabel is not null)
        {
            return AriaLabel;
        }

        if (!string.IsNullOrEmpty(AriaLabelledBy))
        {
            return null;
        }

        return singleField is { } only
            ? localizer[TwStrings.DataTable_FilterColumn, only.DisplayTitle]
            : localizer[TwStrings.FilterBuilder_Label];
    }

    /// <summary>
    /// Gets the only field the builder offers, or <see langword="null"/> when it offers none or several.
    /// </summary>
    private FilterField? singleField => Fields.Count == 1 ? Fields[0] : null;

    private string logicLabel => LogicLabel ?? localizer[TwStrings.DataTable_FilterLogic];

    private string rootClasses => new ClassBuilder(theme.Base).AddClass(Class).Build();

    private string removeButtonClasses => new ClassBuilder(theme.RemoveButton)
        .AddClass(Dense ? theme.RemoveButtonDenseSize : theme.RemoveButtonSize).Build();

    /// <summary>
    /// Gets the rounding for the remove buttons, so they match the fields beside them instead of rendering as circles.
    /// </summary>
    private Rounded removeButtonRounded => Rounded ?? options.Theme.Rounded.DefaultRounded;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        Value ??= new FilterGroup();
        Fields ??= [];
        // The suggested [with(StringComparer.Ordinal)] form needs C# 15, which the net10.0 build does not have.
#pragma warning disable IDE0028
        fieldInfos = new Dictionary<string, FieldInfo>(StringComparer.Ordinal);
#pragma warning restore IDE0028
        foreach (var field in Fields)
        {
            var type = field.Type == FilterType.Auto ? FilterType.Text : field.Type;
            fieldInfos.TryAdd(field.Name, new FieldInfo(field, type, BuildOperatorOptions(type, field.Operators), BuildChoiceOptions(type, field.Choices)));
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (pendingFocusId is { } id)
        {
            pendingFocusId = null;
            await jsRuntime.TryInvokeVoidAsync("twFocus.focusById", id);
        }
    }

    /// <summary>
    /// Gets a stable id for a condition or group, so its fields keep their ids while others are added or removed.
    /// </summary>
    private string IdOf(object item) => _ids.GetValue(item, _ => $"{Id}-{nextId++}");

    private FieldInfo? FieldInfoFor(string name) => fieldInfos.GetValueOrDefault(name);

    /// <summary>
    /// Gets whether a condition shows the field list. With a single field it is hidden, unless the condition names a
    /// field the builder does not offer, such as one loaded from an older saved filter, so it can be changed.
    /// </summary>
    private bool ShowsFieldSelect(FilterRule rule) => singleField is null || FieldInfoFor(rule.Field) is null;

    /// <summary>
    /// Gets the id of a condition's first field, which takes focus when the condition is added or another is removed.
    /// </summary>
    private string FirstFieldId(FilterRule rule) => $"{IdOf(rule)}-{(ShowsFieldSelect(rule) ? "field" : "operator")}";

    private string RuleClasses(FilterRule rule) => new ClassBuilder(theme.Rule)
        .AddClass(theme.RuleSingleField, !ShowsFieldSelect(rule)).Build();

    /// <summary>
    /// Gets the classes of the visible group titles, uppercased when <see cref="TwFilterComponentBase.UppercaseLabels"/> or the theme asks.
    /// </summary>
    private string groupTitleClasses => new ClassBuilder(theme.GroupTitle)
        .AddClass(theme.Uppercase, UppercaseLabels ?? theme.LabelUppercase).Build();

    private string GroupTitle(GroupContext context) => localizer[TwStrings.FilterBuilder_Group, context.Index + 1];

    /// <summary>
    /// Gets the accessible name of a nested group's Add condition button, which says which group it adds to, or
    /// <see langword="null"/> for the outermost group, whose visible text is enough.
    /// </summary>
    private string? AddConditionLabel(GroupContext context) =>
        context.Nested ? localizer[TwStrings.FilterBuilder_AddConditionTo, context.Index + 1] : null;

    /// <summary>
    /// Gets the accessible name of a nested group's Add group button, which says which group it adds to, or
    /// <see langword="null"/> for the outermost group, whose visible text is enough.
    /// </summary>
    private string? AddGroupLabel(GroupContext context) =>
        context.Nested ? localizer[TwStrings.FilterBuilder_AddGroupTo, context.Index + 1] : null;

    private string LogicText(FilterLogic logic) =>
        localizer[logic == FilterLogic.And ? TwStrings.DataTable_FilterAnd : TwStrings.DataTable_FilterOr];

    /// <summary>
    /// Creates a condition on the first field, with its first comparison.
    /// </summary>
    private FilterRule NewRule()
    {
        var first = Fields.Count > 0 ? FieldInfoFor(Fields[0].Name) : null;
        return new FilterRule
        {
            Field = first?.Field.Name ?? string.Empty,
            Operator = first?.Operators[0].Operator ?? FilterOperator.Contains,
        };
    }

    private Task SetLogicAsync(FilterGroup group, FilterLogic logic)
    {
        group.Logic = logic;
        return NotifyAsync();
    }

    /// <summary>
    /// Changes a condition's field. The comparison is kept when the new field offers it, and the value is kept when
    /// the new field holds the same kind of values.
    /// </summary>
    private Task SetFieldAsync(FilterRule rule, FilterField? field)
    {
        if (field is null || FieldInfoFor(field.Name) is not { } next)
        {
            return Task.CompletedTask;
        }

        var previous = FieldInfoFor(rule.Field);
        rule.Field = field.Name;

        if (!next.Operators.Any(o => o.Operator == rule.Operator))
        {
            rule.Operator = next.Operators[0].Operator;
        }

        if (previous is null || previous.Type != next.Type || next.Choices.Count > 0)
        {
            rule.Value = null;
        }

        return NotifyAsync();
    }

    private Task SetOperatorAsync(FilterRule rule, FilterOperator op)
    {
        rule.Operator = op;
        return NotifyAsync();
    }

    private Task SetValueAsync(FilterRule rule, string? value)
    {
        rule.Value = value;
        return NotifyAsync();
    }

    private Task AddRuleAsync(FilterGroup group)
    {
        var rule = NewRule();
        group.Rules.Add(rule);
        pendingFocusId = FirstFieldId(rule);
        Announce(localizer[TwStrings.FilterBuilder_ConditionAdded]);
        return NotifyAsync();
    }

    private Task AddGroupAsync(FilterGroup parent)
    {
        var rule = NewRule();
        parent.Groups.Add(new FilterGroup { Rules = [rule] });
        pendingFocusId = FirstFieldId(rule);
        Announce(localizer[TwStrings.FilterBuilder_GroupAdded]);
        return NotifyAsync();
    }

    /// <summary>
    /// Removes a condition, then moves focus to the field of the condition that took its place, the one before it, or
    /// the group's add button.
    /// </summary>
    private Task RemoveRuleAsync(RuleContext context)
    {
        var rules = context.Group.Rules;
        rules.RemoveAt(context.Index);

        pendingFocusId = rules.Count > 0
            ? FirstFieldId(rules[Math.Min(context.Index, rules.Count - 1)])
            : $"{IdOf(context.Group)}-add-condition";
        Announce(localizer[TwStrings.FilterBuilder_ConditionRemoved]);
        return NotifyAsync();
    }

    /// <summary>
    /// Removes a nested group, then moves focus to the add button of the group it was in.
    /// </summary>
    private Task RemoveGroupAsync(GroupContext context)
    {
        context.Parent!.Groups.RemoveAt(context.Index);
        pendingFocusId = $"{IdOf(context.Parent)}-add-condition";
        Announce(localizer[TwStrings.FilterBuilder_GroupRemoved]);
        return NotifyAsync();
    }

    private Task ClearAsync()
    {
        Value.Rules.Clear();
        Value.Groups.Clear();
        pendingFocusId = $"{IdOf(Value)}-add-condition";
        Announce(localizer[TwStrings.FilterBuilder_Cleared]);
        return NotifyAsync();
    }

    /// <summary>
    /// Sets the message read out by the status region. A message the same as the last one gets a trailing
    /// non-breaking space, so the region's text changes and screen readers read it again.
    /// </summary>
    private void Announce(string message) =>
        statusMessage = statusMessage == message ? message + '\u00A0' : message;

    private async Task NotifyAsync()
    {
        await ValueChanged.InvokeAsync(Value);
        await OnChange.InvokeAsync();
    }
}
