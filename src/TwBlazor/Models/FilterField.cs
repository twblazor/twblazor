// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using TwBlazor.Enums;

namespace TwBlazor.Models;

/// <summary>
/// A field a <see cref="Components.TwFilterBuilder"/> lets a person filter on, such as a column of a table or a
/// property of an item.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class FilterField
{
    /// <summary>
    /// Gets or sets the name that identifies the field, stored in <see cref="FilterRule.Field"/>, such as a property
    /// name.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the text shown for the field. Defaults to <see cref="Name"/> when empty.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the kind of values the field holds, which decides the comparisons offered and the field the value
    /// is typed into. <see cref="FilterType.Auto"/> is treated as text.
    /// </summary>
    public FilterType Type { get; set; } = FilterType.Text;

    /// <summary>
    /// Gets or sets the comparisons offered, in order, or <see langword="null"/> for the ones that suit
    /// <see cref="Type"/>.
    /// </summary>
    public IReadOnlyList<FilterOperator>? Operators { get; set; }

    /// <summary>
    /// Gets or sets the values offered for <see cref="FilterType.Boolean"/> and <see cref="FilterType.Enum"/>, each a
    /// value and the text shown for it. <see langword="null"/> offers Yes and No for true or false values.
    /// </summary>
    public IReadOnlyList<KeyValuePair<string, string>>? Choices { get; set; }

    /// <summary>
    /// Gets the text shown for the field: <see cref="Title"/>, or <see cref="Name"/> when there is no title.
    /// </summary>
    [JsonIgnore]
    public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? Name : Title;
}
