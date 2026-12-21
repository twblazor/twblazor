// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents the state of a <see cref="TwBlazor.Components.TwTimelineItem"/>. Each status has its own icon shape
/// and announced text, so it never relies on color alone.
/// </summary>
public enum TimelineStatus
{
    /// <summary>
    /// The event has happened. Shown as a filled circle with a check mark.
    /// </summary>
    Completed,

    /// <summary>
    /// The event is happening now. Shown as a ringed circle with a dot, and marked with <c>aria-current="step"</c>.
    /// </summary>
    Current,

    /// <summary>
    /// The event has not happened yet. Shown as an empty outlined circle.
    /// </summary>
    Pending,

    /// <summary>
    /// The event failed. Shown as a filled circle with a cross, in the danger color by default.
    /// </summary>
    Error,

    /// <summary>
    /// The event was skipped. Shown as a dashed circle with a dash.
    /// </summary>
    Skipped
}
