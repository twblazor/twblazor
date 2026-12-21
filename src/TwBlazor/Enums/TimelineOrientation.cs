// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents the direction a <see cref="TwBlazor.Components.TwTimeline"/> lays its items out in.
/// </summary>
public enum TimelineOrientation
{
    /// <summary>
    /// Items run top to bottom along a vertical rail.
    /// </summary>
    Vertical,

    /// <summary>
    /// Items run along a horizontal rail with their content below it, and the list scrolls sideways when the items
    /// do not fit. Below the timeline's stack breakpoint the items stack vertically instead.
    /// </summary>
    Horizontal
}
