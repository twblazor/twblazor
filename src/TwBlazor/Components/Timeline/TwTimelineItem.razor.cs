// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Globalization;
using Microsoft.AspNetCore.Components;
using TwBlazor.Configuration;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// Represents one event in a <see cref="TwTimeline"/>, with a time, an icon on the rail and its content.
/// </summary>
/// <remarks>
/// Set <see cref="Title"/>, <see cref="Time"/> and <see cref="Description"/> for the common case, or use
/// <see cref="ChildContent"/>, <see cref="TimeContent"/> and <see cref="IconContent"/> for your own markup. Each
/// <see cref="Status"/> has its own icon shape and is announced before the title, so the status never relies on
/// color alone.
/// </remarks>
public partial class TwTimelineItem : TwBlazorComponentBase, IDisposable
{
    private bool registered;

    private TwTimelineTheme theme => options.Theme.Components.Require<TwTimelineTheme>();

    [CascadingParameter] private TwTimeline? parent { get; set; }

    /// <summary>
    /// Gets or sets the item's title.
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the item's description, shown below the title.
    /// </summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>
    /// Gets or sets when the event happened. It is rendered in a <c>&lt;time&gt;</c> element and formatted with the
    /// current culture's date format, or with the date and time when it has a time of day.
    /// </summary>
    [Parameter] public DateTime? Time { get; set; }

    /// <summary>
    /// Gets or sets the format <see cref="Time"/> is shown in, such as <c>"d MMM, HH:mm"</c>.
    /// </summary>
    [Parameter] public string? TimeFormat { get; set; }

    /// <summary>
    /// Gets or sets the text shown for the time, such as "Yesterday" or "Q3 2026". When <see cref="Time"/> is also
    /// set it still provides the machine readable <c>datetime</c>.
    /// </summary>
    [Parameter] public string? TimeText { get; set; }

    /// <summary>
    /// Gets or sets the item's status, which sets its default icon, color and announced text.
    /// </summary>
    [Parameter] public TimelineStatus Status { get; set; } = TimelineStatus.Completed;

    /// <summary>
    /// Gets or sets the icon shown in place of the status's default icon.
    /// </summary>
    [Parameter] public Icon? Icon { get; set; }

    /// <summary>
    /// Gets or sets the item's color. It overrides the status color for every status, including pending and skipped
    /// items, which are otherwise neutral.
    /// </summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>
    /// Gets or sets how the icon is drawn.
    /// </summary>
    [Parameter] public TimelineIconVariant IconVariant { get; set; } = TimelineIconVariant.Solid;

    /// <summary>
    /// Gets or sets the line style of the connector after this item. If not set, uses the timeline's style.
    /// </summary>
    [Parameter] public TimelineConnectorStyle? ConnectorStyle { get; set; }

    /// <summary>
    /// Gets or sets whether the connector after this item is shown. The last item never shows one.
    /// </summary>
    [Parameter] public bool ShowConnector { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the event is in progress. Shows a spinner in the icon, which stays still for people who
    /// ask for reduced motion, and sets <c>aria-busy</c> on the item.
    /// </summary>
    [Parameter] public bool Loading { get; set; }

    /// <summary>
    /// Gets or sets whether <see cref="DetailContent"/> is hidden behind a button that expands and collapses it.
    /// </summary>
    /// <remarks>
    /// When the item has a <see cref="Title"/>, the title is the button. Otherwise a "Show details" button is shown.
    /// </remarks>
    [Parameter] public bool Collapsible { get; set; }

    /// <summary>
    /// Gets or sets whether a collapsible item's details are shown. Supports two-way binding with
    /// <c>@bind-Expanded</c>.
    /// </summary>
    [Parameter] public bool Expanded { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked when the details are expanded or collapsed.
    /// </summary>
    [Parameter] public EventCallback<bool> ExpandedChanged { get; set; }

    /// <summary>
    /// Gets or sets the heading level (1 to 6) the title is rendered as. If not set, the title is not a heading.
    /// </summary>
    [Parameter] public int? HeadingLevel { get; set; }

    /// <summary>
    /// Gets or sets extra content shown below the title and description.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Gets or sets custom content for the time. Wrapped in a <c>&lt;time&gt;</c> element when <see cref="Time"/>
    /// is set.
    /// </summary>
    [Parameter] public RenderFragment? TimeContent { get; set; }

    /// <summary>
    /// Gets or sets custom content for the inside of the icon, such as an avatar.
    /// </summary>
    [Parameter] public RenderFragment? IconContent { get; set; }

    /// <summary>
    /// Gets or sets content shown below the item, which <see cref="Collapsible"/> can hide.
    /// </summary>
    [Parameter] public RenderFragment? DetailContent { get; set; }

    /// <summary>
    /// Gets or sets extra classes for the icon.
    /// </summary>
    [Parameter] public string? IconClass { get; set; }

    /// <summary>
    /// Gets or sets extra classes for the connector after this item.
    /// </summary>
    [Parameter] public string? ConnectorClass { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();

        if (parent is not null)
        {
            parent.RegisterItem();
            registered = true;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Unregisters the item from its timeline.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing && registered)
        {
            parent?.UnregisterItem();
            registered = false;
        }
    }

    private bool isCentered => parent?.isCentered ?? false;

    /// <summary>
    /// Gets the icon's color classes: none for a dot, a neutral outline when there is no color, an outline in the
    /// color for outlined icons, and a fill otherwise.
    /// </summary>
    /// <returns>The color classes for the icon.</returns>
    private string GetIconColor()
    {
        if (IconVariant == TimelineIconVariant.Dot)
        {
            return string.Empty;
        }

        if (resolvedColor is not { } value)
        {
            return neutralOutline;
        }

        if (isOutlined)
        {
            return $"{theme.IconOutline} {colorBuilder.GetBorderColor(value)} {colorBuilder.GetTextColor(value)}";
        }

        return colorBuilder.GetFilledVariantColor(value);
    }

    private bool isCollapsible => Collapsible && DetailContent is not null;

    private string toggleId => $"{Id}-toggle";

    private string detailsId => $"{Id}-details";

    /// <summary>
    /// Gets the color the item is drawn in, or <see langword="null"/> when it is drawn in neutral colors.
    /// </summary>
    private Color? resolvedColor => Status switch
    {
        TimelineStatus.Completed or TimelineStatus.Current => Color ?? parent?.effectiveColor ?? theme.DefaultColor,
        TimelineStatus.Error => Color ?? Enums.Color.Danger,
        _ => Color
    };

    // Pending and skipped items have not happened, so even with a color they keep an outline rather than a fill.
    private bool isOutlined => IconVariant == TimelineIconVariant.Outline
        || Status is TimelineStatus.Pending or TimelineStatus.Skipped;

    private string statusText => Status switch
    {
        TimelineStatus.Current => localizer[TwStrings.Timeline_Current],
        TimelineStatus.Pending => localizer[TwStrings.Timeline_Pending],
        TimelineStatus.Error => localizer[TwStrings.Timeline_Error],
        TimelineStatus.Skipped => localizer[TwStrings.Timeline_Skipped],
        _ => localizer[TwStrings.Timeline_Completed]
    };

    private string statusName => Status.ToString().ToLowerInvariant();

    private Icon? glyph => Loading
        ? Enums.Icon.Arrow_Repeat
        : Icon ?? Status switch
        {
            TimelineStatus.Completed => Enums.Icon.Check_Lg,
            TimelineStatus.Current => Enums.Icon.Dot,
            TimelineStatus.Error => Enums.Icon.X_Lg,
            TimelineStatus.Skipped => Enums.Icon.Dash_Lg,
            _ => null
        };

    // On a solid fill the thin dot glyph almost disappears, so a filled current item draws its dot as an element instead,
    // which the theme sizes exactly and the icon centres, unlike a font glyph.
    private bool isFilledDot => !Loading && Icon is null && Status == TimelineStatus.Current && IconContent is null
        && IconVariant == TimelineIconVariant.Solid && resolvedColor is not null;

    private string? connectorLine => (ConnectorStyle ?? parent?.ConnectorStyle ?? TimelineConnectorStyle.Solid) switch
    {
        TimelineConnectorStyle.Dashed => "dashed",
        TimelineConnectorStyle.Dotted => "dotted",
        _ => null
    };

    private string? formattedTime => TimeText ?? (Time is { } time ? FormatTime(time) : null);

    private bool hasTime => TimeContent is not null || formattedTime is not null;

    private string FormatTime(DateTime time)
    {
        var formats = localizer.Formats;
        if (TimeFormat is not null)
        {
            return formats.Format(time, TimeFormat);
        }

        return time.TimeOfDay == TimeSpan.Zero ? formats.Format(time, formats.MediumDate) : formats.FormatDateTime(time);
    }

    private string? machineTime => Time switch
    {
        null => null,
        { TimeOfDay.Ticks: 0 } time => time.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        { Second: 0 } time => time.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
        { } time => time.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)
    };

    private TwBlazorColor colors => options.Theme.Colors;

    // A neutral outline uses the shared strong border so a pending item still meets 3:1 contrast.
    private string neutralOutline => new ClassBuilder(theme.IconOutline)
        .AddClass(colors.NeutralSurface.BorderStrong)
        .AddClass(colors.NeutralText.Muted)
        .Build();

    private string itemClasses => new ClassBuilder(theme.Item)
        .AddClass(Class)
        .Build();

    // The frame's text color is the color of the current item's ring.
    private string frameClasses => new ClassBuilder(theme.IconFrame)
        .AddClass(colorBuilder.GetTextColor(resolvedColor), resolvedColor is not null)
        .Build();

    private string iconClasses
    {
        get
        {
            return new ClassBuilder(theme.Icon)
                .AddClass(GetIconColor())
                .AddClass(IconClass ?? string.Empty)
                .Build();
        }
    }

    private string dotClasses => new ClassBuilder(theme.Dot)
        .AddClass(resolvedColor is { } color ? colorBuilder.GetFilledVariantColor(color) : neutralOutline)
        .Build();

    private string connectorClasses => new ClassBuilder(theme.Connector)
        .AddClass(Status == TimelineStatus.Completed && resolvedColor is { } color
            ? colorBuilder.GetBorderColor(color)
            : colors.NeutralSurface.BorderStrong)
        .AddClass(ConnectorClass ?? string.Empty)
        .Build();

    private string inlineTimeClasses => new ClassBuilder(theme.Time)
        .AddClass(theme.InlineTime)
        .Build();

    private async Task ToggleAsync()
    {
        Expanded = !Expanded;
        await ExpandedChanged.InvokeAsync(Expanded);
    }

    private RenderFragment RenderTitle(RenderFragment content) => builder =>
    {
        builder.OpenElement(0, HeadingLevel is { } level ? $"h{Math.Clamp(level, 1, 6)}" : "div");
        builder.AddAttribute(1, "class", theme.Title);
        builder.AddContent(2, content);
        builder.CloseElement();
    };
}
