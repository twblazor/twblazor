using Bunit;
using Microsoft.AspNetCore.Components;
using TwBlazor.Components;
using TwBlazor.Components.Internal;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Models;

namespace TwBlazor.Tests.Components.Filter;

public class TwFilterEditorTests : TwBlazorTestBase
{
    private IRenderedComponent<TwFilterEditor> Render(ColumnFilter filter, Action<ComponentParameterCollectionBuilder<TwFilterEditor>>? configure = null) =>
        TestContext.Render<TwFilterEditor>(p =>
        {
            p.Add(x => x.Id, "f");
            p.Add(x => x.Filter, filter);
            configure?.Invoke(p);
        });

    private static List<string> Options(IRenderedComponent<TwFilterEditor> cut, string id)
    {
        cut.Find($"#{id}").Click();
        return [.. cut.FindAll("[role='option']").Select(o => o.TextContent.Trim())];
    }

    [Fact]
    public void Renders_TwoConditions_AndTheLogicButtons()
    {
        var filter = new ColumnFilter { First = new() { Operator = FilterOperator.Contains } };
        var cut = Render(filter);

        Assert.NotNull(filter.Second);
        Assert.NotEmpty(cut.FindAll("#f-first-operator"));
        Assert.NotEmpty(cut.FindAll("#f-first-value"));
        Assert.NotEmpty(cut.FindAll("#f-second-operator"));
        var logic = cut.Find("#f-logic");
        Assert.Equal("radiogroup", logic.GetAttribute("role"));
        Assert.Equal(Localizer[TwStrings.DataTable_FilterLogic], logic.GetAttribute("aria-label"));
        Assert.Equal("radio", cut.Find("#f-and").GetAttribute("role"));
        Assert.Equal("true", cut.Find("#f-and").GetAttribute("aria-checked"));
        Assert.Equal("false", cut.Find("#f-or").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Logic_RaisesTheChosenOption_OffTheTrack_SoItStandsOutInLightMode()
    {
        var cut = Render(new ColumnFilter());
        var toggleTheme = Theme.Components.Require<TwToggleTheme>();

        foreach (var token in toggleTheme.GroupPressed.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Contains(token, cut.Find("#f-and").ClassList);
        }

        Assert.DoesNotContain(toggleTheme.Colors.Primary.Split(' ')[0], cut.Find("#f-and").ClassList);
    }

    [Fact]
    public void DateValues_UseADatePicker_ThatStartsEmpty_AndKeepsDatesInvariant()
    {
        var filter = new ColumnFilter { First = new() { Operator = FilterOperator.IsGreaterThan } };
        var cut = Render(filter, p => p.Add(x => x.Type, FilterType.Date));
        var input = cut.Find("#f-first-value");

        Assert.Equal(string.Empty, input.GetAttribute("value") ?? string.Empty);

        input.Change("02/01/2026");
        Assert.Equal("2026-01-02", filter.First.Value);
        Assert.Equal("02/01/2026", cut.Find("#f-first-value").GetAttribute("value"));

        cut.Find("#f-first-value").Change(string.Empty);
        Assert.Null(filter.First.Value);
        Assert.Equal(string.Empty, cut.Find("#f-first-value").GetAttribute("value") ?? string.Empty);
    }

    [Fact]
    public void DateValues_ShowASavedDate()
    {
        var cut = Render(new ColumnFilter { First = new() { Operator = FilterOperator.IsEqualTo, Value = "2026-03-15" } }, p => p.Add(x => x.Type, FilterType.Date));

        Assert.Equal("15/03/2026", cut.Find("#f-first-value").GetAttribute("value"));
    }

    [Fact]
    public void EachCondition_IsAGroup_NamedByItsVisibleHeading()
    {
        var cut = Render(new ColumnFilter());

        var first = cut.Find("[aria-labelledby='f-first-label']");
        Assert.Equal("group", first.GetAttribute("role"));
        Assert.Equal(Localizer[TwStrings.DataTable_FirstCondition], cut.Find("#f-first-label").TextContent.Trim());
        Assert.Equal(Localizer[TwStrings.DataTable_SecondCondition], cut.Find("#f-second-label").TextContent.Trim());
        Assert.NotNull(first.QuerySelector("#f-first-operator"));
        Assert.NotNull(first.QuerySelector("#f-first-value"));
    }

    [Fact]
    public void FieldLabels_AreReadByScreenReaders_AndShownOnlyWhenAskedFor()
    {
        var hidden = Render(new ColumnFilter());
        var label = hidden.Find("label[for='f-first-value']");
        Assert.Equal(Localizer[TwStrings.Filter_Value], label.TextContent.Trim());
        Assert.Contains(Theme.Display.ScreenReaderOnly, label.ClassList);
        Assert.Equal(Localizer[TwStrings.Filter_ValuePlaceholder], hidden.Find("#f-first-value").GetAttribute("placeholder"));

        var shown = Render(new ColumnFilter(), p => p.Add(x => x.ShowFieldLabels, true));
        Assert.DoesNotContain(Theme.Display.ScreenReaderOnly, shown.Find("label[for='f-first-value']").ClassList);
    }

    [Fact]
    public void ShowSecondCondition_Off_ShowsOneCondition_AndAddsNoSecond()
    {
        var filter = new ColumnFilter();
        var cut = Render(filter, p => p.Add(x => x.ShowSecondCondition, false));

        Assert.Null(filter.Second);
        Assert.Empty(cut.FindAll("#f-logic"));
        Assert.Empty(cut.FindAll("#f-second-operator"));
        Assert.NotEmpty(cut.FindAll("#f-first-operator"));
    }

    [Fact]
    public void Labels_AndTheirTexts_CanBeChosen()
    {
        var cut = Render(new ColumnFilter(), p => p
            .Add(x => x.FirstConditionLabel, "Show rows where")
            .Add(x => x.SecondConditionLabel, "Also")
            .Add(x => x.LogicLabel, "Join with")
            .Add(x => x.ValuePlaceholder, "Type here")
            .Add(x => x.OperatorText, op => op == FilterOperator.Contains ? "has" : null));

        Assert.Equal("Show rows where", cut.Find("#f-first-label").TextContent.Trim());
        Assert.Equal("Also", cut.Find("#f-second-label").TextContent.Trim());
        Assert.Equal("Join with", cut.Find("#f-logic").GetAttribute("aria-label"));
        Assert.Equal("Type here", cut.Find("#f-first-value").GetAttribute("placeholder"));
        var operators = Options(cut, "f-first-operator");
        Assert.Contains("has", operators);
        Assert.Contains(Localizer["DataTable_OperatorStartsWith"], operators);
    }

    [Fact]
    public void ValueTemplate_ReplacesTheValueField_AndCanChangeTheValue()
    {
        var filter = new ColumnFilter();
        FilterValueContext? seen = null;
        var cut = Render(filter, p => p
            .Add(x => x.Type, FilterType.Number)
            .Add(x => x.ValueTemplate, context => builder =>
            {
                seen = context;
                builder.OpenElement(0, "input");
                builder.AddAttribute(1, "id", context.Id);
                builder.AddAttribute(2, "aria-label", context.Label);
                builder.AddAttribute(3, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, e => context.ValueChanged.InvokeAsync((string?)e.Value)));
                builder.CloseElement();
            }));

        Assert.NotNull(seen);
        Assert.Null(seen!.Field);
        Assert.Equal(FilterType.Number, seen.Type);
        Assert.Equal(Localizer[TwStrings.Filter_Value], cut.Find("#f-first-value").GetAttribute("aria-label"));

        cut.Find("#f-first-value").Input("42");
        Assert.Equal("42", filter.First.Value);
    }

    [Fact]
    public void ValueTemplate_IsNotShown_ForAComparisonThatNeedsNoValue()
    {
        var cut = Render(new ColumnFilter { First = new() { Operator = FilterOperator.IsEmpty } }, p => p
            .Add(x => x.ValueTemplate, context => builder => builder.AddContent(0, "custom")));

        Assert.Empty(cut.FindAll("#f-first-value"));
    }

    [Fact]
    public void Disabled_DisablesEveryField()
    {
        var cut = Render(new ColumnFilter(), p => p.Add(x => x.Disabled, true));

        Assert.True(cut.Find("#f-first-value").HasAttribute("disabled"));
        Assert.True(cut.Find("#f-and").HasAttribute("disabled"));
    }

    [Fact]
    public void Root_IsAGroup_OnlyWhenItHasAName()
    {
        Assert.Null(Render(new ColumnFilter()).Find("#f").GetAttribute("role"));

        var named = Render(new ColumnFilter(), p => p.Add(x => x.AriaLabel, "Price filter"));
        Assert.Equal("group", named.Find("#f").GetAttribute("role"));
        Assert.Equal("Price filter", named.Find("#f").GetAttribute("aria-label"));
    }

    [Fact]
    public void Theme_StylesTheParts_AndClassIsAdded()
    {
        var theme = Theme.Components.Require<TwBlazor.Configuration.Components.TwFilterEditorTheme>();
        var cut = Render(new ColumnFilter(), p => p.Add(x => x.Class, "my-editor"));

        var root = cut.Find("#f");
        Assert.Contains("my-editor", root.ClassList);
        Assert.Contains("@container", root.ClassList);
        Assert.Equal(theme.ConditionLabel, cut.Find("#f-first-label").GetAttribute("class"));
        Assert.NotNull(cut.Find("#f-logic").ParentElement);
        Assert.Equal(theme.Logic, cut.Find("#f-logic").ParentElement!.GetAttribute("class"));
    }

    [Fact]
    public void Root_RendersTheStyleAndExtraAttributes()
    {
        var cut = Render(new ColumnFilter(), p => p
            .Add(x => x.Style, "color: red;")
            .Add(x => x.Attributes, new Dictionary<string, object> { ["data-testid"] = "editor" }));

        var root = cut.Find("#f");
        Assert.Equal("color: red;", root.GetAttribute("style"));
        Assert.Equal("editor", root.GetAttribute("data-testid"));
    }

    [Fact]
    public void Editing_ChangesTheFilter_AndReportsIt()
    {
        var changes = 0;
        var filter = new ColumnFilter();
        var cut = Render(filter, p => p.Add(x => x.OnChange, () => changes++));

        cut.Find("#f-first-value").Input("tea");
        cut.Find("#f-or").Click();
        Options(cut, "f-second-operator");
        cut.FindAll("[role='option']").Single(o => o.TextContent.Trim() == Localizer["DataTable_OperatorIsEmpty"]).Click();

        Assert.Equal("tea", filter.First.Value);
        Assert.Equal(FilterLogic.Or, filter.Logic);
        Assert.Equal(FilterOperator.IsEmpty, filter.Second!.Operator);
        Assert.Empty(cut.FindAll("#f-second-value"));
        Assert.Equal(3, changes);
    }

    [Fact]
    public void Type_PicksTheComparisonsAndTheField()
    {
        var number = Render(new ColumnFilter { First = new() { Operator = FilterOperator.IsGreaterThan } }, p => p.Add(x => x.Type, FilterType.Number));
        Assert.Contains(Localizer["DataTable_OperatorIsGreaterThan"], Options(number, "f-first-operator"));
        Assert.NotEmpty(number.FindAll("#f-first-value"));

        var date = Render(new ColumnFilter { First = new() { Operator = FilterOperator.IsEqualTo } }, p => p.Add(x => x.Type, FilterType.Date));
        Assert.NotNull(date.FindComponents<TwDatePicker>().SingleOrDefault(d => d.Instance.Id == "f-first-value"));

        var yesNo = Render(new ColumnFilter { First = new() { Operator = FilterOperator.IsEqualTo } }, p => p.Add(x => x.Type, FilterType.Boolean));
        Assert.Equal([Localizer[TwStrings.DataTable_Yes], Localizer[TwStrings.DataTable_No]], Options(yesNo, "f-first-value").Where(o => o.Length > 0 && o != Localizer[TwStrings.Select_Placeholder]));
    }

    [Fact]
    public void Operators_AndChoices_CanBeChosen()
    {
        var filter = new ColumnFilter { First = new() { Operator = FilterOperator.IsEqualTo } };
        var cut = Render(filter, p => p
            .Add(x => x.Type, FilterType.Enum)
            .Add(x => x.Operators, [FilterOperator.IsEqualTo])
            .Add(x => x.Choices, [new KeyValuePair<string, string>("a", "Apple"), new KeyValuePair<string, string>("b", "Banana")]));

        Assert.Equal([Localizer["DataTable_OperatorIsEqualTo"]], Options(cut, "f-first-operator"));
        var choices = Options(cut, "f-first-value");
        Assert.Contains("Apple", choices);
        cut.FindAll("[role='option']").Single(o => o.TextContent.Trim() == "Banana").Click();
        Assert.Equal("b", filter.First.Value);
    }

    [Fact]
    public void FieldIdPrefix_NamesTheFields()
    {
        var cut = Render(new ColumnFilter(), p => p.Add(x => x.FieldIdPrefix, "panel"));

        Assert.NotEmpty(cut.FindAll("#panel-first-operator"));
        Assert.NotEmpty(cut.FindAll("#panel-and"));
        Assert.NotEmpty(cut.FindAll("#panel-logic"));
        Assert.Equal("f", cut.Find("div").GetAttribute("id"));
    }

    [Theory]
    [InlineData("Apple pie", FilterOperator.Contains, "pie", FilterType.Text, true)]
    [InlineData("Apple pie", FilterOperator.DoesNotContain, "pie", FilterType.Text, false)]
    [InlineData("Apple pie", FilterOperator.StartsWith, "app", FilterType.Text, true)]
    [InlineData("Apple pie", FilterOperator.EndsWith, "PIE", FilterType.Text, true)]
    [InlineData(12.5, FilterOperator.IsGreaterThan, "10", FilterType.Number, true)]
    [InlineData(12.5, FilterOperator.IsLessThanOrEqualTo, "10", FilterType.Number, false)]
    [InlineData(null, FilterOperator.IsNotEqualTo, "10", FilterType.Number, true)]
    [InlineData(true, FilterOperator.IsEqualTo, "true", FilterType.Boolean, true)]
    [InlineData("x", FilterOperator.IsEqualTo, "not a number", FilterType.Number, true)]
    [InlineData("", FilterOperator.IsEmpty, null, FilterType.Text, true)]
    [InlineData("a", FilterOperator.IsNotEmpty, null, FilterType.Auto, true)]
    public void Matches_FollowsTheConditions(object? value, FilterOperator op, string? target, FilterType type, bool expected)
    {
        var filter = new ColumnFilter { First = new() { Operator = op, Value = target } };

        Assert.Equal(expected, filter.Matches(value, type));
    }

    [Fact]
    public void Matches_CombinesTwoConditions_AndAnEmptyFilterPassesEverything()
    {
        var both = new ColumnFilter
        {
            First = new() { Operator = FilterOperator.IsGreaterThan, Value = "10" },
            Second = new() { Operator = FilterOperator.IsLessThan, Value = "20" },
        };

        Assert.True(both.Matches(15, FilterType.Number));
        Assert.False(both.Matches(25, FilterType.Number));

        both.Logic = FilterLogic.Or;
        Assert.True(both.Matches(25, FilterType.Number));

        Assert.True(new ColumnFilter().Matches("anything"));
        Assert.True(new ColumnFilter { Second = new() { Operator = FilterOperator.Contains, Value = "a" } }.Matches("cat"));
        Assert.True(new ColumnFilter { First = new() { Operator = FilterOperator.IsEqualTo, Value = "2026-01-02" } }.Matches(new DateOnly(2026, 1, 2), FilterType.Date));
    }

    [Fact]
    public void ConditionHeadings_AreSentenceCase_UnlessTheThemeOrParameterAsksForUppercase()
    {
        var editorTheme = Theme.Components.Require<TwFilterEditorTheme>();
        string Heading(IRenderedComponent<TwFilterEditor> cut) => cut.Find("[id$='-first-label']").ClassName!;

        Assert.DoesNotContain("uppercase", Heading(Render(new ColumnFilter())));
        Assert.Contains(editorTheme.Uppercase, Heading(Render(new ColumnFilter(), p => p.Add(x => x.UppercaseLabels, true))));

        editorTheme.LabelUppercase = true;
        Assert.Contains(editorTheme.Uppercase, Heading(Render(new ColumnFilter())));
        Assert.DoesNotContain("uppercase", Heading(Render(new ColumnFilter(), p => p.Add(x => x.UppercaseLabels, false))));
    }
}
