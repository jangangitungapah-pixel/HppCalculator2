namespace DonutCalculatorApp.Client.Helpers;

public static class StringHelper
{
    public static string ToSentenceCase(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmedValue = value.Trim();
        if (trimmedValue.Length == 1)
        {
            return trimmedValue.ToUpperInvariant();
        }

        return string.Concat(
            char.ToUpperInvariant(trimmedValue[0]),
            trimmedValue[1..].ToLowerInvariant());
    }
}
