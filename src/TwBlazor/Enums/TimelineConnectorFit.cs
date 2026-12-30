// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents how the connector line of a <see cref="TwBlazor.Components.TwTimeline"/> meets each icon.
/// </summary>
public enum TimelineConnectorFit
{
    /// <summary>
    /// The line stops short of each icon, leaving a small gap around it.
    /// </summary>
    Spaced,

    /// <summary>
    /// The line touches each icon, so the rail reads as one unbroken line.
    /// </summary>
    Connected
}
