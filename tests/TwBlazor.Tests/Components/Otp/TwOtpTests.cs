using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Globalization;
using TwBlazor.Components;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using ThemeBase = TwBlazor.Theme.Theme;

namespace TwBlazor.Tests.Components.Otp;

public class TwOtpTests : TwBlazorTestBase
{
    private TwOtpTheme otpTheme => Theme.Components.Require<TwOtpTheme>();

    private static string[] SlotText(IRenderedComponent<TwOtp> cut) =>
        [.. cut.FindAll("[data-otp-slot]").Select(slot => slot.TextContent)];

    #region Rendering

    [Fact]
    public void Renders_SixSlots_ByDefault()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert
        Assert.Equal(6, cut.FindAll("[data-otp-slot]").Count);
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(8, 8)]
    [InlineData(0, 1)]
    [InlineData(-3, 1)]
    public void Length_SetsTheNumberOfSlots_AndIsAtLeastOne(int length, int expected)
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Length, length));

        // Assert
        Assert.Equal(expected, cut.FindAll("[data-otp-slot]").Count);
    }

    [Fact]
    public void Renders_ASingleTextInput_OverTheSlots()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert - one input carries the code, so the field is a single Tab stop
        var input = Assert.Single(cut.FindAll("input"));
        Assert.Equal("text", input.GetAttribute("type"));
        Assert.Contains(otpTheme.Input, input.GetAttribute("class"));
    }

    [Fact]
    public void Slots_AreHiddenFromAssistiveTechnology()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "123"));

        // Assert
        var slots = cut.Find($"[data-tw-otp] > div");
        Assert.Equal("true", slots.GetAttribute("aria-hidden"));
        Assert.Contains(slots.QuerySelectorAll("[data-otp-slot]"), slot => slot.TextContent == "1");
    }

    [Fact]
    public void Value_FillsTheSlots_InOrder()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "4821"));

        // Assert
        Assert.Equal(["4", "8", "2", "1", "", ""], SlotText(cut));
        Assert.Equal("4821", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void Value_DropsCharactersThatAreNotAllowed_AndExtraCharacters()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, "12-34 56 78")
            .Add(x => x.Length, 6));

        // Assert
        Assert.Equal(["1", "2", "3", "4", "5", "6"], SlotText(cut));
    }

    [Fact]
    public void FilledSlots_GetTheFilledClass_AndEmptySlotsDoNot()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "12"));

        // Assert
        var slots = cut.FindAll("[data-otp-slot]");
        Assert.Contains(otpTheme.SlotFilled, slots[1].GetAttribute("class"));
        Assert.DoesNotContain(otpTheme.SlotFilled, slots[2].GetAttribute("class"));
    }

    [Fact]
    public void EverySlot_HasACaret_ShownOnlyWhileItIsActive()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Length, 4));

        // Assert - the caret is revealed by the slot's data-active attribute, which the script sets
        Assert.Equal(4, cut.FindAll($"[data-otp-slot] > span[class='{otpTheme.Caret}']").Count);
        Assert.All(cut.FindAll("[data-otp-slot]"), slot => Assert.Contains(otpTheme.SlotActive, slot.GetAttribute("class")));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 2)]
    [InlineData(3, 1)]
    [InlineData(6, 0)]
    public void GroupSize_SplitsTheSlotsIntoGroups(int groupSize, int separators)
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.GroupSize, groupSize));

        // Assert
        Assert.Equal(separators, cut.FindAll("[data-otp-separator]").Count);
    }

    [Fact]
    public void Separator_SitsBetweenTheGroups()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.GroupSize, 3));

        // Assert
        var children = cut.Find("[data-tw-otp] > div").Children;
        Assert.True(children[3].HasAttribute("data-otp-separator"));
        Assert.Equal(otpTheme.Separator, children[3].GetAttribute("class"));
    }

    [Fact]
    public void Masked_ShowsDots_AndMakesTheInputAPasswordField()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, "1234")
            .Add(x => x.Length, 4)
            .Add(x => x.Masked, true));

        // Assert
        Assert.Equal(["•", "•", "•", "•"], SlotText(cut));
        Assert.Equal("password", cut.Find("input").GetAttribute("type"));
        Assert.DoesNotContain("1234", cut.Find("[data-tw-otp] > div").TextContent);
    }

    [Theory]
    [InlineData(Size.Sm)]
    [InlineData(Size.Md)]
    [InlineData(Size.Lg)]
    public void Size_SetsTheSlotSize(Size size)
    {
        // Arrange
        var expected = size switch
        {
            Size.Sm => otpTheme.Small,
            Size.Lg => otpTheme.Large,
            _ => otpTheme.Medium
        };

        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Size, size));

        // Assert
        Assert.All(cut.FindAll("[data-otp-slot]"), slot => Assert.Contains(expected, slot.GetAttribute("class")));
    }

    [Theory]
    [InlineData(Size.Sm)]
    [InlineData(Size.Md)]
    [InlineData(Size.Lg)]
    public void RoundedFull_MakesTheSlotsSquare_SoTheyAreCircles(Size size)
    {
        // Arrange
        var (round, oblong) = size switch
        {
            Size.Sm => (otpTheme.SmallRound, otpTheme.Small),
            Size.Lg => (otpTheme.LargeRound, otpTheme.Large),
            _ => (otpTheme.MediumRound, otpTheme.Medium)
        };

        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.Rounded, Rounded.Full));

        // Assert
        Assert.All(cut.FindAll("[data-otp-slot]"), slot =>
        {
            var classes = slot.GetAttribute("class")!;
            Assert.Contains(round, classes);
            Assert.DoesNotContain(oblong, classes);
        });
        Assert.Matches(@"\bsize-\d+\b", round);
    }

    [Fact]
    public void Rounded_RoundsEachSlot()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Rounded, Rounded.Full));

        // Assert
        Assert.All(cut.FindAll("[data-otp-slot]"), slot =>
            Assert.Contains(RoundedBuilder.GetRounded(Rounded.Full), slot.GetAttribute("class")!.Split(' ')));
    }

    [Fact]
    public void Class_IsAddedToTheField()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Class, "my-otp"));

        // Assert
        var field = cut.Find("[data-tw-otp]");
        Assert.Contains("my-otp", field.GetAttribute("class"));
        Assert.Contains(otpTheme.Field, field.GetAttribute("class"));
    }

    [Fact]
    public void Field_StaysLeftToRight_InARightToLeftLayout()
    {
        // Act
        var cut = TestContext.Render<TwDirectionProvider>(p => p
            .Add(x => x.Direction, TextDirection.RightToLeft)
            .AddChildContent<TwOtp>());

        // Assert - codes are read left to right in every language
        Assert.Equal("ltr", cut.Find("[data-tw-otp]").GetAttribute("dir"));
    }

    #endregion

    #region Input attributes

    [Fact]
    public void Digits_BringUpANumberPad_AndOfferTheReceivedCode()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert
        var input = cut.Find("input");
        Assert.Equal("numeric", input.GetAttribute("inputmode"));
        Assert.Equal("one-time-code", input.GetAttribute("autocomplete"));
        Assert.Equal("off", input.GetAttribute("autocapitalize"));
        Assert.Equal("false", input.GetAttribute("spellcheck"));
    }

    [Theory]
    [InlineData(OtpCharacters.Letters)]
    [InlineData(OtpCharacters.Alphanumeric)]
    public void LettersAndAlphanumeric_UseATextKeyboard_InCapitals(OtpCharacters characters)
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Characters, characters));

        // Assert
        var input = cut.Find("input");
        Assert.Equal("text", input.GetAttribute("inputmode"));
        Assert.Equal("characters", input.GetAttribute("autocapitalize"));
    }

    [Fact]
    public void AutoComplete_CanBeChanged()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.AutoComplete, "off"));

        // Assert
        Assert.Equal("off", cut.Find("input").GetAttribute("autocomplete"));
    }

    [Fact]
    public void NameAndRequired_AreSetOnTheInput()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Name, "code")
            .Add(x => x.Required, true));

        // Assert
        var input = cut.Find("input");
        Assert.Equal("code", input.GetAttribute("name"));
        Assert.True(input.HasAttribute("required"));
    }

    [Fact]
    public void Name_IsLeftOff_WhenNotSet()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert
        Assert.False(cut.Find("input").HasAttribute("name"));
    }

    #endregion

    #region Accessibility

    [Fact]
    public void Label_NamesTheInput()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Id, "code")
            .Add(x => x.Label, "Verification code"));

        // Assert
        var label = cut.Find("label");
        Assert.Equal("code", label.GetAttribute("for"));
        Assert.Equal("Verification code", label.TextContent.Trim());
        Assert.Equal("code", cut.Find("input").Id);
        Assert.False(cut.Find("input").HasAttribute("aria-label"));
    }

    [Fact]
    public void WithoutALabel_TheInputIsNamedVerificationCode()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert
        Assert.Equal(Localizer[TwStrings.Otp_Label], cut.Find("input").GetAttribute("aria-label"));
        Assert.Equal("Verification code", cut.Find("input").GetAttribute("aria-label"));
    }

    [Fact]
    public void AriaLabel_NamesTheInput()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.AriaLabel, "Sign-in code"));

        // Assert
        Assert.Equal("Sign-in code", cut.Find("input").GetAttribute("aria-label"));
    }

    [Fact]
    public void AriaLabelledBy_NamesTheInput_InsteadOfTheDefaultName()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.AriaLabelledBy, "heading"));

        // Assert
        var input = cut.Find("input");
        Assert.Equal("heading", input.GetAttribute("aria-labelledby"));
        Assert.False(input.HasAttribute("aria-label"));
    }

    [Theory]
    [InlineData(OtpCharacters.Digits, 6, "6-digit code")]
    [InlineData(OtpCharacters.Letters, 5, "5-letter code")]
    [InlineData(OtpCharacters.Alphanumeric, 8, "8-character code")]
    public void Input_IsDescribedByHowLongTheCodeIs(OtpCharacters characters, int length, string expected)
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Id, "code")
            .Add(x => x.Characters, characters)
            .Add(x => x.Length, length));

        // Assert
        Assert.Equal("code-hint", cut.Find("input").GetAttribute("aria-describedby"));
        var hint = cut.Find("#code-hint");
        Assert.Equal(expected, hint.TextContent);
        Assert.Equal(otpTheme.Hint, hint.GetAttribute("class"));
    }

    [Fact]
    public void Invalid_MarksTheInput_AndTiesTheErrorToIt()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Id, "code")
            .Add(x => x.Invalid, true)
            .Add(x => x.ErrorMessage, "That code is not right."));

        // Assert
        var input = cut.Find("input");
        Assert.Equal("true", input.GetAttribute("aria-invalid"));
        Assert.Equal("code-hint code-error", input.GetAttribute("aria-describedby"));
        Assert.Equal("That code is not right.", cut.Find("#code-error").TextContent);
        Assert.All(cut.FindAll("[data-otp-slot]"), slot => Assert.Contains(otpTheme.SlotInvalid, slot.GetAttribute("class")));
    }

    [Fact]
    public void Valid_LeavesAriaInvalidOff()
    {
        // Act
        var cut = TestContext.Render<TwOtp>();

        // Assert
        Assert.False(cut.Find("input").HasAttribute("aria-invalid"));
        Assert.DoesNotContain(otpTheme.SlotInvalid, cut.Find("[data-otp-slot]").GetAttribute("class"));
    }

    [Fact]
    public void Disabled_DisablesTheInput_AndDimsTheField()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Disabled, true));

        // Assert
        Assert.True(cut.Find("input").HasAttribute("disabled"));
        Assert.Contains(otpTheme.Disabled, cut.Find("[data-tw-otp]").GetAttribute("class"));
    }

    [Fact]
    public void ReadOnly_MakesTheInputReadOnly_AndMarksTheSlots()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, "123456")
            .Add(x => x.ReadOnly, true));

        // Assert
        Assert.True(cut.Find("input").HasAttribute("readonly"));
        Assert.All(cut.FindAll("[data-otp-slot]"), slot => Assert.Contains(otpTheme.SlotReadOnly, slot.GetAttribute("class")));
    }

    [Fact]
    public void ReadOnly_RingsTheWholeField_ForKeyboardFocus()
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, "123456")
            .Add(x => x.ReadOnly, true));

        // Assert - no slot is typed into, so the focus ring goes round the whole code instead
        var classes = cut.Find("[data-tw-otp]").GetAttribute("class");
        Assert.Contains(otpTheme.ReadOnlyFocusRing, classes);
        Assert.Contains(RoundedBuilder.GetRounded(Rounded.Lg), classes!.Split(' '));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void ReadOnlyFocusRing_IsLeftOff_WhenEditableOrDisabled(bool readOnly, bool disabled)
    {
        // Act
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.ReadOnly, readOnly)
            .Add(x => x.Disabled, disabled));

        // Assert
        Assert.DoesNotContain(otpTheme.ReadOnlyFocusRing, cut.Find("[data-tw-otp]").GetAttribute("class"));
    }

    [Fact]
    public void Hint_IsTranslated()
    {
        // Arrange
        using var context = new BunitContext();
        context.Services.AddTwBlazor(options => options.Localization.Culture = CultureInfo.GetCultureInfo("de"), ThemeBase.CreateDefaultTheme());
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        // Act
        var cut = context.Render<TwOtp>(p => p.Add(x => x.Id, "code"));

        // Assert
        Assert.Equal("6-stelliger Code", cut.Find("#code-hint").TextContent);
        Assert.Equal("Bestätigungscode", cut.Find("input").GetAttribute("aria-label"));
    }

    #endregion

    #region Typing and pasting

    [Fact]
    public void Typing_UpdatesTheSlots_AndTheBoundValue()
    {
        // Arrange
        var value = string.Empty;
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, value)
            .Add(x => x.ValueChanged, v => value = v));

        // Act
        cut.Find("input").Input("12");

        // Assert
        Assert.Equal("12", value);
        Assert.Equal(["1", "2", "", "", "", ""], SlotText(cut));
    }

    [Theory]
    [InlineData("123 456", "123456")]
    [InlineData("123-456", "123456")]
    [InlineData(" 12a3b4c56789 ", "123456")]
    [InlineData("١٢٣٤٥٦", "123456")]
    [InlineData("۱۲۳", "123")]
    [InlineData("१२३", "123")]
    public void Pasting_KeepsOnlyTheDigits_UpToTheLength(string pasted, string expected)
    {
        // Arrange
        var value = string.Empty;
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.ValueChanged, v => value = v));

        // Act
        cut.Find("input").Input(pasted);

        // Assert
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData(OtpCharacters.Letters, "ab-12 cd", "abcd")]
    [InlineData(OtpCharacters.Alphanumeric, "ab-12 cd", "ab12cd")]
    [InlineData(OtpCharacters.Alphanumeric, "é1ü2", "12")]
    public void Characters_DecidesWhatIsKept(OtpCharacters characters, string typed, string expected)
    {
        // Arrange
        var value = string.Empty;
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Characters, characters)
            .Add(x => x.ValueChanged, v => value = v));

        // Act
        cut.Find("input").Input(typed);

        // Assert
        Assert.Equal(expected, value);
    }

    [Fact]
    public void Typing_OnlyCharactersThatAreNotAllowed_ChangesNothing()
    {
        // Arrange
        var changes = 0;
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, "12")
            .Add(x => x.ValueChanged, _ => changes++));

        // Act
        cut.Find("input").Input("12x");

        // Assert
        Assert.Equal(0, changes);
    }

    [Fact]
    public void FillingTheLastSlot_RaisesOnComplete_WithTheCode()
    {
        // Arrange
        string? completed = null;
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.OnComplete, code => completed = code));

        // Act
        cut.Find("input").Input("123");
        Assert.Null(completed);
        cut.Find("input").Input("1234");

        // Assert
        Assert.Equal("1234", completed);
    }

    [Fact]
    public void OnComplete_IsNotRaisedAgain_ForTheSameCode()
    {
        // Arrange
        var completions = 0;
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.OnComplete, _ => completions++));

        // Act
        cut.Find("input").Input("1234");
        cut.Find("input").Input("1234");
        cut.Find("input").Input("12345");

        // Assert
        Assert.Equal(1, completions);
    }

    [Fact]
    public void OnComplete_IsRaisedAgain_AfterTheCodeIsCorrected()
    {
        // Arrange
        var completed = new List<string>();
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.OnComplete, code => completed.Add(code)));

        // Act
        cut.Find("input").Input("1234");
        cut.Find("input").Input("123");
        cut.Find("input").Input("1235");

        // Assert
        Assert.Equal(["1234", "1235"], completed);
    }

    [Fact]
    public void ValueChanged_IsRaisedBeforeOnComplete()
    {
        // Arrange
        var events = new List<string>();
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Length, 2)
            .Add(x => x.ValueChanged, _ => events.Add("changed"))
            .Add(x => x.OnComplete, _ => events.Add("complete")));

        // Act
        cut.Find("input").Input("12");

        // Assert
        Assert.Equal(["changed", "complete"], events);
    }

    [Fact]
    public void Value_SetFromOutside_UpdatesTheSlots()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "12"));

        // Act
        cut.Render(p => p.Add(x => x.Value, "987"));

        // Assert
        Assert.Equal(["9", "8", "7", "", "", ""], SlotText(cut));
    }

    [Fact]
    public void ShorterLength_CutsTheShownCode()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "123456"));

        // Act
        cut.Render(p => p.Add(x => x.Length, 4));

        // Assert
        Assert.Equal(["1", "2", "3", "4"], SlotText(cut));
    }

    [Fact]
    public async Task ClearAsync_EmptiesTheSlots_AndTellsTheBoundValue()
    {
        // Arrange
        var value = "1234";
        var cut = TestContext.Render<TwOtp>(p => p
            .Add(x => x.Value, value)
            .Add(x => x.ValueChanged, v => value = v));

        // Act
        await cut.InvokeAsync(cut.Instance.ClearAsync);

        // Assert
        Assert.Equal(string.Empty, value);
        Assert.All(SlotText(cut), text => Assert.Equal(string.Empty, text));
    }

    [Fact]
    public async Task ClearAsync_DoesNothing_WhenAlreadyEmpty()
    {
        // Arrange
        var changes = 0;
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.ValueChanged, _ => changes++));

        // Act
        await cut.InvokeAsync(cut.Instance.ClearAsync);

        // Assert
        Assert.Equal(0, changes);
    }

    #endregion

    #region Forms

    [Fact]
    public void InAnEditForm_TypingNotifiesTheField()
    {
        // Arrange
        var model = new CodeModel();
        var editContext = new EditContext(model);
        var changedFields = new List<string>();
        editContext.OnFieldChanged += (_, args) => changedFields.Add(args.FieldIdentifier.FieldName);

        var cut = TestContext.Render<EditForm>(p => p
            .Add(x => x.EditContext, editContext)
            .Add(x => x.ChildContent, _ => builder =>
            {
                builder.OpenComponent<TwOtp>(0);
                builder.AddComponentParameter(1, nameof(TwOtp.Value), model.Code);
                builder.AddComponentParameter(2, nameof(TwOtp.ValueChanged), EventCallback.Factory.Create<string>(this, v => model.Code = v));
                builder.AddComponentParameter(3, nameof(TwOtp.ValueExpression), (System.Linq.Expressions.Expression<Func<string>>)(() => model.Code));
                builder.CloseComponent();
            }));

        // Act
        cut.Find("input").Input("123");

        // Assert
        Assert.Equal("123", model.Code);
        Assert.Equal([nameof(CodeModel.Code)], changedFields);
    }

    private sealed class CodeModel
    {
        public string Code { get; set; } = string.Empty;
    }

    #endregion

    #region Script

    [Fact]
    public void FirstRender_AttachesTheScript_WithTheCharactersAndLength()
    {
        // Act
        TestContext.Render<TwOtp>(p => p
            .Add(x => x.Characters, OtpCharacters.Alphanumeric)
            .Add(x => x.Length, 8));

        // Assert
        var invocation = TestContext.JSInterop.VerifyInvoke("twOtp.attach");
        Assert.Equal("alphanumeric", invocation.Arguments[1]);
        Assert.Equal(8, invocation.Arguments[2]);
    }

    [Fact]
    public void ChangingTheLength_UpdatesTheScript()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>();

        // Act
        cut.Render(p => p.Add(x => x.Length, 4));

        // Assert
        var invocation = TestContext.JSInterop.VerifyInvoke("twOtp.update");
        Assert.Equal("digits", invocation.Arguments[1]);
        Assert.Equal(4, invocation.Arguments[2]);
    }

    [Fact]
    public void ValueSetFromOutside_SyncsTheActiveSlot()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "12"));

        // Act
        cut.Render(p => p.Add(x => x.Value, string.Empty));

        // Assert
        TestContext.JSInterop.VerifyInvoke("twOtp.sync");
    }

    [Fact]
    public void ReRender_WithTheSameValue_DoesNotSync()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>(p => p.Add(x => x.Value, "12"));

        // Act
        cut.Render(p => p.Add(x => x.Value, "12"));

        // Assert
        TestContext.JSInterop.VerifyNotInvoke("twOtp.sync");
    }

    [Fact]
    public void AutoFocus_FocusesTheInput_OnFirstRender()
    {
        // Act
        TestContext.Render<TwOtp>(p => p.Add(x => x.AutoFocus, true));

        // Assert
        TestContext.JSInterop.VerifyFocusAsyncInvoke();
    }

    [Fact]
    public async Task Dispose_DetachesTheScript()
    {
        // Arrange
        var cut = TestContext.Render<TwOtp>();

        // Act
        await cut.Instance.DisposeAsync();

        // Assert
        TestContext.JSInterop.VerifyInvoke("twOtp.detach");
    }

    #endregion
}
