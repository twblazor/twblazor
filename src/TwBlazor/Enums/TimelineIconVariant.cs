// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents how the icon of a <see cref="TwBlazor.Components.TwTimelineItem"/> is drawn.
/// </summary>
public enum TimelineIconVariant
{
    /// <summary>
    /// A circle filled with the item's color.
    /// </summary>
    Solid,

    /// <summary>
    /// A circle with a colored outline and a colored icon.
    /// </summary>
    Outline,

    /// <summary>
    /// A small colored dot without an icon, for dense activity feeds.
    /// </summary>
    Dot
}
