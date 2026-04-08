namespace DonutCalculatorApp.Client.Helpers;

public static class DateHelper
{
    public static string FormatDate(
        DateTimeOffset value,
        string format,
        string cultureName)
    {
        var cultureInfo = new System.Globalization.CultureInfo(cultureName);
        return value.ToLocalTime().ToString(format, cultureInfo);
    }
}
