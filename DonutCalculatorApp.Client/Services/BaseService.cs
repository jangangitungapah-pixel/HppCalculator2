using DonutCalculatorApp.Shared.DTOs;

namespace DonutCalculatorApp.Client.Services;

public class BaseService : IBaseService
{
    private readonly IBaseApiClient _baseApiClient;

    public BaseService(IBaseApiClient baseApiClient)
    {
        _baseApiClient = baseApiClient;
    }

    public Task<ApiResponse<TResponse>> GetAsync<TResponse>(
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        return _baseApiClient.GetAsync<TResponse>(requestUri, cancellationToken);
    }

    public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string requestUri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        return _baseApiClient.PostAsync<TRequest, TResponse>(
            requestUri,
            request,
            cancellationToken);
    }
}
