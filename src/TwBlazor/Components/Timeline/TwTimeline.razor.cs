// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// Represents a list of events in order, such as an activity feed, order tracking, a release history or a build log.
/// </summary>
/// <remarks>
/// Add <see cref="TwTimelineItem"/> children for the events and, optionally, a <see cref="TwTimelineEmpty"/> that is
/// shown while there are none. The timeline renders an ordered list, so screen readers announce how many events it
/// holds. The end, center, alternate and horizontal layouts need room, so until the timeline itself is wide enough
/// (the <c>@xl</c> container size, 36rem) every layout stacks onto a single rail on the start side, with the time
/// above each title. That applies on a phone and in a narrow sidebar alike, and the timeline never scrolls sideways
/// there.
/// </remarks>
public partial class TwTimeline : TwBlazorComponentBase
{
    private int itemCount;

    private TwTimelineTheme theme => options.Theme.Components.Require<TwTimelineTheme>();

    /// <summary>
    /// Gets or sets the direction the items are laid out in.
    /// </summary>
    [Parameter] public TimelineOrientation Orientation { get; set; } = TimelineOrientation.Vertical;

    /// <summary>
    /// Gets or sets where a vertical timeline places its rail and content. Ignored by a horizontal timeline.
    /// </summary>
    [Parameter] public TimelineAlign Align { get; set; } = TimelineAlign.Start;

    /// <summary>
    /// Gets or sets the size of the icons, text and spacing. If not set, uses the theme's default size.
    /// </summary>
    [Parameter] public Size? Size { get; set; }

    /// <summary>
    /// Gets or sets how the connector line meets each icon.
    /// </summary>
    [Parameter] public TimelineConnectorFit ConnectorFit { get; set; } = TimelineConnectorFit.Spaced;

    /// <summary>
    /// Gets or sets the line style of the connectors. An item can override it for the line after it.
    /// </summary>
    [Parameter] public TimelineConnectorStyle ConnectorStyle { get; set; } = TimelineConnectorStyle.Solid;

    /// <summary>
    /// Gets or sets the color of completed and current items. An item can override it.
    /// </summary>
    /// <remarks>If not set, uses the theme's default color.</remarks>
    [Parameter] public Color? Color { get; set; }

    /// <summary>
    /// Gets or sets whether the items are listed newest first. Sets <c>reversed</c> on the list so assistive
    /// technology numbers them in the right order. Declare the items newest first as well.
    /// </summary>
    [Parameter] public bool Reversed { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="TwTimelineItem"/> and <see cref="TwTimelineEmpty"/> children.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Raised when the first item is added or the last one removed, so a <see cref="TwTimelineEmpty"/> can show or
    /// hide itself.
    /// </summary>
    internal event Action? ItemsChanged;

    /// <summary>
    /// Gets whether the timeline has at least one item.
    /// </summary>
    internal bool hasItems => itemCount > 0;

    /// <summary>
    /// Gets whether the items show their time in the column opposite their content once the timeline is wide enough.
    /// </summary>
    internal bool isCentered => !isHorizontal && Align is TimelineAlign.Center or TimelineAlign.Alternate;

    /// <summary>
    /// Gets the color completed and current items use when they do not set one.
    /// </summary>
    internal Color effectiveColor => Color ?? theme.DefaultColor;

    internal void RegisterItem()
    {
        itemCount++;
        if (itemCount == 1)
        {
            ItemsChanged?.Invoke();
        }
    }

    internal void UnregisterItem()
    {
        itemCount = Math.Max(0, itemCount - 1);
        if (itemCount == 0)
        {
            ItemsChanged?.Invoke();
        }
    }

    private bool isHorizontal => Orientation == TimelineOrientation.Horizontal;

    private string layoutName => isHorizontal
        ? "horizontal"
        : Align switch
        {
            TimelineAlign.End => "end",
            TimelineAlign.Center or TimelineAlign.Alternate => "center",
            _ => "start"
        };

    private string size => (Size ?? theme.DefaultSize) switch
    {
        Enums.Size.Sm => "sm",
        Enums.Size.Lg => "lg",
        _ => "md"
    };

    private string fit => ConnectorFit == TimelineConnectorFit.Connected ? "connected" : "spaced";

    private string listClasses => new ClassBuilder(theme.List)
        .AddClass(Class)
        .Build();
}
