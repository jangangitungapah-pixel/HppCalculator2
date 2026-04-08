using DonutCalculatorApp.Shared.DTOs;

namespace DonutCalculatorApp.Client.Services;

public interface IBaseApiClient
{
    Task<ApiResponse<TResponse>> GetAsync<TResponse>(
        string requestUri,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string requestUri,
        TRequest request,
        CancellationToken cancellationToken = default);
}
