// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;
using TwBlazor.Enums;

namespace TwBlazor.Configuration.Components;

/// <summary>
/// Theme configuration for the timeline components (<see cref="TwBlazor.Components.TwTimeline"/>,
/// <see cref="TwBlazor.Components.TwTimelineItem"/> and <see cref="TwBlazor.Components.TwTimelineEmpty"/>).
/// Override any property to customize timeline styles globally.
/// </summary>
/// <remarks>
/// <para>
/// The timeline's list carries <c>data-layout</c> (<c>start</c>, <c>end</c>, <c>center</c> or <c>horizontal</c>),
/// <c>data-alternate</c>, <c>data-size</c> (<c>sm</c>, <c>md</c> or <c>lg</c>) and <c>data-fit</c>
/// (<c>spaced</c> or <c>connected</c>), and names the <c>group/timeline</c> group. Each item names the
/// <c>group/item</c> group and sets <c>aria-current</c> and <c>aria-busy</c>. The classes below use those, such as
/// <c>group-data-[size=sm]/timeline:</c> and <c>group-aria-busy/item:</c>, so one class list covers every layout,
/// size and state.
/// </para>
/// <para>
/// The wide layouts apply from the <c>@xl</c> container query up, measured on the timeline's own width, so a
/// timeline in a narrow sidebar stacks onto a single rail just as it does on a phone. Item colors come from the
/// theme's shared color tokens.
/// </para>
/// </remarks>
[ExcludeFromCodeCoverage]
public class TwTimelineTheme
{
    /// <summary>
    /// Gets or sets the size used when a timeline does not set one.
    /// </summary>
    public Size DefaultSize { get; set; } = Size.Md;

    /// <summary>
    /// Gets or sets the color used for completed and current items when neither the item nor the timeline sets one.
    /// </summary>
    public Enums.Color DefaultColor { get; set; } = Enums.Color.Primary;

    /// <summary>
    /// Gets or sets the classes for the wrapper around the list, which is the query container the wide layouts
    /// measure.
    /// </summary>
    public required string Root { get; set; }

    /// <summary>
    /// Gets or sets the classes for the <c>&lt;ol&gt;</c>, including the scrolling row of a horizontal timeline and
    /// its focus ring.
    /// </summary>
    public required string List { get; set; }

    /// <summary>
    /// Gets or sets the classes for each item's <c>&lt;li&gt;</c>, in every layout and size.
    /// </summary>
    public required string Item { get; set; }

    /// <summary>
    /// Gets or sets the classes for the column opposite the content, which shows the time in the center and
    /// alternate layouts and is hidden otherwise.
    /// </summary>
    public required string Opposite { get; set; }

    /// <summary>
    /// Gets or sets the classes for the rail, which holds the icon and the connector.
    /// </summary>
    public required string Rail { get; set; }

    /// <summary>
    /// Gets or sets the classes for the frame around the icon. It draws the current item's ring, in the item's text
    /// color.
    /// </summary>
    public required string IconFrame { get; set; }

    /// <summary>
    /// Gets or sets the classes for an item's icon in every size. A solid icon adds the item's filled color.
    /// </summary>
    public required string Icon { get; set; }

    /// <summary>
    /// Gets or sets the classes added to an outlined icon or a hollow dot. The outline color comes from the item's
    /// border color, or the neutral strong border for a pending or skipped item without a color.
    /// </summary>
    public required string IconOutline { get; set; }

    /// <summary>
    /// Gets or sets the classes for the glyph inside an icon, including the spin of a loading item. Use
    /// <c>motion-safe:</c> so it stays still for people who ask for reduced motion. A filled current item's dot has
    /// <c>data-glyph="dot"</c>, so it can be sized relative to the icon.
    /// </summary>
    public required string Glyph { get; set; }

    /// <summary>
    /// Gets or sets the classes for a <see cref="TimelineIconVariant.Dot"/> marker in every size.
    /// </summary>
    public required string Dot { get; set; }

    /// <summary>
    /// Gets or sets the classes for the connector line in every layout. Its style comes from <c>data-line</c>
    /// (<c>dashed</c> or <c>dotted</c>) and its color from the item's border color.
    /// </summary>
    public required string Connector { get; set; }

    /// <summary>
    /// Gets or sets the classes for the content column in every layout and size.
    /// </summary>
    public required string Body { get; set; }

    /// <summary>
    /// Gets or sets the classes for the time.
    /// </summary>
    public required string Time { get; set; }

    /// <summary>
    /// Gets or sets the classes added to the time above the title, which hide it once the center and alternate
    /// layouts show it in the opposite column instead.
    /// </summary>
    public required string InlineTime { get; set; }

    /// <summary>
    /// Gets or sets the classes for an item's title in every size.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Gets or sets the classes for an item's description in every size.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Gets or sets the classes for the wrappers around an item's child content and details.
    /// </summary>
    public required string Content { get; set; }

    /// <summary>
    /// Gets or sets the classes for the button that expands and collapses a collapsible item's details. Keep it at
    /// least 24px tall, and 44px on touch screens. It names the <c>group/toggle</c> group.
    /// </summary>
    public required string Toggle { get; set; }

    /// <summary>
    /// Gets or sets the classes for the chevron in the toggle button, which turns while the button is expanded.
    /// </summary>
    public required string ToggleIcon { get; set; }

    /// <summary>
    /// Gets or sets the classes for the <c>&lt;li&gt;</c> that holds a <see cref="TwBlazor.Components.TwTimelineEmpty"/>.
    /// </summary>
    public required string Empty { get; set; }
}
