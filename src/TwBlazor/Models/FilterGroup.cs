// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using TwBlazor.Enums;

namespace TwBlazor.Models;

/// <summary>
/// A group of conditions that a <see cref="Components.TwFilterBuilder"/> edits: its <see cref="Rules"/> and nested
/// <see cref="Groups"/>, combined with <see cref="Logic"/>. It holds only plain values, so it can be saved, sent to a
/// server or turned into a query.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class FilterGroup
{
    /// <summary>
    /// Gets or sets how the group's conditions and nested groups combine. Defaults to <see cref="FilterLogic.And"/>.
    /// </summary>
    public FilterLogic Logic { get; set; }

    /// <summary>
    /// Gets or sets the group's conditions.
    /// </summary>
    public List<FilterRule> Rules { get; set; } = [];

    /// <summary>
    /// Gets or sets the groups nested in this one, each combined with the group's conditions as one condition.
    /// </summary>
    public List<FilterGroup> Groups { get; set; } = [];

    /// <summary>
    /// Gets whether any condition in the group, or in a group nested in it, takes part in filtering.
    /// </summary>
    [JsonIgnore]
    public bool IsActive => Rules.Exists(r => r.IsActive) || Groups.Exists(g => g.IsActive);

    /// <summary>
    /// Creates a deep copy of the group.
    /// </summary>
    /// <returns>A new <see cref="FilterGroup"/> with the same values.</returns>
    public FilterGroup Clone() => new()
    {
        Logic = Logic,
        Rules = [.. Rules.Select(r => r.Clone())],
        Groups = [.. Groups.Select(g => g.Clone())],
    };

    /// <summary>
    /// Gets whether an item passes the group, with the same comparisons as <see cref="ColumnFilter.Matches"/>.
    /// Conditions that are not active, or that name a field not in <paramref name="fields"/>, are ignored, so an empty
    /// group passes everything.
    /// </summary>
    /// <param name="valueOf">Returns the value of a field, by its <see cref="FilterField.Name"/>, for the item being
    /// tested.</param>
    /// <param name="fields">The fields, which say how each one's values are compared.</param>
    /// <returns><see langword="true"/> when the item passes.</returns>
    public bool Matches(Func<string, object?> valueOf, IEnumerable<FilterField> fields) =>
        Filtering.FilterGroupEvaluator.Matches(this, valueOf, fields);
}
