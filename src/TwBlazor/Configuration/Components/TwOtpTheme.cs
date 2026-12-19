// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Diagnostics.CodeAnalysis;

namespace TwBlazor.Configuration.Components;

/// <summary>
/// Theme configuration for one-time code inputs (<see cref="TwBlazor.Components.TwOtp"/>).
/// Override any property to customize one-time code styles globally.
/// </summary>
/// <remarks>
/// The code is typed into a single native text input laid over a row of decorative slots. The slot that the next
/// character goes into is marked with a <c>data-active</c> attribute by the component's script: <c>caret</c> while
/// it is empty and waiting for a character, <c>char</c> while its character is selected and typing replaces it.
/// </remarks>
[ExcludeFromCodeCoverage]
public class TwOtpTheme
{
    /// <summary>
    /// Gets or sets the classes for the element that holds the slots and the native input laid over them.
    /// </summary>
    public required string Field { get; set; }

    /// <summary>
    /// Gets or sets the classes for the row of slots. The row is hidden from assistive technology, which reads the
    /// native input instead.
    /// </summary>
    public required string Slots { get; set; }

    /// <summary>
    /// Gets or sets the classes for each slot, which shows one character of the code.
    /// </summary>
    /// <remarks>
    /// Must name the <c>group/otp-slot</c> group, since <see cref="Caret"/> is shown through it.
    /// </remarks>
    public required string Slot { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Slot"/> while the input has focus and the slot is the one being
    /// typed into, through its <c>data-active</c> attribute. This is the input's focus indicator.
    /// </summary>
    public required string SlotActive { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Slot"/> once it holds a character.
    /// </summary>
    public required string SlotFilled { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Slot"/> while the input is invalid.
    /// </summary>
    public required string SlotInvalid { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Slot"/> while the input is read-only.
    /// </summary>
    public required string SlotReadOnly { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Field"/> while the input is read-only, to draw its keyboard
    /// focus ring around the whole code.
    /// </summary>
    /// <remarks>
    /// A read-only code marks no slot, since nothing can be typed into one. The ring uses <c>:focus-visible</c>, so
    /// it shows when the field is reached with Tab but not when it is clicked.
    /// </remarks>
    public required string ReadOnlyFocusRing { get; set; }

    /// <summary>
    /// Gets or sets the classes for the character shown in a slot.
    /// </summary>
    public required string Character { get; set; }

    /// <summary>
    /// Gets or sets the classes for the blinking caret drawn in the empty slot that the next character goes into.
    /// It stays hidden until its slot is marked <c>data-active="caret"</c>, and stops blinking for users who ask
    /// their system for reduced motion.
    /// </summary>
    public required string Caret { get; set; }

    /// <summary>
    /// Gets or sets the classes for the decorative mark drawn between groups of slots.
    /// </summary>
    public required string Separator { get; set; }

    /// <summary>
    /// Gets or sets the classes for the native text input. It covers the slots so a tap or click anywhere on them
    /// focuses it, and its own text, caret and selection are transparent so only the slots show.
    /// </summary>
    public required string Input { get; set; }

    /// <summary>
    /// Gets or sets the classes for the visually hidden text that tells assistive technology how long the code is.
    /// </summary>
    public required string Hint { get; set; }

    /// <summary>
    /// Gets or sets the classes added to <see cref="Field"/> when the input is disabled.
    /// </summary>
    public required string Disabled { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Sm"/>.
    /// </summary>
    public required string Small { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Md"/>.
    /// </summary>
    public required string Medium { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Lg"/>.
    /// </summary>
    public required string Large { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Sm"/> when the slots are
    /// <see cref="TwBlazor.Enums.Rounded.Full"/>. The slots are square, so the rounding draws a circle rather than
    /// an oval.
    /// </summary>
    public required string SmallRound { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Md"/> when the slots are
    /// <see cref="TwBlazor.Enums.Rounded.Full"/>. The slots are square, so the rounding draws a circle rather than
    /// an oval.
    /// </summary>
    public required string MediumRound { get; set; }

    /// <summary>
    /// Gets or sets the slot size and text classes for <see cref="TwBlazor.Enums.Size.Lg"/> when the slots are
    /// <see cref="TwBlazor.Enums.Rounded.Full"/>. The slots are square, so the rounding draws a circle rather than
    /// an oval.
    /// </summary>
    public required string LargeRound { get; set; }
}
