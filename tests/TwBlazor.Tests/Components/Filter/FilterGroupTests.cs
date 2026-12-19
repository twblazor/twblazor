using TwBlazor.Enums;
using TwBlazor.Models;

namespace TwBlazor.Tests.Components.Filter;

public class FilterGroupTests
{
    private static readonly FilterField[] _fields =
    [
        new() { Name = "Name" },
        new() { Name = "Price", Type = FilterType.Number },
        new() { Name = "Shipped", Type = FilterType.Boolean },
        new() { Name = "Added", Type = FilterType.Date },
        new() { Name = "Notes", Type = FilterType.Auto },
    ];

    private static Func<string, object?> Item(string name, decimal price, bool shipped = false, DateOnly? added = null, string? notes = null) => field => field switch
    {
        "Name" => name,
        "Price" => price,
        "Shipped" => shipped,
        "Added" => added,
        "Notes" => notes,
        _ => null,
    };

    [Fact]
    public void AnEmptyGroup_PassesEverything()
    {
        Assert.True(new FilterGroup().Matches(Item("Tea", 3), _fields));
        Assert.True(new FilterGroup { Groups = [new(), new()] }.Matches(Item("Tea", 3), _fields));
        Assert.False(new FilterGroup().IsActive);
    }

    [Fact]
    public void And_NeedsEveryCondition_Or_NeedsOne()
    {
        var group = new FilterGroup
        {
            Rules =
            [
                new() { Field = "Name", Operator = FilterOperator.Contains, Value = "tea" },
                new() { Field = "Price", Operator = FilterOperator.IsLessThan, Value = "5" },
            ],
        };

        Assert.True(group.Matches(Item("Green tea", 3), _fields));
        Assert.False(group.Matches(Item("Green tea", 8), _fields));

        group.Logic = FilterLogic.Or;
        Assert.True(group.Matches(Item("Green tea", 8), _fields));
        Assert.False(group.Matches(Item("Coffee", 8), _fields));
    }

    [Fact]
    public void NestedGroups_CountAsOneCondition()
    {
        // Shipped and (Price > 100 or Name starts with "gift").
        var group = new FilterGroup
        {
            Rules = [new() { Field = "Shipped", Operator = FilterOperator.IsEqualTo, Value = "true" }],
            Groups =
            [
                new()
                {
                    Logic = FilterLogic.Or,
                    Rules =
                    [
                        new() { Field = "Price", Operator = FilterOperator.IsGreaterThan, Value = "100" },
                        new() { Field = "Name", Operator = FilterOperator.StartsWith, Value = "gift" },
                    ],
                },
            ],
        };

        Assert.True(group.Matches(Item("Gift box", 20, shipped: true), _fields));
        Assert.True(group.Matches(Item("Kettle", 120, shipped: true), _fields));
        Assert.False(group.Matches(Item("Kettle", 20, shipped: true), _fields));
        Assert.False(group.Matches(Item("Gift box", 20, shipped: false), _fields));
        Assert.True(group.IsActive);
    }

    [Fact]
    public void InactiveConditions_UnknownFields_AndEmptyGroups_AreIgnored()
    {
        var group = new FilterGroup
        {
            Logic = FilterLogic.Or,
            Rules =
            [
                new() { Field = "Name", Operator = FilterOperator.Contains, Value = "tea" },
                new() { Field = "Name", Operator = FilterOperator.Contains, Value = " " },
                new() { Field = "Gone", Operator = FilterOperator.IsNotEmpty },
                new() { Field = string.Empty, Operator = FilterOperator.IsEmpty },
            ],
            Groups = [new()],
        };

        Assert.False(group.Matches(Item("Coffee", 3), _fields));
        Assert.True(group.Matches(Item("Tea", 3), _fields));
    }

    [Fact]
    public void Fields_DecideHowValuesCompare()
    {
        var date = new FilterGroup { Rules = [new() { Field = "Added", Operator = FilterOperator.IsGreaterThanOrEqualTo, Value = "2026-03-01" }] };
        Assert.True(date.Matches(Item("Tea", 3, added: new DateOnly(2026, 3, 1)), _fields));
        Assert.False(date.Matches(Item("Tea", 3, added: new DateOnly(2026, 2, 28)), _fields));

        var empty = new FilterGroup { Rules = [new() { Field = "Notes", Operator = FilterOperator.IsEmpty }] };
        Assert.True(empty.Matches(Item("Tea", 3), _fields));
        Assert.False(empty.Matches(Item("Tea", 3, notes: "fragile"), _fields));

        var auto = new FilterGroup { Rules = [new() { Field = "Notes", Operator = FilterOperator.Contains, Value = "FRAG" }] };
        Assert.True(auto.Matches(Item("Tea", 3, notes: "fragile"), _fields));
    }

    [Fact]
    public void Matches_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => new FilterGroup().Matches(null!, _fields));
        Assert.Throws<ArgumentNullException>(() => new FilterGroup().Matches(Item("Tea", 3), null!));
    }

    [Fact]
    public void Clone_CopiesEveryLevel()
    {
        var group = new FilterGroup
        {
            Logic = FilterLogic.Or,
            Rules = [new() { Field = "Name", Operator = FilterOperator.Contains, Value = "tea" }],
            Groups = [new() { Rules = [new() { Field = "Price", Operator = FilterOperator.IsEqualTo, Value = "3" }] }],
        };

        var copy = group.Clone();
        copy.Rules[0].Value = "coffee";
        copy.Groups[0].Rules[0].Value = "4";

        Assert.Equal(FilterLogic.Or, copy.Logic);
        Assert.Equal("tea", group.Rules[0].Value);
        Assert.Equal("3", group.Groups[0].Rules[0].Value);
    }

    [Fact]
    public void FieldDisplayTitle_FallsBackToTheName()
    {
        Assert.Equal("Price", new FilterField { Name = "Price" }.DisplayTitle);
        Assert.Equal("Unit price", new FilterField { Name = "Price", Title = "Unit price" }.DisplayTitle);
    }
}
