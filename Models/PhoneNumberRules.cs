namespace liidimittari.Models;

public static class PhoneNumberRules
{
    // Empty values are allowed; they are dropped before saving.
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        var trimmed = value.Trim();
        return trimmed.Any(char.IsAsciiDigit) &&
               trimmed.Select((c, index) => IsAllowed(c, index)).All(allowed => allowed);
    }

    public static string Sanitize(string? value) =>
        new((value ?? string.Empty)
            .Select((c, index) => (c, index))
            .Where(item => IsAllowed(item.c, item.index))
            .Select(item => item.c)
            .ToArray());

    private static bool IsAllowed(char c, int index) =>
        char.IsAsciiDigit(c) || c is ' ' or '(' or ')' or '-' || (c == '+' && index == 0);
}
