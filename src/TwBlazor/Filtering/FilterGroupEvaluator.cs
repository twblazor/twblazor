// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using TwBlazor.Enums;
using TwBlazor.Models;

namespace TwBlazor.Filtering;

/// <summary>
/// Decides whether an item passes a <see cref="FilterGroup"/>, comparing each field the same way
/// <see cref="ColumnFilterEvaluator"/> compares a column.
/// </summary>
internal static class FilterGroupEvaluator
{
    /// <summary>
    /// Gets whether an item passes a group. Inactive conditions, conditions on unknown fields and groups with nothing
    /// active are ignored; a group with nothing left passes everything.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="valueOf">Returns a field's value for the item.</param>
    /// <param name="fields">The fields that can be filtered on.</param>
    /// <returns><see langword="true"/> when the item passes.</returns>
    public static bool Matches(FilterGroup group, Func<string, object?> valueOf, IEnumerable<FilterField> fields)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(valueOf);
        ArgumentNullException.ThrowIfNull(fields);

        var types = new Dictionary<string, FilterType>(StringComparer.Ordinal);
        foreach (var field in fields)
        {
            types.TryAdd(field.Name, field.Type);
        }

        return Evaluate(group, valueOf, types) ?? true;
    }

    /// <summary>
    /// Evaluates a group, or returns <see langword="null"/> when nothing in it takes part, so an empty nested group
    /// neither passes nor fails an Or.
    /// </summary>
    private static bool? Evaluate(FilterGroup group, Func<string, object?> valueOf, Dictionary<string, FilterType> types)
    {
        bool? result = null;

        foreach (var rule in group.Rules)
        {
            if (!rule.IsActive || !types.TryGetValue(rule.Field, out var type))
            {
                continue;
            }

            result = Combine(result, ColumnFilterEvaluator.Evaluate(valueOf(rule.Field), rule.Operator, rule.Value, type), group.Logic);
        }

        foreach (var nested in group.Groups)
        {
            if (Evaluate(nested, valueOf, types) is { } passed)
            {
                result = Combine(result, passed, group.Logic);
            }
        }

        return result;
    }

    private static bool Combine(bool? soFar, bool next, FilterLogic logic) => soFar switch
    {
        null => next,
        { } value => logic == FilterLogic.And ? value && next : value || next,
    };
}
