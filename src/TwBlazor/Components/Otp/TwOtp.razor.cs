// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Linq.Expressions;
using System.Text;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;
using TwBlazor.Localization;
using TwBlazor.Utilities;

namespace TwBlazor.Components;

/// <summary>
/// Represents a one-time code input, such as a verification code sent by text message or email, shown as a row of
/// slots with one character in each.
/// </summary>
/// <remarks>
/// <para>
/// The code is typed into a single native text input laid over the slots, so it is one Tab stop and screen readers
/// announce one field. Paste, the phone's "from Messages" code suggestion (<c>autocomplete="one-time-code"</c>) and
/// password managers all fill every slot at once. The slots themselves are decorative.
/// </para>
/// <para>
/// Characters that <see cref="Characters"/> does not allow are dropped as they are typed or pasted, so pasting
/// "123 456" or "123-456" fills a six-digit code. Typing moves to the next slot, Backspace steps back, and clicking
/// a filled slot or moving onto it with the arrow keys selects its character so typing replaces it.
/// </para>
/// </remarks>
public partial class TwOtp : TwBlazorInputComponentBase
{
    private TwOtpTheme theme => options.Theme.Components.Require<TwOtpTheme>();

    [Inject] private IJSRuntime jsRuntime { get; set; } = null!;

    /// <summary>
    /// Gets or sets the code. Characters that <see cref="Characters"/> does not allow are not shown, and only the
    /// first <see cref="Length"/> characters are.
    /// </summary>
    [Parameter] public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the callback that is invoked whenever the user changes the code.
    /// </summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the expression that identifies the bound value. Set automatically by <c>@bind-Value</c>, it
    /// lets an enclosing <see cref="EditForm"/> or <see cref="TwForm"/> validate the property the field edits.
    /// </summary>
    [Parameter] public Expression<Func<string>>? ValueExpression { get; set; }

    /// <summary>
    /// Gets or sets the callback that is invoked with the code when the user fills its last slot, by typing, pasting
    /// or autofill. Use it to submit the code without making the user press a button.
    /// </summary>
    [Parameter] public EventCallback<string> OnComplete { get; set; }

    /// <summary>
    /// Gets or sets the number of characters in the code, which is also the number of slots. Defaults to 6.
    /// Values below 1 are treated as 1.
    /// </summary>
    [Parameter] public int Length { get; set; } = 6;

    /// <summary>
    /// Gets or sets the characters the code is made of. Defaults to <see cref="OtpCharacters.Digits"/>, which also
    /// brings up a number pad on phones.
    /// </summary>
    [Parameter] public OtpCharacters Characters { get; set; } = OtpCharacters.Digits;

    /// <summary>
    /// Gets or sets how many slots make up a group. Groups are split by a short dash, so 3 shows a six-digit code
    /// as two groups of three. Defaults to 0, which shows the slots in a single group.
    /// </summary>
    [Parameter] public int GroupSize { get; set; }

    /// <summary>
    /// Gets or sets whether each character is shown as a dot, as for a PIN. The native input becomes a password
    /// field, so the code is not read aloud either.
    /// </summary>
    [Parameter] public bool Masked { get; set; }

    /// <summary>
    /// Gets or sets the size of the slots. Defaults to <see cref="Size.Md"/>, whose slots are 44 pixels wide to
    /// suit fingers on a touch screen.
    /// </summary>
    [Parameter] public Size Size { get; set; } = Size.Md;

    /// <summary>
    /// Gets or sets the input's <c>autocomplete</c> attribute. Defaults to <c>one-time-code</c>, which lets phones
    /// offer a code they have just received and password managers fill a stored one.
    /// </summary>
    [Parameter] public string AutoComplete { get; set; } = "one-time-code";

    /// <summary>
    /// Gets or sets the name of the input, submitted with a form.
    /// </summary>
    [Parameter] public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the input must be filled in before its form is submitted.
    /// </summary>
    [Parameter] public bool Required { get; set; }

    /// <summary>
    /// Gets or sets whether the input takes focus as soon as it is shown, which suits a page whose only purpose is
    /// to enter the code.
    /// </summary>
    [Parameter] public bool AutoFocus { get; set; }

    private ElementReference inputRef;

    /// <summary>
    /// The code as it is shown: <see cref="Value"/> with the characters that are not allowed dropped.
    /// </summary>
    private string text = string.Empty;

    /// <summary>
    /// The last <see cref="Value"/> received, so a value set from outside is told apart from one the user typed.
    /// </summary>
    private string? receivedValue;

    /// <summary>
    /// The length and characters <see cref="text"/> was last filtered with, so it is filtered again when they change.
    /// </summary>
    private (int Length, OtpCharacters Characters) filteredWith;

    private bool jsAttached;
    private bool syncPending;
    private int attachedLength;
    private OtpCharacters attachedCharacters;

    private int slotCount => Math.Max(Length, 1);

    private bool hasLabel => !string.IsNullOrWhiteSpace(Label);

    private string labelId => string.IsNullOrEmpty(LabelId) ? $"{Id}-label" : LabelId;

    private string hintId => $"{Id}-hint";

    private string? describedBy => errorId is null ? hintId : $"{hintId} {errorId}";

    /// <summary>
    /// Gets the input's own accessible name, used when neither a visible label nor
    /// <see cref="TwBlazorComponentBase.AriaLabelledBy"/> names it.
    /// </summary>
    private string? inputAriaLabel
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(AriaLabel))
                return AriaLabel;

            return hasLabel || !string.IsNullOrEmpty(AriaLabelledBy) ? null : localizer[TwStrings.Otp_Label];
        }
    }

    private string hintText => localizer[Characters switch
    {
        OtpCharacters.Letters => TwStrings.Otp_LettersHint,
        OtpCharacters.Alphanumeric => TwStrings.Otp_CharactersHint,
        _ => TwStrings.Otp_DigitsHint
    }, slotCount];

    private string sizeClasses => (Size, effectiveRounded == Enums.Rounded.Full) switch
    {
        (Size.Sm, true) => theme.SmallRound,
        (Size.Sm, false) => theme.Small,
        (Size.Lg, true) => theme.LargeRound,
        (Size.Lg, false) => theme.Large,
        (_, true) => theme.MediumRound,
        _ => theme.Medium
    };

    private string fieldClasses => new ClassBuilder(theme.Field)
        .AddClass(theme.ReadOnlyFocusRing, ReadOnly && !Disabled)
        .AddClass(roundedBuilder.GetRounded(effectiveSurfaceRounded), ReadOnly && !Disabled)
        .AddClass(theme.Disabled, Disabled)
        .AddClass(Class)
        .Build();

    private string SlotClasses(int index) => new ClassBuilder(theme.Slot)
        .AddClass(sizeClasses)
        .AddClass(roundedBuilder.GetRounded(effectiveRounded))
        .AddClass(theme.SlotFilled, index < text.Length)
        .AddClass(theme.SlotReadOnly, ReadOnly)
        .AddClass(theme.SlotInvalid, fieldInvalid)
        .AddClass(theme.SlotActive)
        .Build();

    private bool StartsGroup(int index) => GroupSize > 0 && index > 0 && index % GroupSize == 0;

    private string DisplayCharacter(int index) => Masked ? "•" : text[index].ToString();

    /// <summary>
    /// Keeps the characters of <paramref name="value"/> that <paramref name="characters"/> allows, up to
    /// <paramref name="length"/> of them. Digits from other scripts, such as Arabic-Indic digits, become 0 to 9.
    /// </summary>
    /// <param name="value">The text to filter.</param>
    /// <param name="characters">The characters to keep.</param>
    /// <param name="length">The most characters to keep.</param>
    /// <returns>The filtered code.</returns>
    internal static string Filter(string? value, OtpCharacters characters, int length)
    {
        if (string.IsNullOrEmpty(value) || length < 1)
            return string.Empty;

        var code = new StringBuilder(Math.Min(value.Length, length));
        foreach (var character in value)
        {
            if (code.Length == length)
                break;

            var kept = Keep(character, characters);
            if (kept is not null)
                code.Append(kept.Value);
        }

        return code.ToString();
    }

    private static char? Keep(char character, OtpCharacters characters)
    {
        var allowsDigits = characters != OtpCharacters.Letters;
        var allowsLetters = characters != OtpCharacters.Digits;

        if (allowsDigits && char.IsDigit(character))
            return (char)('0' + (int)char.GetNumericValue(character));

        return allowsLetters && char.IsAsciiLetter(character) ? character : null;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (!string.Equals(Value, receivedValue, StringComparison.Ordinal) || filteredWith != (slotCount, Characters))
        {
            receivedValue = Value;
            filteredWith = (slotCount, Characters);
            text = Filter(Value, Characters, slotCount);
            syncPending = true;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        try
        {
            if (!jsAttached)
            {
                await jsRuntime.InvokeVoidAsync("twOtp.attach", inputRef, CharactersName(Characters), slotCount);
                jsAttached = true;

                if (AutoFocus && !Disabled)
                    await inputRef.FocusAsync();
            }
            else if (attachedLength != slotCount || attachedCharacters != Characters)
            {
                await jsRuntime.InvokeVoidAsync("twOtp.update", inputRef, CharactersName(Characters), slotCount);
            }
            else if (syncPending)
            {
                await jsRuntime.InvokeVoidAsync("twOtp.sync", inputRef);
            }

            attachedLength = slotCount;
            attachedCharacters = Characters;
            syncPending = false;
        }
        catch (JSDisconnectedException)
        {
            // The circuit disconnected before the script could run; nothing to attach.
        }
        catch (InvalidOperationException)
        {
            // JS interop is unavailable while prerendering; it is attached on the interactive render instead.
        }
    }

    private static string CharactersName(OtpCharacters characters) => characters switch
    {
        OtpCharacters.Letters => "letters",
        OtpCharacters.Alphanumeric => "alphanumeric",
        _ => "digits"
    };

    private async Task OnInputAsync(ChangeEventArgs args)
    {
        if (Disabled || ReadOnly)
            return;

        var code = Filter(args.Value?.ToString(), Characters, slotCount);
        if (string.Equals(code, text, StringComparison.Ordinal))
            return;

        text = code;
        receivedValue = code;
        Value = code;
        await ValueChanged.InvokeAsync(code);
        NotifyFieldChanged();

        if (code.Length == slotCount)
            await OnComplete.InvokeAsync(code);
    }

    /// <summary>
    /// Moves focus to the input.
    /// </summary>
    /// <returns>A task that completes once focus has been requested.</returns>
    public async Task FocusAsync() => await inputRef.FocusAsync();

    /// <summary>
    /// Empties every slot and tells the bound value, as if the user had deleted the code.
    /// </summary>
    /// <returns>A task that completes once the change has been reported.</returns>
    public async Task ClearAsync()
    {
        if (text.Length == 0)
            return;

        text = string.Empty;
        receivedValue = string.Empty;
        Value = string.Empty;
        syncPending = true;
        await ValueChanged.InvokeAsync(string.Empty);
        NotifyFieldChanged();
        StateHasChanged();
    }

    /// <inheritdoc />
    protected override FieldIdentifier? CreateFieldIdentifier() => ValueExpression is null ? null : FieldIdentifier.Create(ValueExpression);

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (jsAttached)
        {
            try
            {
                await jsRuntime.InvokeVoidAsync("twOtp.detach", inputRef);
            }
            catch (JSDisconnectedException)
            {
                // The circuit is gone, and the element with it.
            }
            catch (InvalidOperationException)
            {
                // JS interop is unavailable; there is nothing to detach.
            }
        }

        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
