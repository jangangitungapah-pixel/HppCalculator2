using System.Net.Http.Headers;
using DonutCalculatorApp.Client.Configurations;
using DonutCalculatorApp.Client.Services;
using DonutCalculatorApp.Client.State;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using MudBlazor;
using MudBlazor.Services;

namespace DonutCalculatorApp.Client.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMudServices(configuration =>
        {
            configuration.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
            configuration.SnackbarConfiguration.PreventDuplicates = false;
            configuration.SnackbarConfiguration.NewestOnTop = true;
            configuration.SnackbarConfiguration.ShowCloseIcon = true;
            configuration.SnackbarConfiguration.VisibleStateDuration = 3500;
        });

        services.TryAddScoped<AppState>();
        services.TryAddScoped<IBaseApiClient, BaseApiClient>();
        services.TryAddScoped<IBaseService, BaseService>();
        services.TryAddScoped<INotificationService, NotificationService>();

        services.TryAddScoped(serviceProvider =>
        {
            var appSettings = serviceProvider.GetRequiredService<IOptions<AppSettings>>().Value;

            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(appSettings.Api.BaseUrl),
                Timeout = TimeSpan.FromSeconds(appSettings.Api.TimeoutInSeconds)
            };

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.ApplyDefaultHeaders(appSettings);

            return httpClient;
        });

        return services;
    }
}
