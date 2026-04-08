using DonutCalculatorApp.Client.Configurations;

namespace DonutCalculatorApp.Client.Extensions;

public static class HttpClientExtensions
{
    public static void ApplyDefaultHeaders(
        this HttpClient httpClient,
        AppSettings appSettings)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(appSettings);

        if (httpClient.DefaultRequestHeaders.Contains("Accept-Language"))
        {
            httpClient.DefaultRequestHeaders.Remove("Accept-Language");
        }

        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
            "Accept-Language",
            appSettings.UserInterface.DefaultCulture);
    }
}
