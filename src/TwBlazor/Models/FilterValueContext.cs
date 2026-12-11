// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using TwBlazor.Enums;

namespace TwBlazor.Models;

/// <summary>
/// What a <c>ValueTemplate</c> of <see cref="Components.TwFilterEditor"/> or
/// <see cref="Components.TwFilterBuilder"/> needs to render its own field for a condition's value, such as an
/// autocomplete or a date picker.
/// </summary>
/// <param name="Id">The id to give the field, so the condition's label and focus handling find it.</param>
/// <param name="Label">The accessible name for the field, such as "Value". Give it to the field's label, visible or
/// not.</param>
/// <param name="Type">The kind of values being filtered.</param>
/// <param name="Operator">The comparison the value is used with.</param>
/// <param name="Value">The current value, in the culture invariant format of <see cref="FilterCondition.Value"/>.</param>
/// <param name="ValueChanged">Call it with the new value, in the same format, when the field changes.</param>
/// <param name="Field">The field being filtered in a <see cref="Components.TwFilterBuilder"/>, or
/// <see langword="null"/> in a <see cref="Components.TwFilterEditor"/>.</param>
/// <param name="Disabled">Whether the editor is disabled, so the field should be too.</param>
[ExcludeFromCodeCoverage]
public sealed record FilterValueContext(
    string Id,
    string Label,
    FilterType Type,
    FilterOperator Operator,
    string? Value,
    EventCallback<string?> ValueChanged,
    FilterField? Field,
    bool Disabled);
