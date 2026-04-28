using System.Globalization;
using System.Text.RegularExpressions;

namespace BrgyAQMS.Helpers;

public static class ValidationHelper
{
    private static readonly Regex PhpMobile = new Regex("^09\\d{9}$", RegexOptions.Compiled);

    public static bool IsValidPhilippineMobile(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            return false;
        number = number.Trim();
        return PhpMobile.IsMatch(number);
    }

    public static string ToTitleCaseName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        var lower = name.ToLowerInvariant();
        // Collapse multiple whitespace and trim
        var cleaned = Regex.Replace(lower, "\\s+", " ").Trim();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(cleaned);
    }
}
