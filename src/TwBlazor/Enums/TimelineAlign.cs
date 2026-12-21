// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents where a vertical <see cref="TwBlazor.Components.TwTimeline"/> places its rail and content.
/// </summary>
/// <remarks>
/// Start and end are logical sides, so they mirror in a right to left layout.
/// </remarks>
public enum TimelineAlign
{
    /// <summary>
    /// The rail sits on the start side, with the time and content after it.
    /// </summary>
    Start,

    /// <summary>
    /// The rail sits on the end side, with the content before it, aligned to the end.
    /// </summary>
    End,

    /// <summary>
    /// The rail runs down the middle, with the time on the start side and the content on the end side.
    /// </summary>
    Center,

    /// <summary>
    /// The rail runs down the middle, and items swap sides one after another.
    /// </summary>
    Alternate
}
