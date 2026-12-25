using System.Globalization;
using System.Numerics;

namespace RollModel.Desktop.ViewModels;

/// <summary>Reads whole numbers as typed, however large, so that the core judges their range.</summary>
internal static class WholeNumber
{
    /// <summary>Returns null if the text is blank or is not a whole number.</summary>
    public static BigInteger? Parse(string? text) =>
        BigInteger.TryParse(
            text,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
            CultureInfo.InvariantCulture,
            out BigInteger number)
            ? number
            : null;
}
