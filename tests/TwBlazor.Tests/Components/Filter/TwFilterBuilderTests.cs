using Bunit;
using Microsoft.AspNetCore.Components;
using TwBlazor.Components;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Models;

namespace TwBlazor.Tests.Components.Filter;

public class TwFilterBuilderTests : TwBlazorTestBase
{
    private static readonly FilterField[] _fields =
    [
        new() { Name = "Name", Title = "Product name" },
        new() { Name = "Price", Type = FilterType.Number },
        new() { Name = "Status", Type = FilterType.Enum, Choices = [new("Shipped", "Shipped"), new("Pending", "Pending")] },
        new() { Name = "Sku" },
    ];

    private IRenderedComponent<TwFilterBuilder> Render(FilterGroup value, Action<ComponentParameterCollectionBuilder<TwFilterBuilder>>? configure = null) =>
        TestContext.Render<TwFilterBuilder>(p =>
        {
            p.Add(x => x.Id, "fb");
            p.Add(x => x.Fields, _fields);
            p.Add(x => x.Value, value);
            configure?.Invoke(p);
        });

    private static void Choose(IRenderedComponent<TwFilterBuilder> cut, string id, string option)
    {
        cut.Find($"#{id}").Click();
        cut.FindAll("[role='option']").Single(o => o.TextContent.Trim() == option).Click();
    }

    private string? LastFocused() =>
        TestContext.JSInterop.Invocations.LastOrDefault(i => i.Identifier == "twFocus.focusById").Arguments?[0] as string;

    private static string Status(IRenderedComponent<TwFilterBuilder> cut) => cut.Find("[role='status']").TextContent;

    /// <summary>
    /// The id of a condition's or group's fields: the builder numbers them as it first renders them.
    /// </summary>
    private static string RuleId(IRenderedComponent<TwFilterBuilder> cut, int index) =>
        cut.FindAll("[id$='-field']")[index].Id!.Replace("-field", string.Empty);

    [Fact]
    public void Empty_ShowsTheMessage_AndTheAddButtons_InANamedGroup()
    {
        var cut = Render(new FilterGroup());

        var root = cut.Find("#fb");
        Assert.Equal("group", root.GetAttribute("role"));
        Assert.Equal(Localizer[TwStrings.FilterBuilder_Label], root.GetAttribute("aria-label"));
        Assert.Equal(Localizer[TwStrings.FilterBuilder_Empty], cut.Find("p").TextContent.Trim());
        Assert.Contains(Localizer[TwStrings.FilterBuilder_AddCondition], cut.Markup);
        Assert.Contains(Localizer[TwStrings.FilterBuilder_AddGroup], cut.Markup);
        Assert.Empty(cut.FindAll("#fb-clear"));
        Assert.Empty(cut.FindAll("[role='radiogroup']"));
    }

    [Fact]
    public void AddCondition_StartsOnTheFirstField_FocusesIt_AndAnnouncesIt()
    {
        var value = new FilterGroup();
        FilterGroup? reported = null;
        var changes = 0;
        var cut = Render(value, p => p
            .Add(x => x.ValueChanged, group => reported = group)
            .Add(x => x.OnChange, () => changes++));

        cut.FindAll("button").First(b => b.TextContent.Contains(Localizer[TwStrings.FilterBuilder_AddCondition])).Click();

        var rule = Assert.Single(value.Rules);
        Assert.Equal("Name", rule.Field);
        Assert.Equal(FilterOperator.Contains, rule.Operator);
        Assert.Same(value, reported);
        Assert.Equal(1, changes);
        Assert.Equal($"{RuleId(cut, 0)}-field", LastFocused());
        Assert.Equal(Localizer[TwStrings.FilterBuilder_ConditionAdded], Status(cut));

        var condition = cut.Find("li [role='group']");
        Assert.Equal(Localizer[TwStrings.FilterBuilder_Condition, 1], condition.GetAttribute("aria-label"));
        Assert.Equal("list", cut.Find("ul").GetAttribute("role"));
    }

    [Fact]
    public void RepeatedAnnouncements_ChangeTheStatusText_SoTheyAreReadAgain()
    {
        var cut = Render(new FilterGroup());
        var add = () => cut.FindAll("button").First(b => b.TextContent.Contains(Localizer[TwStrings.FilterBuilder_AddCondition])).Click();

        add();
        var first = Status(cut);
        add();

        Assert.NotEqual(first, Status(cut));
        Assert.Equal(first, Status(cut).Trim(' '));
    }

    [Fact]
    public void ChangingTheField_KeepsWhatStillFits()
    {
        var value = new FilterGroup { Rules = [new() { Field = "Name", Operator = FilterOperator.IsEqualTo, Value = "tea" }] };
        var cut = Render(value);
        var id = RuleId(cut, 0);

        Choose(cut, $"{id}-field", "Sku");
        Assert.Equal("Sku", value.Rules[0].Field);
        Assert.Equal(FilterOperator.IsEqualTo, value.Rules[0].Operator);
        Assert.Equal("tea", value.Rules[0].Value);

        value.Rules[0].Operator = FilterOperator.Contains;
        Choose(cut, $"{id}-field", "Price");
        Assert.Equal(FilterOperator.IsEqualTo, value.Rules[0].Operator);
        Assert.Null(value.Rules[0].Value);
        Assert.NotNull(cut.Find($"#{id}-value"));
    }

    [Fact]
    public void FieldTitles_AreShown_AndTheComparisonsAndValuesFollowTheField()
    {
        var value = new FilterGroup { Rules = [new() { Field = "Status", Operator = FilterOperator.IsEqualTo }] };
        var cut = Render(value);
        var id = RuleId(cut, 0);

        cut.Find($"#{id}-field").Click();
        Assert.Contains("Product name", cut.FindAll("[role='option']").Select(o => o.TextContent.Trim()));
        cut.Find($"#{id}-field").Click();

        Choose(cut, $"{id}-value", "Pending");
        Assert.Equal("Pending", value.Rules[0].Value);

        Choose(cut, $"{id}-operator", Localizer["DataTable_OperatorIsNotEqualTo"]);
        Assert.Equal(FilterOperator.IsNotEqualTo, value.Rules[0].Operator);
    }

    [Fact]
    public void ComparisonsWithNoValue_LeaveASpacer_SoTheColumnsStayAligned()
    {
        var theme = Theme.Components.Require<TwFilterBuilderTheme>();
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Name", Operator = FilterOperator.IsEmpty }] });
        var id = RuleId(cut, 0);

        Assert.Empty(cut.FindAll($"#{id}-value"));
        var row = cut.Find($"#{id}-operator").Closest("[role='group']")!;
        Assert.Single(row.QuerySelectorAll("div[aria-hidden='true']"), d => d.GetAttribute("class") == theme.ValueSpacer);
    }

    [Fact]
    public void Logic_IsOfferedOnceAGroupHasTwoItems_AndChangesTheGroup()
    {
        var value = new FilterGroup { Rules = [new() { Field = "Name", Value = "a" }] };
        var cut = Render(value);
        Assert.Empty(cut.FindAll("[role='radiogroup']"));

        value.Rules.Add(new FilterRule { Field = "Sku", Value = "b" });
        cut.Render();

        var logic = cut.Find("[role='radiogroup']");
        Assert.Equal(Localizer[TwStrings.DataTable_FilterLogic], logic.GetAttribute("aria-label"));
        logic.QuerySelectorAll("[role='radio']").Single(r => r.TextContent.Trim() == Localizer[TwStrings.DataTable_FilterOr]).Click();

        Assert.Equal(FilterLogic.Or, value.Logic);
    }

    [Fact]
    public void Connectors_SayHowItemsCombine_AndAreHiddenFromScreenReaders()
    {
        var value = new FilterGroup
        {
            Logic = FilterLogic.Or,
            Rules = [new() { Field = "Name" }, new() { Field = "Sku" }],
            Groups = [new() { Rules = [new() { Field = "Price", Operator = FilterOperator.IsEqualTo }] }],
        };
        var cut = Render(value);

        var connectors = cut.FindAll("li > span[aria-hidden='true']");
        Assert.Equal(2, connectors.Count);
        Assert.All(connectors, c => Assert.Equal(Localizer[TwStrings.DataTable_FilterOr], c.TextContent.Trim()));

        var none = Render(value, p => p.Add(x => x.ShowConnectors, false));
        Assert.Empty(none.FindAll("li > span[aria-hidden='true']"));
    }

    [Fact]
    public void AddGroup_NestsAGroupWithOneCondition_NamedForScreenReaders()
    {
        var value = new FilterGroup();
        var cut = Render(value);

        cut.Find("#fb-0-add-group").Click();

        var nested = Assert.Single(value.Groups);
        Assert.Single(nested.Rules);
        Assert.Equal(Localizer[TwStrings.FilterBuilder_GroupAdded], Status(cut));

        var group = cut.Find("[data-depth='2']");
        Assert.Equal("group", group.GetAttribute("role"));
        var title = cut.Find($"#{group.GetAttribute("aria-labelledby")}");
        Assert.Equal(Localizer[TwStrings.FilterBuilder_Group, 1], title.TextContent.Trim());
        Assert.Equal(LastFocused(), group.QuerySelector("[id$='-field']")!.Id);
        Assert.Equal(Localizer[TwStrings.FilterBuilder_AddConditionTo, 1], group.QuerySelector("button[id$='-add-condition']")!.GetAttribute("aria-label"));
    }

    [Fact]
    public void MaxDepth_StopsGroupsBeingNestedDeeper()
    {
        var value = new FilterGroup { Groups = [new() { Groups = [new()] }] };

        var cut = Render(value);
        Assert.Equal(2, cut.FindAll("button[id$='-add-group']").Count);
        Assert.Null(cut.Find("[data-depth='3']").QuerySelector("button[id$='-add-group']"));

        var flat = Render(new FilterGroup(), p => p.Add(x => x.MaxDepth, 1));
        Assert.Empty(flat.FindAll("button[id$='-add-group']"));
    }

    [Fact]
    public void RemoveCondition_FocusesTheNextOne_ThenThePreviousOne_ThenTheAddButton()
    {
        var value = new FilterGroup { Rules = [new() { Field = "Name" }, new() { Field = "Sku" }] };
        var cut = Render(value);
        var second = RuleId(cut, 1);

        cut.Find($"#{RuleId(cut, 0)}-remove").Click();
        Assert.Equal("Sku", Assert.Single(value.Rules).Field);
        Assert.Equal($"{second}-field", LastFocused());
        Assert.Equal(Localizer[TwStrings.FilterBuilder_ConditionRemoved], Status(cut));

        cut.Find($"#{second}-remove").Click();
        Assert.Empty(value.Rules);
        Assert.Equal("fb-0-add-condition", LastFocused());
    }

    [Fact]
    public void RemoveButtons_AreNamed_ForTheirConditionOrGroup()
    {
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Name" }], Groups = [new()] });

        Assert.Equal(Localizer[TwStrings.FilterBuilder_RemoveCondition, 1], cut.Find($"#{RuleId(cut, 0)}-remove").GetAttribute("aria-label"));
        Assert.Equal(Localizer[TwStrings.FilterBuilder_RemoveGroup, 1], cut.Find("[data-depth='2'] button[id$='-remove']").GetAttribute("aria-label"));
    }

    [Fact]
    public void Buttons_FollowAnActionHierarchy_WithPlainCrossRemoveButtonsShapedLikeTheFields()
    {
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Name", Value = "a" }], Groups = [new()] });
        var builderTheme = Theme.Components.Require<TwFilterBuilderTheme>();
        var filledPrimary = Theme.Colors.SurfaceColors.Filled.Primary.Split(' ')[0];
        var outlinedDanger = Theme.Colors.SurfaceColors.Outlined.Danger.Split(' ')[0];

        Assert.Contains(filledPrimary, cut.Find("#fb-0-add-condition").ClassList);
        Assert.DoesNotContain(filledPrimary, cut.Find("#fb-0-add-group").ClassList);
        Assert.Contains(outlinedDanger, cut.Find("#fb-clear").ClassList);
        Assert.Empty(cut.Find("#fb-clear").QuerySelectorAll("i"));

        var remove = cut.Find($"#{RuleId(cut, 0)}-remove");
        foreach (var token in builderTheme.RemoveButton.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Contains(token, remove.ClassList);
        }

        Assert.Contains("rounded-lg", remove.ClassList);
        Assert.DoesNotContain("rounded-full", remove.ClassList);
        Assert.Contains("bi-x-lg", remove.InnerHtml);
        Assert.DoesNotContain("bi-trash", cut.Markup);
        Assert.DoesNotContain(filledPrimary, remove.ClassList);
        Assert.Contains(Localizer[TwStrings.FilterBuilder_RemoveCondition, 1], remove.GetAttribute("aria-label"));
    }

    [Fact]
    public void Logic_RaisesTheChosenOption_OffTheTrack_SoItStandsOutInLightMode()
    {
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Name" }, new() { Field = "Sku" }] });
        var toggleTheme = Theme.Components.Require<TwToggleTheme>();

        foreach (var token in toggleTheme.GroupPressed.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Contains(token, cut.Find("#fb-0-and").ClassList);
        }

        Assert.DoesNotContain(toggleTheme.GroupPressed.Split(' ')[0], cut.Find("#fb-0-or").ClassList);
        Assert.DoesNotContain(toggleTheme.Colors.Primary.Split(' ')[0], cut.Find("#fb-0-and").ClassList);
    }

    [Fact]
    public void RemoveGroup_FocusesTheParentsAddButton()
    {
        var value = new FilterGroup { Groups = [new() { Rules = [new() { Field = "Name" }] }] };
        var cut = Render(value);

        // The group's own remove button sits in its header, before its conditions.
        cut.Find("[data-depth='2'] button[id$='-remove']").Click();

        Assert.Empty(value.Groups);
        Assert.Equal("fb-0-add-condition", LastFocused());
        Assert.Equal(Localizer[TwStrings.FilterBuilder_GroupRemoved], Status(cut));
    }

    [Fact]
    public void ClearAll_RemovesEverything_AndCanBeTurnedOff()
    {
        var value = new FilterGroup { Rules = [new() { Field = "Name" }], Groups = [new()] };
        var cut = Render(value);

        cut.Find("#fb-clear").Click();

        Assert.Empty(value.Rules);
        Assert.Empty(value.Groups);
        Assert.Equal(Localizer[TwStrings.FilterBuilder_Cleared], Status(cut));
        Assert.Empty(cut.FindAll("#fb-clear"));

        var off = Render(new FilterGroup { Rules = [new() { Field = "Name" }] }, p => p.Add(x => x.Clearable, false));
        Assert.Empty(off.FindAll("#fb-clear"));
    }

    [Fact]
    public void Texts_AndActionsContent_CanBeChosen()
    {
        var cut = Render(new FilterGroup(), p => p
            .Add(x => x.AddConditionText, "New rule")
            .Add(x => x.AddGroupText, "New set")
            .Add(x => x.EmptyText, "Nothing yet")
            .Add(x => x.AriaLabel, "Order filter")
            .Add(x => x.ActionsContent, builder => builder.AddMarkupContent(0, "<button id=\"apply\">Apply</button>")));

        Assert.Contains("New rule", cut.Find("#fb-0-add-condition").TextContent);
        Assert.Contains("New set", cut.Find("#fb-0-add-group").TextContent);
        Assert.Equal("Nothing yet", cut.Find("p").TextContent.Trim());
        Assert.Equal("Order filter", cut.Find("#fb").GetAttribute("aria-label"));
        Assert.NotNull(cut.Find("#apply"));
    }

    [Fact]
    public void AnUnknownField_ShowsThePlaceholder_AndNoComparison()
    {
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Gone" }] });
        var id = RuleId(cut, 0);

        Assert.Contains(Localizer[TwStrings.FilterBuilder_ChooseField], cut.Find($"#{id}-field").Closest("[role='group']")!.TextContent);
        Assert.Empty(cut.FindAll($"#{id}-operator"));
    }

    [Fact]
    public void Disabled_DisablesEveryButtonAndField()
    {
        var cut = Render(new FilterGroup { Rules = [new() { Field = "Name" }] }, p => p.Add(x => x.Disabled, true));

        Assert.All(cut.FindAll("button[id$='-remove'], button[id$='-add-condition'], button[id$='-add-group'], #fb-clear"), b => Assert.True(b.HasAttribute("disabled"), b.Id));
        Assert.True(cut.Find($"#{RuleId(cut, 0)}-value").HasAttribute("disabled"));
    }

    [Fact]
    public void ValueTemplate_GetsTheField()
    {
        FilterValueContext? seen = null;
        Render(new FilterGroup { Rules = [new() { Field = "Price", Operator = FilterOperator.IsEqualTo, Value = "3" }] }, p => p
            .Add(x => x.ValueTemplate, context => builder =>
            {
                seen = context;
                builder.AddContent(0, "custom");
            }));

        Assert.NotNull(seen);
        Assert.Equal("Price", seen!.Field!.Name);
        Assert.Equal(FilterType.Number, seen.Type);
        Assert.Equal("3", seen.Value);
    }

    [Fact]
    public void Root_RendersTheStyleClassAndExtraAttributes()
    {
        var cut = Render(new FilterGroup(), p => p
            .Add(x => x.Class, "my-builder")
            .Add(x => x.Style, "color: red;")
            .Add(x => x.Attributes, new Dictionary<string, object> { ["data-testid"] = "builder" }));

        var root = cut.Find("#fb");
        Assert.Contains("my-builder", root.ClassList);
        Assert.Contains("@container", root.ClassList);
        Assert.Equal("color: red;", root.GetAttribute("style"));
        Assert.Equal("builder", root.GetAttribute("data-testid"));
    }

    [Fact]
    public void ANullValue_StartsEmpty()
    {
        var cut = Render(null!);

        Assert.Equal(Localizer[TwStrings.FilterBuilder_Empty], cut.Find("p").TextContent.Trim());
    }

    [Fact]
    public void GroupTitles_AreSentenceCase_UnlessTheThemeOrParameterAsksForUppercase()
    {
        var builderTheme = Theme.Components.Require<TwFilterBuilderTheme>();
        string Title(IRenderedComponent<TwFilterBuilder> cut) => cut.Find("[id$='-title']").ClassName!;

        Assert.DoesNotContain("uppercase", Title(Render(new FilterGroup { Groups = [new()] })));
        Assert.Contains(builderTheme.Uppercase, Title(Render(new FilterGroup { Groups = [new()] }, p => p.Add(x => x.UppercaseLabels, true))));

        builderTheme.LabelUppercase = true;
        Assert.Contains(builderTheme.Uppercase, Title(Render(new FilterGroup { Groups = [new()] })));
    }

    private static readonly FilterField[] _priceOnly = [new() { Name = "Price", Type = FilterType.Number }];

    private IRenderedComponent<TwFilterBuilder> RenderSingle(FilterGroup value, Action<ComponentParameterCollectionBuilder<TwFilterBuilder>>? configure = null) =>
        TestContext.Render<TwFilterBuilder>(p =>
        {
            p.Add(x => x.Id, "fb");
            p.Add(x => x.Fields, _priceOnly);
            p.Add(x => x.Value, value);
            configure?.Invoke(p);
        });

    [Fact]
    public void SingleField_HidesTheFieldList_UsesTheNarrowerRow_AndNamesTheBuilderAfterTheField()
    {
        var builderTheme = Theme.Components.Require<TwFilterBuilderTheme>();
        var cut = RenderSingle(new FilterGroup { Rules = [new() { Field = "Price", Operator = FilterOperator.IsGreaterThan }] });

        Assert.Empty(cut.FindAll("[id$='-field']"));
        Assert.Single(cut.FindAll("[id$='-operator']"));
        Assert.Contains(builderTheme.RuleSingleField, cut.Find("li [role='group']").ClassName);
        Assert.DoesNotContain("minmax(0,1fr)_minmax(0,1fr)_minmax(0,1.25fr)", cut.Find("li [role='group']").ClassName);
        Assert.Equal(Localizer[TwStrings.DataTable_FilterColumn, "Price"], cut.Find("#fb").GetAttribute("aria-label"));
    }

    [Fact]
    public void SingleField_NameGivesWayToAriaLabelAndAriaLabelledBy()
    {
        Assert.Equal("Price range", RenderSingle(new FilterGroup(), p => p.Add(x => x.AriaLabel, "Price range")).Find("#fb").GetAttribute("aria-label"));

        var labelled = RenderSingle(new FilterGroup(), p => p.Add(x => x.AriaLabelledBy, "price-title")).Find("#fb");
        Assert.Null(labelled.GetAttribute("aria-label"));
        Assert.Equal("price-title", labelled.GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void SingleField_AddingAndRemovingConditions_FocusesTheComparison()
    {
        var value = new FilterGroup();
        var cut = RenderSingle(value);

        cut.FindAll("button").First(b => b.TextContent.Contains(Localizer[TwStrings.FilterBuilder_AddCondition])).Click();
        cut.FindAll("button").First(b => b.TextContent.Contains(Localizer[TwStrings.FilterBuilder_AddCondition])).Click();

        Assert.All(value.Rules, rule => Assert.Equal("Price", rule.Field));
        var operators = cut.FindAll("[id$='-operator']").Select(e => e.Id!).ToList();
        Assert.Equal(2, operators.Count);
        Assert.Equal(operators[1], LastFocused());

        cut.Find($"#{operators[0].Replace("-operator", "-remove")}").Click();
        Assert.Equal(operators[1], LastFocused());
    }

    [Fact]
    public void SingleField_AnUnknownField_StillShowsTheFieldList_SoItCanBeChanged()
    {
        var builderTheme = Theme.Components.Require<TwFilterBuilderTheme>();
        var value = new FilterGroup { Rules = [new() { Field = "Gone" }] };
        var cut = RenderSingle(value);
        var id = cut.Find("[id$='-field']").Id!.Replace("-field", string.Empty);

        Assert.DoesNotContain(builderTheme.RuleSingleField, cut.Find("li [role='group']").ClassName);

        Choose(cut, $"{id}-field", "Price");

        Assert.Equal("Price", value.Rules[0].Field);
        Assert.Empty(cut.FindAll("[id$='-field']"));
        Assert.Equal(Localizer[TwStrings.DataTable_FilterColumn, "Price"], cut.Find("#fb").GetAttribute("aria-label"));
    }

    [Fact]
    public void SingleField_WithMaxDepthOne_IsAFlatListOfConditionsOnOneValue()
    {
        var value = new FilterGroup
        {
            Logic = FilterLogic.Or,
            Rules =
            [
                new() { Field = "Price", Operator = FilterOperator.IsLessThan, Value = "10" },
                new() { Field = "Price", Operator = FilterOperator.IsGreaterThan, Value = "100" },
            ],
        };
        var cut = RenderSingle(value, p => p.Add(x => x.MaxDepth, 1));

        Assert.Empty(cut.FindAll("[id$='-add-group']"));
        Assert.Single(cut.FindAll("[role='radiogroup']"));
        Assert.True(value.Matches(_ => 5m, _priceOnly));
        Assert.False(value.Matches(_ => 50m, _priceOnly));
        Assert.True(value.Matches(_ => 500m, _priceOnly));
    }
}
