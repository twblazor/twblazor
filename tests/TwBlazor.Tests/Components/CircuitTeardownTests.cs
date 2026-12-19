using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using TwBlazor.Components;
using TwBlazor.Components.DatePicker;
using TwBlazor.Models;
using TwBlazor.Services;

namespace TwBlazor.Tests.Components;

/// <summary>
/// Blazor Server cancels pending JS calls when a circuit is torn down. Disposal must absorb that cancellation, or it is
/// logged as an unhandled exception in the circuit.
/// </summary>
public class CircuitTeardownTests : TwBlazorTestBase
{
    private static readonly DateTime _day = new(2026, 3, 16);

    /// <summary>
    /// Disposes a component while <paramref name="cleanupCalls"/> are cancelled, and checks that each was still attempted.
    /// </summary>
    /// <param name="component">The rendered component.</param>
    /// <param name="cleanupCalls">The JS functions the component calls as it is disposed.</param>
    private async Task AssertDisposalAbsorbsCancellationAsync(IAsyncDisposable component, params string[] cleanupCalls)
    {
        var handlers = cleanupCalls
            .Select(call => TestContext.JSInterop.SetupVoid(call, _ => true).SetException(new TaskCanceledException()))
            .ToList();

        var thrown = await Record.ExceptionAsync(async () => await component.DisposeAsync());

        Assert.Null(thrown);
        Assert.All(handlers, handler => Assert.NotEmpty(handler.Invocations));
    }

    [Fact]
    public Task TwAutocomplete_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(TestContext.Render<TwAutocomplete<string>>().Instance, "twAutocomplete.detach");

    [Fact]
    public Task TwCalendarDayColumn_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwCalendarDayColumn<string>>(p => p.Add(x => x.Date, _day)).Instance,
            "twTabs.unregisterKeydownGuard");

    [Fact]
    public Task TwCalendarMonthView_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwCalendarMonthView<string>>(p => p.Add(x => x.Date, _day)).Instance,
            "twTabs.unregisterKeydownGuard");

    [Fact]
    public Task TwCarousel_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwCarousel>(p => p
                .AddChildContent<TwCarouselItem>()
                .AddChildContent<TwCarouselItem>()).Instance,
            "twCarousel.detach");

    [Fact]
    public Task TwColumnChart_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwColumnChart>(p => p
                .Add(x => x.Categories, ["North", "South"])
                .Add(x => x.Series, [new ChartSeries("2026", [10, 20])])).Instance,
            "twTabs.unregisterKeydownGuard");

    [Fact]
    public Task TwContextMenu_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(TestContext.Render<TwContextMenu>().Instance, "twContextMenu.detach");

    [Fact]
    public Task TwDataTable_AbsorbsCancellation_WithAFilterOpen()
    {
        var cut = RenderDataTable();
        cut.Find("#words-col-word-filter").Click();

        return AssertDisposalAbsorbsCancellationAsync(cut.Instance, "twDataTable.closeFilter");
    }

    [Fact]
    public Task TwDataTable_AbsorbsCancellation_WhileEditingARow()
    {
        var cut = RenderDataTable();
        cut.Find("#words-edit-row-0").Click();

        return AssertDisposalAbsorbsCancellationAsync(cut.Instance, "twDialog.unregisterEscape");
    }

    private IRenderedComponent<TwDataTable<string>> RenderDataTable() =>
        TestContext.Render<TwDataTable<string>>(p => p
            .Add(x => x.Id, "words")
            .Add(x => x.Items, ["Kettle"])
            .Add(x => x.Editable, true)
            .Add(x => x.Columns,
            [
                new() { Name = "word", Title = "Word", PropertySelector = w => w, Filterable = true, Editable = true, ValueSetter = (_, _) => { } }
            ]));

    [Fact]
    public Task TwDatePickerDayView_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwDatePickerDayView>(p => p.Add(x => x.Value, _day)).Instance,
            "twTabs.unregisterKeydownGuard");

    [Fact]
    public Task TwDialog_AbsorbsCancellation()
    {
        var reference = TestContext.Services.GetRequiredService<ITwDialogService>().CreateReference();
        reference.InjectOptions(new TwDialogOptions());
        reference.InjectTitle("Title");

        return AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwDialog>(p => p.Add(x => x.Reference, reference)).Instance,
            "twDialog.unregisterEscape", "twDialog.releaseFocusTrap");
    }

    [Fact]
    public Task TwDrawer_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwDrawer>(p => p.Add(x => x.Title, "Edit").Add(x => x.Open, true)).Instance,
            "twDrawer.close");

    [Fact]
    public Task TwGanttChart_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwGanttChart>(p => p
                .Add(x => x.Tasks, [new ChartTask("Design", _day, _day.AddDays(4))])
                .Add(x => x.AllowDrag, true)).Instance,
            "twGanttChart.detach", "twTabs.unregisterKeydownGuard");

    [Fact]
    public Task TwMaskedInput_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwMaskedInput>(p => p.Add(x => x.Mask, "00-00")).Instance,
            "twMaskedInput.detach");

    [Fact]
    public Task TwMenu_AbsorbsCancellation()
    {
        var cut = TestContext.Render<TwMenu>(p => p.Add(x => x.Id, "actions").Add(x => x.Label, "Actions").AddChildContent<TwMenuItem>());
        cut.Find("#actions-trigger").Click();

        return AssertDisposalAbsorbsCancellationAsync(cut.Instance, "twMenu.close", "twPicker.unregisterOutsideClick");
    }

    [Fact]
    public Task TwNumeric_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(TestContext.Render<TwNumeric<int>>().Instance, "twNumeric.detach");

    [Fact]
    public Task TwOnThisPage_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwOnThisPage>(p => p.Add(x => x.Items, [new OnThisPageItem("basic", "Basic")])).Instance,
            "twOnThisPage.dispose");

    [Fact]
    public Task TwOtp_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(TestContext.Render<TwOtp>().Instance, "twOtp.detach");

    [Fact]
    public Task TwPopover_AbsorbsCancellation()
    {
        var cut = TestContext.Render<TwPopover>(p => p.Add(x => x.Label, "Share").AddChildContent("Content"));
        cut.Find("button").Click();

        return AssertDisposalAbsorbsCancellationAsync(cut.Instance, "twPopover.close");
    }

    [Fact]
    public Task TwSkeleton_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwSkeleton>(p => p.Add(x => x.Loading, true).AddChildContent("Content")).Instance,
            "twSkeleton.unobserve");

    [Fact]
    public Task TwSpreadsheet_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwSpreadsheet>(p => p.Add(x => x.Rows, 3).Add(x => x.Columns, 3).Add(x => x.FullScreen, true)).Instance,
            "twSpreadsheet.setFullScreen", "twSpreadsheet.detach");

    [Fact]
    public Task TwTable_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwTable>(p => p
                .Add(x => x.ResizableColumns, true)
                .Add<TwTableColumn>(x => x.ColumnGroup, column => column.Add(x => x.Label, "Name"))).Instance,
            "twTable.detachResize");

    [Fact]
    public Task TwTabContainer_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwTabContainer>(p => p.Add(x => x.Scrollable, true).AddChildContent<TwTab>(tab => tab.Add(x => x.Label, "One"))).Instance,
            "twTabs.unregisterKeydownGuard", "twTabs.unregisterScroll");

    [Fact]
    public Task TwTagInput_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwTagInput>().Instance,
            "twTagInput.detach", "twAutocomplete.detach");

    [Fact]
    public Task TwTextEditor_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwTextEditor>(p => p.Add(x => x.Label, "Body")).Instance,
            "twTextEditor.detach");

    [Fact]
    public Task TwToggleGroup_AbsorbsCancellation() =>
        AssertDisposalAbsorbsCancellationAsync(
            TestContext.Render<TwToggleGroup<string>>(p => p
                .AddChildContent<TwToggleGroupItem<string>>(item => item.Add(x => x.Value, "a").Add(x => x.Label, "A"))).Instance,
            "twTabs.unregisterKeydownGuard");
}
