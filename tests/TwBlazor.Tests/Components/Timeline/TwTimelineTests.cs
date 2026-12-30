using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using TwBlazor.Components;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;

namespace TwBlazor.Tests.Components.Timeline;

public class TwTimelineTests : TwBlazorTestBase
{
    private TwTimelineTheme theme => Theme.Components.Require<TwTimelineTheme>();

    private static string ClassesOf(IElement element) => element.GetAttribute("class") ?? string.Empty;

    private static void AssertHasClasses(IElement element, string expected)
    {
        var classes = ClassesOf(element).Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
        foreach (var expectedClass in expected.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Contains(expectedClass, classes);
        }
    }

    private IRenderedComponent<TwTimeline> RenderTimeline(
        Action<ComponentParameterCollectionBuilder<TwTimeline>>? configure,
        params Action<ComponentParameterCollectionBuilder<TwTimelineItem>>[] items) =>
        TestContext.Render<TwTimeline>(p =>
        {
            configure?.Invoke(p);
            foreach (var item in items)
            {
                p.AddChildContent<TwTimelineItem>(item);
            }
        });

    private IRenderedComponent<TwTimeline> RenderOne(
        Action<ComponentParameterCollectionBuilder<TwTimelineItem>> item,
        Action<ComponentParameterCollectionBuilder<TwTimeline>>? configure = null) =>
        RenderTimeline(configure, item);

    private static IElement IconOf(IRenderedComponent<TwTimeline> cut) => cut.Find("li [data-status]");

    private static IElement FrameOf(IRenderedComponent<TwTimeline> cut) => IconOf(cut).ParentElement!;

    private static IElement? ConnectorOf(IRenderedComponent<TwTimeline> cut) => cut.FindAll("li [aria-hidden=true] > span:nth-child(2)") is [var connector, ..] ? connector : null;

    private static IElement BodyOf(IRenderedComponent<TwTimeline> cut) => cut.Find("li > [aria-hidden=true] + div");

    private string neutralOutline => $"{theme.IconOutline} {Theme.Colors.NeutralSurface.BorderStrong} {Theme.Colors.NeutralText.Muted}";

    // ---- The list ----

    [Fact]
    public void TwTimeline_RendersAnOrderedListInAQueryContainer()
    {
        var cut = RenderTimeline(p => p.Add(x => x.AriaLabel, "Order history").Add(x => x.Class, "my-timeline"),
            i => i.Add(x => x.Title, "Placed"),
            i => i.Add(x => x.Title, "Shipped"));

        AssertHasClasses(cut.Find("div"), theme.Root);
        var list = cut.Find("div > ol");
        Assert.Equal("Order history", list.GetAttribute("aria-label"));
        AssertHasClasses(list, $"{theme.List} my-timeline");
        Assert.Null(list.GetAttribute("tabindex"));
        Assert.False(list.HasAttribute("reversed"));
        Assert.Equal(2, cut.FindAll("ol > li").Count);
    }

    [Fact]
    public void TwTimeline_DefaultsToTheStartLayout_AtTheThemesSize()
    {
        var cut = RenderTimeline(null, i => i.Add(x => x.Title, "Placed"));

        var list = cut.Find("ol");
        Assert.Equal("start", list.GetAttribute("data-layout"));
        Assert.Equal("md", list.GetAttribute("data-size"));
        Assert.Equal("spaced", list.GetAttribute("data-fit"));
        Assert.False(list.HasAttribute("data-alternate"));
    }

    [Theory]
    [InlineData(TimelineAlign.Start, "start")]
    [InlineData(TimelineAlign.End, "end")]
    [InlineData(TimelineAlign.Center, "center")]
    [InlineData(TimelineAlign.Alternate, "center")]
    public void TwTimeline_Align_SetsTheLayout(TimelineAlign align, string expected)
    {
        var cut = RenderTimeline(p => p.Add(x => x.Align, align), i => i.Add(x => x.Title, "Placed"));

        Assert.Equal(expected, cut.Find("ol").GetAttribute("data-layout"));
    }

    [Fact]
    public void TwTimeline_Alternate_MarksTheList()
    {
        var cut = RenderTimeline(p => p.Add(x => x.Align, TimelineAlign.Alternate), i => i.Add(x => x.Title, "Placed"));

        Assert.True(cut.Find("ol").HasAttribute("data-alternate"));
    }

    [Theory]
    [InlineData(Size.Sm, "sm")]
    [InlineData(Size.Md, "md")]
    [InlineData(Size.Lg, "lg")]
    public void TwTimeline_Size_SetsTheSize(Size size, string expected)
    {
        var cut = RenderTimeline(p => p.Add(x => x.Size, size), i => i.Add(x => x.Title, "Placed"));

        Assert.Equal(expected, cut.Find("ol").GetAttribute("data-size"));
    }

    [Fact]
    public void TwTimeline_ConnectedFit_SetsTheFit()
    {
        var cut = RenderTimeline(p => p.Add(x => x.ConnectorFit, TimelineConnectorFit.Connected), i => i.Add(x => x.Title, "Placed"));

        Assert.Equal("connected", cut.Find("ol").GetAttribute("data-fit"));
    }

    [Fact]
    public void TwTimeline_Reversed_SetsTheReversedAttribute()
    {
        var cut = RenderTimeline(p => p.Add(x => x.Reversed, true), i => i.Add(x => x.Title, "Newest"));

        Assert.True(cut.Find("ol").HasAttribute("reversed"));
    }

    [Fact]
    public void TwTimeline_Horizontal_IsFocusable_AndIgnoresAlign()
    {
        var cut = RenderTimeline(p => p.Add(x => x.Orientation, TimelineOrientation.Horizontal).Add(x => x.Align, TimelineAlign.Alternate),
            i => i.Add(x => x.Title, "Plan").Add(x => x.TimeText, "Q1"));

        var list = cut.Find("ol");
        Assert.Equal("horizontal", list.GetAttribute("data-layout"));
        Assert.False(list.HasAttribute("data-alternate"));
        Assert.Equal("0", list.GetAttribute("tabindex"));
        Assert.Equal(2, cut.Find("li").Children.Length);
    }

    [Fact]
    public void TwTimeline_Theme_WideLayoutsUseAContainerQuery()
    {
        Assert.Contains("@container", theme.Root);
        Assert.Contains("@xl:group-data-[layout=center]/timeline:grid", theme.Item);
        Assert.Contains("@xl:data-[layout=horizontal]:flex-row", theme.List);
    }

    // ---- Content and time ----

    [Fact]
    public void TwTimelineItem_RendersTitleAndDescription()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Shipped").Add(x => x.Description, "On its way."));

        Assert.Contains("Shipped", cut.Find("li").TextContent);
        var description = cut.Find("li p");
        Assert.Equal("On its way.", description.TextContent);
        AssertHasClasses(description, theme.Description);
        AssertHasClasses(description.PreviousElementSibling!, theme.Title);
    }

    [Fact]
    public void TwTimelineItem_Time_WithATimeOfDay_ShowsTheDateAndTime()
    {
        var time = new DateTime(2026, 12, 12, 9, 14, 0);
        var cut = RenderOne(i => i.Add(x => x.Title, "Placed").Add(x => x.Time, time));

        var element = cut.Find("time");
        Assert.Equal("2026-12-12T09:14", element.GetAttribute("datetime"));
        Assert.Equal(Localizer.Formats.FormatDateTime(time), element.TextContent);
        AssertHasClasses(element.ParentElement!, $"{theme.Time} {theme.InlineTime}");
    }

    [Fact]
    public void TwTimelineItem_Time_AtMidnight_ShowsOnlyTheDate()
    {
        var time = new DateTime(2026, 12, 13);
        var cut = RenderOne(i => i.Add(x => x.Title, "Shipped").Add(x => x.Time, time));

        var element = cut.Find("time");
        Assert.Equal("2026-12-13", element.GetAttribute("datetime"));
        Assert.Equal(Localizer.Formats.Format(time, Localizer.Formats.MediumDate), element.TextContent);
    }

    [Fact]
    public void TwTimelineItem_Time_WithSeconds_KeepsThemInTheDatetime()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Placed").Add(x => x.Time, new DateTime(2026, 12, 12, 9, 14, 30)));

        Assert.Equal("2026-12-12T09:14:30", cut.Find("time").GetAttribute("datetime"));
    }

    [Fact]
    public void TwTimelineItem_TimeFormat_FormatsTheTime()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Placed").Add(x => x.Time, new DateTime(2026, 12, 12, 9, 14, 0)).Add(x => x.TimeFormat, "HH:mm"));

        Assert.Equal("09:14", cut.Find("time").TextContent);
    }

    [Fact]
    public void TwTimelineItem_TimeText_ReplacesTheShownTime_ButKeepsTheDatetime()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Commented").Add(x => x.Time, new DateTime(2026, 12, 21, 10, 55, 0)).Add(x => x.TimeText, "5 minutes ago"));

        var element = cut.Find("time");
        Assert.Equal("5 minutes ago", element.TextContent);
        Assert.Equal("2026-12-21T10:55", element.GetAttribute("datetime"));
    }

    [Fact]
    public void TwTimelineItem_TimeTextAlone_RendersWithoutATimeElement()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Launch").Add(x => x.TimeText, "Q4"));

        Assert.Empty(cut.FindAll("time"));
        Assert.Contains("Q4", BodyOf(cut).TextContent);
    }

    [Fact]
    public void TwTimelineItem_TimeContent_IsWrappedInTheTimeElement()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Placed").Add(x => x.Time, new DateTime(2026, 12, 12)).Add(x => x.TimeContent, "<strong>Friday</strong>"));

        Assert.Equal("Friday", cut.Find("time strong").TextContent);
    }

    [Fact]
    public void TwTimelineItem_ChildContent_RendersBelowTheTitle()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Commented").AddChildContent("<p class=\"quote\">Looks good</p>"));

        var quote = cut.Find(".quote");
        Assert.Equal("Looks good", quote.TextContent);
        AssertHasClasses(quote.ParentElement!, theme.Content);
    }

    // ---- Status ----

    [Theory]
    [InlineData(TimelineStatus.Completed, TwStrings.Timeline_Completed, "bi-check-lg")]
    [InlineData(TimelineStatus.Error, TwStrings.Timeline_Error, "bi-x-lg")]
    [InlineData(TimelineStatus.Skipped, TwStrings.Timeline_Skipped, "bi-dash-lg")]
    public void TwTimelineItem_Status_IsAnnouncedBeforeTheTitle_AndHasItsOwnIcon(TimelineStatus status, string key, string iconClass)
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Deploy").Add(x => x.Status, status));

        Assert.Equal($"{Localizer[key]}, ", cut.Find($"li .{Theme.Display.ScreenReaderOnly}").TextContent);
        var glyph = cut.Find("li i");
        Assert.Contains(iconClass, ClassesOf(glyph));
        AssertHasClasses(glyph, theme.Glyph);
        Assert.Equal(status.ToString().ToLowerInvariant(), IconOf(cut).GetAttribute("data-status"));
    }

    [Fact]
    public void TwTimelineItem_Pending_IsAnEmptyNeutralCircle()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Deliver").Add(x => x.Status, TimelineStatus.Pending));

        Assert.Equal($"{Localizer[TwStrings.Timeline_Pending]}, ", cut.Find($"li .{Theme.Display.ScreenReaderOnly}").TextContent);
        Assert.Empty(cut.FindAll("li i"));
        AssertHasClasses(IconOf(cut), neutralOutline);
    }

    [Fact]
    public void TwTimelineItem_StatusWithoutATitle_IsStillAnnounced()
    {
        var cut = RenderOne(i => i.Add(x => x.Status, TimelineStatus.Error).AddChildContent("<span>Custom</span>"));

        Assert.Equal(Localizer[TwStrings.Timeline_Error], cut.Find($"li .{Theme.Display.ScreenReaderOnly}").TextContent);
    }

    [Fact]
    public void TwTimelineItem_StatusTexts_AreEnglishByDefault()
    {
        Assert.Equal("Completed", Localizer[TwStrings.Timeline_Completed]);
        Assert.Equal("In progress", Localizer[TwStrings.Timeline_Current]);
        Assert.Equal("Pending", Localizer[TwStrings.Timeline_Pending]);
        Assert.Equal("Failed", Localizer[TwStrings.Timeline_Error]);
        Assert.Equal("Skipped", Localizer[TwStrings.Timeline_Skipped]);
    }

    [Theory]
    [InlineData(TimelineStatus.Current, "step")]
    [InlineData(TimelineStatus.Completed, null)]
    [InlineData(TimelineStatus.Pending, null)]
    public void TwTimelineItem_OnlyTheCurrentItem_HasAriaCurrent(TimelineStatus status, string? expected)
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Step").Add(x => x.Status, status));

        Assert.Equal(expected, cut.Find("li").GetAttribute("aria-current"));
    }

    [Fact]
    public void TwTimelineItem_Frame_DrawsTheCurrentRingInTheItemsColor()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Now").Add(x => x.Status, TimelineStatus.Current).Add(x => x.Color, Color.Info));

        AssertHasClasses(FrameOf(cut), $"{theme.IconFrame} {ColorBuilder.GetTextColor(Color.Info)}");
        Assert.Contains("group-aria-[current=step]/item:outline-2", theme.IconFrame);
    }

    [Fact]
    public void TwTimelineItem_FilledCurrent_DrawsADotTheThemeSizes()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Now").Add(x => x.Status, TimelineStatus.Current));

        Assert.Equal($"{Localizer[TwStrings.Timeline_Current]}, ", cut.Find($"li .{Theme.Display.ScreenReaderOnly}").TextContent);
        Assert.Empty(cut.FindAll("li i"));
        var dot = cut.Find("li [data-glyph=dot]");
        Assert.Equal("span", dot.LocalName);
        AssertHasClasses(dot, theme.Glyph);
        Assert.Contains("data-[glyph=dot]:bg-current", theme.Glyph);
    }

    [Fact]
    public void TwTimelineItem_FilledCurrentWithAnIcon_ShowsTheIcon()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Now").Add(x => x.Status, TimelineStatus.Current).Add(x => x.Icon, TwBlazor.Enums.Icon.Truck));

        Assert.Contains("bi-truck", ClassesOf(cut.Find("li i")));
        Assert.Empty(cut.FindAll("li [data-glyph]"));
    }

    [Fact]
    public void TwTimelineItem_OutlinedCurrent_KeepsTheSmallDot()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Now").Add(x => x.Status, TimelineStatus.Current).Add(x => x.IconVariant, TimelineIconVariant.Outline));

        var glyph = cut.Find("li i");
        Assert.Contains("bi-dot", ClassesOf(glyph));
        Assert.False(glyph.HasAttribute("data-glyph"));
    }

    [Fact]
    public void TwTimelineItem_OtherGlyphs_AreNotSizedAsADot()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done"));

        Assert.False(cut.Find("li i").HasAttribute("data-glyph"));
    }

    [Fact]
    public void TwTimelineItem_Loading_ShowsASpinner_AndIsBusy()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Importing").Add(x => x.Status, TimelineStatus.Current).Add(x => x.Loading, true));

        Assert.Equal("true", cut.Find("li").GetAttribute("aria-busy"));
        Assert.Contains("bi-arrow-repeat", ClassesOf(cut.Find("li i")));
        Assert.Contains("group-aria-busy/item:motion-safe:animate-spin", theme.Glyph);
    }

    [Fact]
    public void TwTimelineItem_NotLoading_IsNotBusy()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done"));

        Assert.Null(cut.Find("li").GetAttribute("aria-busy"));
    }

    [Fact]
    public void TwTimelineItem_RailIsHiddenFromAssistiveTechnology()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done"));

        var rail = cut.Find("li > div[aria-hidden]");
        Assert.Equal("true", rail.GetAttribute("aria-hidden"));
        AssertHasClasses(rail, theme.Rail);
    }

    // ---- Colors and icons ----

    [Fact]
    public void TwTimelineItem_Completed_UsesTheThemesDefaultColor()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done"));

        AssertHasClasses(IconOf(cut), $"{theme.Icon} {ColorBuilder.GetFilledVariantColor(theme.DefaultColor)}");
    }

    [Fact]
    public void TwTimelineItem_Completed_UsesTheTimelinesColor_UnlessItHasItsOwn()
    {
        var cut = RenderTimeline(p => p.Add(x => x.Color, Color.Success),
            i => i.Add(x => x.Title, "Inherited"),
            i => i.Add(x => x.Title, "Own").Add(x => x.Color, Color.Accent));

        var icons = cut.FindAll("li [data-status]");
        AssertHasClasses(icons[0], ColorBuilder.GetFilledVariantColor(Color.Success));
        AssertHasClasses(icons[1], ColorBuilder.GetFilledVariantColor(Color.Accent));
    }

    [Fact]
    public void TwTimelineItem_Error_IsDangerByDefault()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Failed").Add(x => x.Status, TimelineStatus.Error));

        AssertHasClasses(IconOf(cut), ColorBuilder.GetFilledVariantColor(Color.Danger));
    }

    [Fact]
    public void TwTimelineItem_PendingWithAColor_IsOutlinedInIt()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Later").Add(x => x.Status, TimelineStatus.Pending).Add(x => x.Color, Color.Warning));

        var icon = IconOf(cut);
        AssertHasClasses(icon, $"{theme.IconOutline} {ColorBuilder.GetBorderColor(Color.Warning)} {ColorBuilder.GetTextColor(Color.Warning)}");
        Assert.DoesNotContain(Theme.Colors.NeutralText.Muted.Split(' ')[0], ClassesOf(icon));
    }

    [Fact]
    public void TwTimelineItem_Skipped_IsMarkedForADashedOutline()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Skipped").Add(x => x.Status, TimelineStatus.Skipped));

        AssertHasClasses(IconOf(cut), neutralOutline);
        Assert.Contains("data-[status=skipped]:border-dashed", theme.Icon);
    }

    [Fact]
    public void TwTimelineItem_OutlineVariant_UsesTheBorderAndTextColors()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Uploaded").Add(x => x.IconVariant, TimelineIconVariant.Outline));

        AssertHasClasses(IconOf(cut), $"{theme.IconOutline} {ColorBuilder.GetBorderColor(Color.Primary)} {ColorBuilder.GetTextColor(Color.Primary)}");
    }

    [Fact]
    public void TwTimelineItem_DotVariant_DrawsADotWithoutAnIcon()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Commented").Add(x => x.IconVariant, TimelineIconVariant.Dot));

        Assert.Empty(cut.FindAll("li i"));
        AssertHasClasses(IconOf(cut).FirstElementChild!, $"{theme.Dot} {ColorBuilder.GetFilledVariantColor(Color.Primary)}");
    }

    [Fact]
    public void TwTimelineItem_DotVariant_PendingIsHollow()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Later").Add(x => x.Status, TimelineStatus.Pending).Add(x => x.IconVariant, TimelineIconVariant.Dot));

        AssertHasClasses(IconOf(cut).FirstElementChild!, neutralOutline);
    }

    [Fact]
    public void TwTimelineItem_Icon_ReplacesTheDefaultIcon()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Shipped").Add(x => x.Icon, TwBlazor.Enums.Icon.Truck));

        Assert.Contains("bi-truck", ClassesOf(cut.Find("li i")));
    }

    [Fact]
    public void TwTimelineItem_IconContent_ReplacesTheIcon()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Ada commented").Add(x => x.IconContent, "<span class=\"initials\">AL</span>").Add(x => x.IconClass, "my-icon"));

        Assert.Equal("AL", cut.Find(".initials").TextContent);
        Assert.Empty(cut.FindAll("li i"));
        AssertHasClasses(IconOf(cut), "my-icon");
    }

    // ---- Connectors ----

    [Fact]
    public void TwTimelineItem_ConnectorAfterACompletedItem_IsInItsColor()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done"));

        var connector = ConnectorOf(cut)!;
        AssertHasClasses(connector, $"{theme.Connector} {ColorBuilder.GetBorderColor(Color.Primary)}");
        Assert.False(connector.HasAttribute("data-line"));
    }

    [Fact]
    public void TwTimelineItem_ConnectorAfterAPendingItem_IsNeutral()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Later").Add(x => x.Status, TimelineStatus.Pending));

        AssertHasClasses(ConnectorOf(cut)!, Theme.Colors.NeutralSurface.BorderStrong);
    }

    [Fact]
    public void TwTimelineItem_ConnectorStyle_ComesFromTheTimeline_UnlessTheItemSetsOne()
    {
        var cut = RenderTimeline(p => p.Add(x => x.ConnectorStyle, TimelineConnectorStyle.Dashed),
            i => i.Add(x => x.Title, "Inherited"),
            i => i.Add(x => x.Title, "Own").Add(x => x.ConnectorStyle, TimelineConnectorStyle.Dotted).Add(x => x.ConnectorClass, "my-line"));

        var connectors = cut.FindAll("li [aria-hidden=true] > span:nth-child(2)");
        Assert.Equal("dashed", connectors[0].GetAttribute("data-line"));
        Assert.Equal("dotted", connectors[1].GetAttribute("data-line"));
        AssertHasClasses(connectors[1], "my-line");
    }

    [Fact]
    public void TwTimelineItem_ShowConnectorFalse_LeavesOutTheConnector()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done").Add(x => x.ShowConnector, false));

        Assert.Null(ConnectorOf(cut));
    }

    [Fact]
    public void TwTimelineItem_Theme_HidesTheLastConnector_AndStylesLinesFromDataAttributes()
    {
        Assert.Contains("group/item", theme.Item);
        Assert.Contains("group-last/item:hidden", theme.Connector);
        Assert.Contains("data-[line=dashed]:border-dashed", theme.Connector);
        Assert.Contains("group-data-[fit=connected]/timeline:m-0", theme.Connector);
    }

    // ---- Layouts ----

    [Fact]
    public void TwTimelineItem_StartLayout_HasNoOppositeColumn()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Done").Add(x => x.TimeText, "Monday"));

        var item = cut.Find("li");
        AssertHasClasses(item, theme.Item);
        Assert.Equal(2, item.Children.Length);
        AssertHasClasses(BodyOf(cut), theme.Body);
    }

    [Theory]
    [InlineData(TimelineAlign.Center)]
    [InlineData(TimelineAlign.Alternate)]
    public void TwTimelineItem_CenterLayouts_ShowTheTimeInTheOppositeColumn(TimelineAlign align)
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Keynote").Add(x => x.TimeText, "09:30"), p => p.Add(x => x.Align, align));

        var opposite = cut.Find("li").FirstElementChild!;
        AssertHasClasses(opposite, theme.Opposite);
        Assert.Contains("09:30", opposite.TextContent);

        // The time above the title stays for when the timeline is too narrow and stacks.
        AssertHasClasses(BodyOf(cut).FirstElementChild!, theme.InlineTime);
        Assert.Contains("09:30", BodyOf(cut).TextContent);
    }

    [Fact]
    public void TwTimelineItem_EndLayout_HasNoOppositeColumn()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Opened"), p => p.Add(x => x.Align, TimelineAlign.End));

        Assert.Equal(2, cut.Find("li").Children.Length);
    }

    [Fact]
    public void TwTimelineItem_WithoutATimeline_RendersAsAStartItem()
    {
        var cut = TestContext.Render<TwTimelineItem>(p => p.Add(x => x.Title, "Alone").Add(x => x.Class, "solo"));

        var item = cut.Find("li");
        AssertHasClasses(item, $"{theme.Item} solo");
        Assert.Equal(2, item.Children.Length);
        Assert.Contains("Alone", item.TextContent);
    }

    // ---- Details ----

    [Fact]
    public void TwTimelineItem_DetailContent_IsShownWhenNotCollapsible()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Build").Add(x => x.DetailContent, "<pre>log</pre>"));

        var details = cut.Find("pre").ParentElement!;
        Assert.False(details.HasAttribute("hidden"));
        Assert.Null(details.GetAttribute("role"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void TwTimelineItem_Collapsible_TheTitleIsTheToggle()
    {
        var expanded = new List<bool>();
        var cut = RenderOne(i => i
            .Add(x => x.Title, "Run tests")
            .Add(x => x.Collapsible, true)
            .Add(x => x.HeadingLevel, 3)
            .Add(x => x.DetailContent, "<pre>log</pre>")
            .Add(x => x.ExpandedChanged, (bool value) => expanded.Add(value)));

        var button = cut.Find("h3 button");
        Assert.Equal("Run tests", button.TextContent.Trim());
        Assert.Equal("false", button.GetAttribute("aria-expanded"));
        AssertHasClasses(button, theme.Toggle);
        AssertHasClasses(cut.Find("h3 button i"), theme.ToggleIcon);

        var details = cut.Find($"#{button.GetAttribute("aria-controls")}");
        Assert.Equal("group", details.GetAttribute("role"));
        Assert.Equal(button.Id, details.GetAttribute("aria-labelledby"));
        Assert.True(details.HasAttribute("hidden"));

        button.Click();

        Assert.Equal("true", cut.Find("h3 button").GetAttribute("aria-expanded"));
        Assert.False(cut.Find("pre").ParentElement!.HasAttribute("hidden"));
        Assert.Equal([true], expanded);
    }

    [Fact]
    public void TwTimelineItem_Collapsible_AnnouncesTheStatusOutsideTheToggle()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Run tests").Add(x => x.Status, TimelineStatus.Error).Add(x => x.Collapsible, true).Add(x => x.DetailContent, "<pre>log</pre>"));

        var button = cut.Find("button");
        Assert.DoesNotContain(Localizer[TwStrings.Timeline_Error], button.TextContent);
        Assert.Contains(Localizer[TwStrings.Timeline_Error], button.ParentElement!.TextContent);
    }

    [Fact]
    public void TwTimelineItem_Collapsible_Expanded_StartsOpen()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Run tests").Add(x => x.Collapsible, true).Add(x => x.Expanded, true).Add(x => x.DetailContent, "<pre>log</pre>"));

        Assert.Equal("true", cut.Find("button").GetAttribute("aria-expanded"));
        Assert.False(cut.Find("pre").ParentElement!.HasAttribute("hidden"));
    }

    [Fact]
    public void TwTimelineItem_CollapsibleWithoutATitle_ShowsADetailsButton()
    {
        var cut = RenderOne(i => i.Add(x => x.Collapsible, true).Add(x => x.DetailContent, "<pre>log</pre>"));

        var button = cut.Find("button");
        Assert.Equal(Localizer[TwStrings.Timeline_ShowDetails], button.TextContent.Trim());

        button.Click();

        Assert.Equal(Localizer[TwStrings.Timeline_HideDetails], cut.Find("button").TextContent.Trim());
    }

    [Fact]
    public void TwTimelineItem_CollapsibleWithoutDetails_HasNoToggle()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Publish").Add(x => x.Collapsible, true));

        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void TwTimelineItem_HeadingLevel_IsClamped()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Publish").Add(x => x.HeadingLevel, 9));

        Assert.NotNull(cut.Find("h6"));
    }

    [Fact]
    public void TwTimelineItem_WithoutHeadingLevel_TitleIsNotAHeading()
    {
        var cut = RenderOne(i => i.Add(x => x.Title, "Publish"));

        Assert.Empty(cut.FindAll("h1, h2, h3, h4, h5, h6"));
    }

    // ---- Empty state ----

    [Fact]
    public void TwTimelineEmpty_IsShownWhileThereAreNoItems()
    {
        var cut = TestContext.Render<TwTimeline>(p => p.AddChildContent<TwTimelineEmpty>());

        var empty = cut.Find("ol > li");
        AssertHasClasses(empty, theme.Empty);
        Assert.Contains(Localizer[TwStrings.Timeline_Empty], empty.TextContent);
        Assert.Equal("No events yet", Localizer[TwStrings.Timeline_Empty]);
    }

    [Fact]
    public void TwTimelineEmpty_IsHiddenWhenThereAreItems()
    {
        var cut = TestContext.Render<TwTimeline>(p => p
            .AddChildContent<TwTimelineEmpty>(e => e.Add(x => x.Title, "Nothing yet"))
            .AddChildContent<TwTimelineItem>(i => i.Add(x => x.Title, "First")));

        Assert.Single(cut.FindAll("ol > li"));
        Assert.DoesNotContain("Nothing yet", cut.Markup);
    }

    [Fact]
    public void TwTimelineEmpty_ShowsAndHides_AsItemsAreAddedAndRemoved()
    {
        static RenderFragment Content(int count) => builder =>
        {
            for (var index = 0; index < count; index++)
            {
                builder.OpenComponent<TwTimelineItem>(0);
                builder.SetKey(index);
                builder.AddAttribute(1, nameof(TwTimelineItem.Title), $"Event {index + 1}");
                builder.CloseComponent();
            }

            builder.OpenComponent<TwTimelineEmpty>(2);
            builder.AddAttribute(3, nameof(TwTimelineEmpty.Title), "Nothing yet");
            builder.CloseComponent();
        };

        var cut = TestContext.Render<TwTimeline>(p => p.Add(x => x.ChildContent, Content(0)));
        Assert.Contains("Nothing yet", cut.Markup);

        cut.Render(p => p.Add(x => x.ChildContent, Content(2)));
        cut.WaitForAssertion(() => Assert.DoesNotContain("Nothing yet", cut.Markup));
        Assert.Equal(2, cut.FindAll("ol > li").Count);

        cut.Render(p => p.Add(x => x.ChildContent, Content(0)));
        cut.WaitForAssertion(() => Assert.Contains("Nothing yet", cut.Markup));
    }

    [Fact]
    public void TwTimelineEmpty_WithoutATimeline_IsShown()
    {
        var cut = TestContext.Render<TwTimelineEmpty>(p => p.Add(x => x.Description, "Add an event"));

        Assert.Contains("Add an event", cut.Find("li").TextContent);
    }
}
