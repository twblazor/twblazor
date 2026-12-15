// Copyright (c) 2025 Jack Shuter @ TwBlazor - twblazor.com
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace TwBlazor.Enums;

/// <summary>
/// Represents the characters a one-time code input accepts in each of its slots.
/// </summary>
public enum OtpCharacters
{
    /// <summary>
    /// The digits 0 to 9. Digits from other scripts, such as Arabic-Indic or Devanagari digits, are converted to
    /// 0 to 9 as they are typed. Phones show a number pad.
    /// </summary>
    Digits,

    /// <summary>
    /// The letters A to Z, in upper or lower case.
    /// </summary>
    Letters,

    /// <summary>
    /// The digits 0 to 9 and the letters A to Z, in upper or lower case.
    /// </summary>
    Alphanumeric
}
