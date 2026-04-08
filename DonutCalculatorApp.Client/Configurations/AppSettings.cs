namespace DonutCalculatorApp.Client.Configurations;

public sealed class AppSettings
{
    public const string SectionName = "AppSettings";

    public string ApplicationName { get; set; } = string.Empty;

    public string EnvironmentName { get; set; } = string.Empty;

    public ApiSettings Api { get; set; } = new();

    public UserInterfaceSettings UserInterface { get; set; } = new();

    public static void Validate(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (string.IsNullOrWhiteSpace(settings.ApplicationName))
        {
            throw new InvalidOperationException("AppSettings:ApplicationName must be configured.");
        }

        if (string.IsNullOrWhiteSpace(settings.Api.BaseUrl))
        {
            throw new InvalidOperationException("AppSettings:Api:BaseUrl must be configured.");
        }

        if (!Uri.TryCreate(settings.Api.BaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException("AppSettings:Api:BaseUrl must be a valid absolute URI.");
        }

        if (settings.Api.TimeoutInSeconds <= 0)
        {
            throw new InvalidOperationException("AppSettings:Api:TimeoutInSeconds must be greater than zero.");
        }
    }
}

public sealed class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;

    public int TimeoutInSeconds { get; set; } = 30;
}

public sealed class UserInterfaceSettings
{
    public string DefaultCulture { get; set; } = "id-ID";

    public string DateFormat { get; set; } = "dd MMMM yyyy";
}
