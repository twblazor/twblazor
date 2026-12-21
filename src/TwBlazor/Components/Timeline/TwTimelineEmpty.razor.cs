// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// Represents the placeholder a <see cref="TwTimeline"/> shows while it has no items.
/// </summary>
/// <remarks>
/// Place it inside the timeline alongside the items. It hides itself as soon as an item is added and shows again
/// when the last one is removed. It is built on <see cref="TwEmpty"/>.
/// </remarks>
public partial class TwTimelineEmpty : TwBlazorComponentBase, IDisposable
{
    private TwTimeline? subscribedTo;

    private TwTimelineTheme theme => options.Theme.Components.Require<TwTimelineTheme>();

    [CascadingParameter] private TwTimeline? parent { get; set; }

    /// <summary>
    /// Gets or sets the title. If not set, shows "No events yet".
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the description shown below the title.
    /// </summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the icon shown above the title.
    /// </summary>
    [Parameter] public Icon? Icon { get; set; } = Enums.Icon.Clock_History;

    /// <summary>
    /// Gets or sets the size of the placeholder.
    /// </summary>
    [Parameter] public Size Size { get; set; } = Size.Sm;

    /// <summary>
    /// Gets or sets extra content, such as a button that adds the first event.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (!ReferenceEquals(subscribedTo, parent))
        {
            Unsubscribe();
            subscribedTo = parent;
            if (subscribedTo is not null)
            {
                subscribedTo.ItemsChanged += OnItemsChanged;
            }
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Stops listening for items being added to or removed from the timeline.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Unsubscribe();
        }
    }

    private bool isVisible => parent is null || !parent.hasItems;

    private string itemClasses => new ClassBuilder(theme.Empty)
        .AddClass(Class)
        .Build();

    private string title => Title ?? localizer[TwStrings.Timeline_Empty];

    private void OnItemsChanged() => _ = InvokeAsync(StateHasChanged);

    private void Unsubscribe()
    {
        if (subscribedTo is not null)
        {
            subscribedTo.ItemsChanged -= OnItemsChanged;
            subscribedTo = null;
        }
    }
}
