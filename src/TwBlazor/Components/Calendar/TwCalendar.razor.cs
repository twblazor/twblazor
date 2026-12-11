// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Models;
using TwBlazor.Services;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// A Day/Week/Month schedule/agenda component. Composes <see cref="TwCalendarDayView{T}"/>,
/// <see cref="TwCalendarWeekView{T}"/>, and <see cref="TwCalendarMonthView{T}"/> for its three views,
/// and owns opening the built-in <see cref="TwCalendarEventDialog{T}"/> for creating/editing/viewing
/// events.
/// </summary>
/// <typeparam name="T">The type of <see cref="Schedule{T}.Value"/> for the events shown.</typeparam>
public partial class TwCalendar<T> : TwBlazorComponentBase, IDisposable
{
    [Inject] private ITwDialogService dialogService { get; set; } = null!;

    private TwCalendarTheme theme => options.Theme.Components.Require<TwCalendarTheme>();

    /// <summary>
    /// The date driving the main view: the day shown in Day view, or the week/month containing it in
    /// Week/Month view.
    /// </summary>
    [Parameter] public DateTime SelectedDate { get; set; } = DateTime.Today;

    /// <summary>
    /// The bound <see cref="SelectedDate"/> value; invoked whenever navigation (Previous/Today/Next,
    /// or a day click in Week/Month view) moves it.
    /// </summary>
    [Parameter] public EventCallback<DateTime> SelectedDateChanged { get; set; }

    /// <summary>
    /// The currently displayed view.
    /// </summary>
    [Parameter] public TwCalendarView View { get; set; } = TwCalendarView.Week;

    /// <summary>
    /// The views the user can switch between, shown as buttons in the header. <see langword="null"/> or
    /// empty (the default) enables all three. With one view enabled the switcher is hidden. If
    /// <see cref="View"/> isn't in the list, the calendar shows the first enabled view instead.
    /// </summary>
    [Parameter] public IReadOnlyCollection<TwCalendarView>? EnabledViews { get; set; }

    /// <summary>
    /// The bound <see cref="View"/> value; invoked whenever the view switcher, or a day click that
    /// drills into the Day view, changes it.
    /// </summary>
    [Parameter] public EventCallback<TwCalendarView> ViewChanged { get; set; }

    /// <summary>
    /// The schedule entries shown across all three views.
    /// </summary>
    [Parameter] public List<Schedule<T>> Schedules { get; set; } = [];

    /// <summary>
    /// The bound <see cref="Schedules"/> value; invoked whenever the built-in event dialog creates,
    /// edits, or deletes an entry.
    /// </summary>
    [Parameter] public EventCallback<List<Schedule<T>>> SchedulesChanged { get; set; }

    /// <summary>
    /// Invoked with the new entry after the built-in dialog creates one.
    /// </summary>
    [Parameter] public EventCallback<Schedule<T>> OnEventCreated { get; set; }

    /// <summary>
    /// Invoked with the updated entry after the built-in dialog saves edits to an existing one.
    /// </summary>
    [Parameter] public EventCallback<Schedule<T>> OnEventUpdated { get; set; }

    /// <summary>
    /// Invoked with the removed entry after the built-in dialog deletes it.
    /// </summary>
    [Parameter] public EventCallback<Schedule<T>> OnEventDeleted { get; set; }

    /// <summary>
    /// Global gate for editing: shows the header's "+" add button, opens the event dialog in edit
    /// mode (rather than read-only) for events that don't set their own <see cref="Schedule{T}.ReadOnly"/>,
    /// and lets events be dragged to reschedule them (see the Day/Week/Month view remarks on exactly
    /// what dragging does in each).
    /// </summary>
    [Parameter] public bool Editable { get; set; }

    /// <summary>
    /// The CSS <c>max-height</c> (e.g. <c>"40rem"</c>, <c>"600px"</c>) of the Day/Week views'
    /// scrollable time grid. Not used by the Month view, which never scrolls.
    /// </summary>
    [Parameter] public string MaxHeight { get; set; } = "40rem";

    /// <summary>
    /// The time of day the Day/Week views' time grid is scrolled to the first time it mounts (e.g.
    /// <c>TimeSpan.FromHours(8)</c> for 8am, the default). Only applied once per mount - navigating
    /// between dates while staying on the same view preserves whatever the user has since scrolled to,
    /// rather than resetting it on every date change. Not used by the Month view, which never scrolls.
    /// </summary>
    [Parameter] public TimeSpan ScrollToTime { get; set; } = TimeSpan.FromHours(8);

    /// <summary>
    /// When set, shows a search icon button in the header that invokes this callback. No search
    /// logic lives in <see cref="TwCalendar{T}"/> itself - the search UI (and navigating to a found
    /// event via <see cref="SelectedDate"/>/<see cref="View"/>) is left entirely to the caller, since
    /// what "search" means depends on the caller's own data and <typeparamref name="T"/>.
    /// </summary>
    [Parameter] public EventCallback OnSearch { get; set; }

    /// <summary>
    /// Optional custom rendering for an event's chip/block content across all three views; defaults
    /// to just <see cref="Schedule{T}.Name"/>.
    /// </summary>
    /// <remarks>
    /// The event keeps its accessible name ("name, start time", plus the end time in the Day and Week
    /// views), so the visible text must be part of it: show the name and the start time formatted with
    /// <see cref="TwDateTimeFormats.ShortTime"/>, separated by whitespace.
    /// </remarks>
    [Parameter] public RenderFragment<Schedule<T>>? EventContentTemplate { get; set; }

    /// <summary>
    /// The properties of <see cref="Schedule{T}.Value"/> the event dialog shows, as property name to
    /// label. Each one appears as a labeled value in the read-only dialog and as an editor in the
    /// create/edit dialog, matched to the property's type: text, number, switch (<see cref="bool"/>),
    /// date and time picker, or select (enum). Properties without a public setter, or of any other
    /// type, show as read-only text. Names that don't match a public property are ignored. An empty
    /// label falls back to the property name split into words. Entries render in dictionary order.
    /// </summary>
    /// <remarks>
    /// Resolved with reflection on <typeparamref name="T"/>. New events need a public parameterless
    /// constructor on <typeparamref name="T"/> so the dialog has something to edit. The dialog works
    /// on a shallow copy of <see cref="Schedule{T}.Value"/>, so cancelling never changes the original.
    /// </remarks>
    [Parameter] public IReadOnlyDictionary<string, string>? DialogProperties { get; set; }

    /// <summary>
    /// Optional extra fields rendered inside the built-in create/edit dialog, after Name/Start/End/Color
    /// and any <see cref="DialogProperties"/> - for data the dialog can't generate an editor for on its
    /// own. The template's <c>context</c> is the dialog's working <see cref="Schedule{T}"/> copy, whose
    /// <c>Value</c> is a shallow copy of the original, so mutating it in place is safe until Save.
    /// </summary>
    [Parameter] public RenderFragment<Schedule<T>>? EventDialogContent { get; set; }

    private string containerClasses => new ClassBuilder(theme.Container).AddClass(Class).Build();

    private string headerClasses => new ClassBuilder(theme.Header).Build();

    private string headerDateGroupClasses => new ClassBuilder(theme.HeaderDateGroup).Build();

    private string headerTitleRowClasses => new ClassBuilder(theme.HeaderTitleRow).Build();

    private string headerTitleClasses => new ClassBuilder(theme.HeaderTitle).Build();

    private string headerSubtitleClasses => new ClassBuilder(theme.HeaderSubtitle).Build();

    private string GetNavButtonClasses() => new ClassBuilder(theme.NavButton).Build();

    private string previousTooltip => localizer[currentView switch
    {
        TwCalendarView.Day => TwStrings.Calendar_PreviousDay,
        TwCalendarView.Month => TwStrings.Calendar_PreviousMonth,
        _ => TwStrings.Calendar_PreviousWeek
    }];

    private string nextTooltip => localizer[currentView switch
    {
        TwCalendarView.Day => TwStrings.Calendar_NextDay,
        TwCalendarView.Month => TwStrings.Calendar_NextMonth,
        _ => TwStrings.Calendar_NextWeek
    }];

    private string viewSwitcherClasses => new ClassBuilder(options.Theme.Display.Flex)
        .AddClass(options.Theme.Flexbox.Align.Center)
        .AddClass(options.Theme.Spacing.Gap.Get(1))
        .Build();

    private string GetViewButtonClasses(TwCalendarView view) => new ClassBuilder(theme.NavButton)
        .AddClass(theme.ViewButtonActive, currentView == view)
        .Build();

    private string headerControlsClasses => new ClassBuilder(options.Theme.Display.Flex)
        .AddClass(options.Theme.Flexbox.Align.Center)
        .AddClass(options.Theme.Flexbox.Wrap)
        .AddClass(options.Theme.Spacing.Gap.Get(2))
        .Build();

    private string headerLeadClasses => new ClassBuilder(options.Theme.Display.Flex)
        .AddClass(options.Theme.Flexbox.Align.Center)
        .AddClass(options.Theme.Flexbox.Wrap)
        .AddClass(options.Theme.Spacing.Gap.Get(4))
        .Build();

    /// <summary>
    /// The header's title, which names what the view is showing: the day for Day view
    /// (<c>Thu 03 December 2026</c>), the Monday-Sunday range for Week view
    /// (<c>30 Nov 2026 - 06 Dec 2026</c>) and the month for Month view (<c>December 2026</c>).
    /// </summary>
    private string headerTitle => currentView switch
    {
        TwCalendarView.Day => localizer.Formats.Format(SelectedDate, localizer.Formats.LongDate),
        TwCalendarView.Week => weekRangeLabel,
        _ => localizer.Formats.Format(SelectedDate, localizer.Formats.MonthYear)
    };

    /// <summary>
    /// The line under the title. Every view has one so the header keeps the same height and the Today
    /// button doesn't move when switching view: the week range for Day/Month view, and for Week view
    /// (whose title already is the range) the month or months the week falls in.
    /// </summary>
    private string headerSubtitle => currentView == TwCalendarView.Week ? monthRangeLabel : weekRangeLabel;

    /// <summary>
    /// The month(s) the displayed week falls in, for example "October 2026", "September - October 2026"
    /// or "December 2026 - January 2027".
    /// </summary>
    private string monthRangeLabel
    {
        get
        {
            var start = localizer.Formats.GetStartOfWeek(SelectedDate);
            var end = start.AddDays(6);

            if (start.Month == end.Month && start.Year == end.Year)
            {
                return localizer.Formats.Format(start, localizer.Formats.MonthYear);
            }

            return localizer[TwStrings.Common_Range, localizer.Formats.Format(start, start.Year == end.Year ? localizer.Formats.Month : localizer.Formats.MonthYear), localizer.Formats.Format(end, localizer.Formats.MonthYear)];
        }
    }

    /// <summary>
    /// The label for the header's week-number <see cref="TwChip"/> (e.g. "Week 3").
    /// </summary>
    private string weekChipLabel => localizer[TwStrings.Calendar_WeekNumber, localizer.Formats.GetWeekOfMonth(SelectedDate)];

    /// <summary>
    /// The Monday-Sunday date range containing <see cref="SelectedDate"/> (e.g.
    /// "14 Sep 2026 - 20 Sep 2026"): Week view's title, and the subtitle in Day/Month view, where
    /// <see cref="SelectedDate"/> still belongs to exactly one week so the range (and the week-number
    /// chip beside the title) stays meaningful.
    /// </summary>
    private string weekRangeLabel
    {
        get
        {
            var start = localizer.Formats.GetStartOfWeek(SelectedDate);
            var end = start.AddDays(6);
            return localizer[TwStrings.Common_Range, localizer.Formats.Format(start, localizer.Formats.MediumDate), localizer.Formats.Format(end, localizer.Formats.MediumDate)];
        }
    }

    private async Task SetSelectedDateAsync(DateTime date)
    {
        SelectedDate = date;
        if (SelectedDateChanged.HasDelegate)
        {
            await SelectedDateChanged.InvokeAsync(date);
        }
    }

    /// <summary>
    /// The enabled views in switcher order (Day, Week, Month), all of them when <see cref="EnabledViews"/>
    /// is unset or empty.
    /// </summary>
    private TwCalendarView[] GetEnabledViews() =>
        EnabledViews is { Count: > 0 } ? [.. TwCalendarTimings.allViews.Where(EnabledViews.Contains)] : TwCalendarTimings.allViews;

    /// <summary>
    /// The view actually shown: <see cref="View"/>, or the first enabled view when it isn't enabled.
    /// </summary>
    private TwCalendarView currentView
    {
        get
        {
            var enabledViews = GetEnabledViews();
            return enabledViews.Length == 0 || enabledViews.Contains(View) ? View : enabledViews[0];
        }
    }

    private bool IsViewEnabled(TwCalendarView view) => GetEnabledViews().Contains(view);

    private bool showViewSwitcher => GetEnabledViews().Length > 1;

    private async Task SetViewAsync(TwCalendarView view)
    {
        if (!IsViewEnabled(view))
        {
            return;
        }

        View = view;
        if (ViewChanged.HasDelegate)
        {
            await ViewChanged.InvokeAsync(view);
        }
    }

    private Task PreviousAsync() => SetSelectedDateAsync(currentView switch
    {
        TwCalendarView.Day => SelectedDate.AddDays(-1),
        TwCalendarView.Week => SelectedDate.AddDays(-7),
        TwCalendarView.Month => SelectedDate.AddMonths(-1),
        _ => SelectedDate
    });

    private Task NextAsync() => SetSelectedDateAsync(currentView switch
    {
        TwCalendarView.Day => SelectedDate.AddDays(1),
        TwCalendarView.Week => SelectedDate.AddDays(7),
        TwCalendarView.Month => SelectedDate.AddMonths(1),
        _ => SelectedDate
    });

    /// <summary>
    /// The day the Week/Month view is pulsing after "Today" was pressed, or <see langword="null"/>.
    /// </summary>
    private DateTime? highlightDate;

    private CancellationTokenSource? highlightCts;

    /// <summary>
    /// Moves to today and pulses today's column (Week view) or cell (Month view) for a couple of seconds
    /// so it's easy to spot, including when today was already on screen and nothing else moved.
    /// </summary>
    private async Task TodayAsync()
    {
        await SetSelectedDateAsync(DateTime.Today);

        if (highlightCts is not null)
        {
            await highlightCts.CancelAsync();
            highlightCts.Dispose();
        }

        highlightCts = new CancellationTokenSource();
        highlightDate = DateTime.Today;
        _ = ClearHighlightAsync(highlightCts.Token);
    }

    private async Task ClearHighlightAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(TwCalendarTimings.highlightDuration, token);
            highlightDate = null;
            await InvokeAsync(StateHasChanged);
        }
        catch (OperationCanceledException)
        {
            // A newer press of "Today" restarted the highlight, or the component was disposed.
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the highlight timer's <see cref="CancellationTokenSource"/>.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            highlightCts?.Cancel();
            highlightCts?.Dispose();
        }
    }

    private Task OnSearchClickedAsync() => OnSearch.HasDelegate ? OnSearch.InvokeAsync() : Task.CompletedTask;

    /// <summary>
    /// Switches to the Day view for the given date - wired up to Week view's day headers and Month
    /// view's day numbers/"+N more" overflow labels.
    /// </summary>
    private async Task SwitchToDayAsync(DateTime day)
    {
        var viewBefore = currentView;
        await SetSelectedDateAsync(day);
        await SetViewAsync(TwCalendarView.Day); // no-op when the Day view isn't enabled

        // Switching view removes the button that was pressed (a day in the month grid, a "+N more" link, a
        // weekday header). Focus goes to the calendar's title, which now names the day that was opened, so
        // the keyboard carries on from inside the calendar and not from the top of the page.
        focusTitleAfterRender = currentView != viewBefore;
    }

    private string titleId => $"{Id}-title";

    private bool focusTitleAfterRender;

    [Inject] private IJSRuntime jsRuntime { get; set; } = null!;

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (!focusTitleAfterRender)
        {
            return;
        }

        focusTitleAfterRender = false;

        try
        {
            await jsRuntime.InvokeVoidAsync("twFocus.focusById", titleId);
        }
        catch (JSDisconnectedException)
        {
            // The circuit disconnected before the script could run; there is no focus left to move.
        }
    }

    private Task StartCreateEventAsync(DateTime start)
    {
        if (!Editable)
        {
            return Task.CompletedTask;
        }

        var workingEvent = new Schedule<T>
        {
            Name = string.Empty,
            Value = CreateValue(),
            DateTimeStart = start,
            DateTimeEnd = start.AddMinutes(30)
        };

        return OpenEventDialogAsync(workingEvent, workingEvent, isNew: true);
    }

    private Task OnEventClickedAsync(Schedule<T> evt) => OpenEventDialogAsync(evt, CloneEvent(evt), isNew: false);

    /// <summary>
    /// A blank <typeparamref name="T"/> for a new event, only when <see cref="DialogProperties"/> asks
    /// for fields to edit and <typeparamref name="T"/> has a public parameterless constructor.
    /// </summary>
    private T? CreateValue() =>
        DialogProperties is { Count: > 0 } && typeof(T) != typeof(string) && (typeof(T).IsValueType || typeof(T).GetConstructor(Type.EmptyTypes) is not null)
            ? Activator.CreateInstance<T>()
            : default;

    /// <summary>
    /// A shallow copy of <paramref name="value"/> for the dialog to edit, so Cancel leaves the real
    /// entry untouched. Value types and strings are already copies.
    /// </summary>
    private static T? CloneValue(T? value)
    {
        if (value is null || typeof(T).IsValueType || value is string)
        {
            return value;
        }

        // MemberwiseClone is the only way to shallow-copy an arbitrary T without requiring ICloneable.
#pragma warning disable S3011
        var memberwiseClone = typeof(object).GetMethod("MemberwiseClone", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
#pragma warning restore S3011
        return (T?)memberwiseClone?.Invoke(value, null) ?? value;
    }

    private static Schedule<T> CloneEvent(Schedule<T> source) => new()
    {
        Name = source.Name,
        Value = CloneValue(source.Value),
        DateTimeStart = source.DateTimeStart,
        DateTimeEnd = source.DateTimeEnd,
        ReadOnly = source.ReadOnly,
        Color = source.Color
    };

    /// <summary>
    /// Opens the built-in event dialog and applies whatever the user did (save, delete, or cancel).
    /// </summary>
    /// <param name="original">The real entry in <see cref="Schedules"/> being edited, or the same
    /// instance as <paramref name="workingEvent"/> when creating a new one (there's nothing in
    /// <see cref="Schedules"/> yet to distinguish it from).</param>
    /// <param name="workingEvent">The dialog's working copy - see <see cref="CloneEvent"/>.</param>
    /// <param name="isNew">Whether this is a brand-new event rather than an edit of an existing one.</param>
    private async Task OpenEventDialogAsync(Schedule<T> original, Schedule<T> workingEvent, bool isNew)
    {
        var readOnly = !isNew && (original.ReadOnly || !Editable);
        string title;
        if (isNew)
        {
            title = localizer[TwStrings.Calendar_NewEvent];
        }
        else if (readOnly)
        {
            title = workingEvent.Name ?? localizer[TwStrings.Calendar_Event];
        }
        else
        {
            title = localizer[TwStrings.Calendar_EditEvent];
        }

        var parameters = new TwDialogParameters
        {
            ["WorkingEvent"] = workingEvent,
            ["IsNew"] = isNew,
            ["ReadOnly"] = readOnly,
            ["Fields"] = TwCalendarDialogField.Resolve(typeof(T), DialogProperties),
            ["ContentTemplate"] = EventDialogContent
        };

        var options = new TwDialogOptions { MaxWidth = DialogMaxWidth.Medium, FullWidth = true };

        var reference = await dialogService.ShowAsync<TwCalendarEventDialog<T>>(title, parameters, options);
        var result = await reference.GetReturnValueAsync<TwCalendarEventDialogResult<T>>();

        if (result is null)
        {
            return;
        }

        if (result.Action == TwCalendarEventDialogAction.Delete)
        {
            await RemoveEventAsync(original);
        }
        else if (isNew)
        {
            await AddEventAsync(result.Event);
        }
        else
        {
            await ReplaceEventAsync(original, result.Event);
        }
    }

    private async Task AddEventAsync(Schedule<T> evt)
    {
        Schedules.Add(evt);
        await RaiseSchedulesChangedAsync();

        if (OnEventCreated.HasDelegate)
        {
            await OnEventCreated.InvokeAsync(evt);
        }
    }

    private async Task ReplaceEventAsync(Schedule<T> original, Schedule<T> updated)
    {
        var index = Schedules.IndexOf(original);
        if (index >= 0)
        {
            Schedules[index] = updated;
        }

        await RaiseSchedulesChangedAsync();

        if (OnEventUpdated.HasDelegate)
        {
            await OnEventUpdated.InvokeAsync(updated);
        }
    }

    private async Task RemoveEventAsync(Schedule<T> evt)
    {
        Schedules.Remove(evt);
        await RaiseSchedulesChangedAsync();

        if (OnEventDeleted.HasDelegate)
        {
            await OnEventDeleted.InvokeAsync(evt);
        }
    }

    private Task RaiseSchedulesChangedAsync() =>
        SchedulesChanged.HasDelegate ? SchedulesChanged.InvokeAsync(Schedules) : Task.CompletedTask;

    /// <summary>
    /// The event currently being dragged (native HTML5 drag-and-drop), captured from whichever view's
    /// event chip raised <c>OnEventDragStart</c> - see the Day/Week/Month view components' own
    /// <c>OnEventDragStart</c> parameters. Tracked here (rather than in each view) because a drag can
    /// cross from one <see cref="TwCalendarDayColumn{T}"/> into a sibling one in Week view.
    /// </summary>
    private Schedule<T>? draggedEvent;

    /// <summary>
    /// Whether the drag has been live long enough for the views to switch into drag mode (chips stop
    /// intercepting pointer events so slots underneath can receive the drop, and the landing
    /// placeholder is drawn).
    /// </summary>
    private bool isDragActive;

    /// <summary>
    /// Where the dragged event would land if released now: the hovered slot's start in Day/Week view,
    /// or the hovered day in Month view. <see langword="null"/> until the pointer enters a drop target.
    /// </summary>
    private DateTime? dropPreview;

    private Schedule<T>? activeDraggedEvent => isDragActive ? draggedEvent : null;

    /// <summary>
    /// Records the dragged event, then flips into drag mode after a short delay. Re-rendering the
    /// chips synchronously inside <c>dragstart</c> makes Chrome cancel the drag, so the visual change
    /// is deferred until the browser has committed to it.
    /// </summary>
    private async Task OnEventDragStartAsync(Schedule<T> evt)
    {
        draggedEvent = evt;
        dropPreview = null;

        await Task.Delay(TwCalendarTimings.dragActivationDelay, CancellationToken.None);

        if (draggedEvent == evt)
        {
            isDragActive = true;
        }
    }

    private void OnEventDragOver(DateTime target)
    {
        if (draggedEvent is not null)
        {
            dropPreview = target;
        }
    }

    private void OnEventDragEnd() => ClearDragState();

    private void ClearDragState()
    {
        draggedEvent = null;
        isDragActive = false;
        dropPreview = null;
    }

    /// <summary>
    /// Applies a completed drag: Day/Week views report <paramref name="dropTarget"/> as the exact new
    /// start (day and time, snapped to a 30-minute slot); the Month view reports just a date (its
    /// cells have no time-of-day of their own), so here that's interpreted as "keep the event's
    /// existing time-of-day, move it to this date" - matching the Month view's own drag semantics.
    /// Either way, the event's original duration is preserved.
    /// </summary>
    private async Task OnEventDropAsync(DateTime dropTarget)
    {
        var evt = draggedEvent;
        ClearDragState();

        if (evt is null || !Editable || evt.ReadOnly)
        {
            return;
        }

        var newStart = currentView == TwCalendarView.Month || TwCalendarSpans.IsBanner(evt)
            ? dropTarget.Date + evt.DateTimeStart.TimeOfDay
            : dropTarget;

        var delta = newStart - evt.DateTimeStart.DateTime;
        if (delta == TimeSpan.Zero)
        {
            return;
        }

        var updated = CloneEvent(evt);
        updated.DateTimeStart = evt.DateTimeStart + delta;
        updated.DateTimeEnd = evt.DateTimeEnd + delta;

        await ReplaceEventAsync(evt, updated);
    }
}

/// <summary>
/// The three views <see cref="TwCalendar{T}"/> can display.
/// </summary>
public enum TwCalendarView
{
    /// <summary>
    /// A single day's 24-hour time-slot grid.
    /// </summary>
    Day,

    /// <summary>
    /// A Monday-Sunday week of time-slot grids side by side.
    /// </summary>
    Week,

    /// <summary>
    /// A full month grid (5 or 6 weeks, whichever the month spans).
    /// </summary>
    Month
}

/// <summary>
/// A single entry rendered by <see cref="TwCalendar{T}"/>.
/// </summary>
/// <typeparam name="T">The type of <see cref="Value"/> associated with the entry.</typeparam>
public class Schedule<T>
{
    /// <summary>
    /// The display name of the entry.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The value associated with the entry.
    /// </summary>
    public T? Value { get; set; }

    /// <summary>
    /// The start date and time of the entry.
    /// </summary>
    public DateTimeOffset DateTimeStart { get; set; }

    /// <summary>
    /// The end date and time of the entry.
    /// </summary>
    public DateTimeOffset DateTimeEnd { get; set; }

    /// <summary>
    /// When <see langword="true"/>, this entry always opens read-only in the event dialog, even when
    /// <see cref="TwCalendar{T}.Editable"/> is <see langword="true"/> globally.
    /// </summary>
    public bool ReadOnly { get; set; }

    /// <summary>
    /// The hex color (e.g. <c>"#7C3AED"</c>) used for this entry's chip background across all three
    /// views, edited via a <see cref="TwColorPicker"/> in the built-in event dialog. <see langword="null"/>
    /// (the default) falls back to <see cref="TwBlazor.Configuration.Components.TwCalendarTheme.EventChip"/>'s
    /// own background.
    /// </summary>
    public string? Color { get; set; }
}
