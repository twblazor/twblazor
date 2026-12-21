// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents the line style of the connector between two items in a <see cref="TwBlazor.Components.TwTimeline"/>.
/// </summary>
public enum TimelineConnectorStyle
{
    /// <summary>
    /// A solid line.
    /// </summary>
    Solid,

    /// <summary>
    /// A dashed line, often used for the part of a timeline still to come.
    /// </summary>
    Dashed,

    /// <summary>
    /// A dotted line.
    /// </summary>
    Dotted
}
