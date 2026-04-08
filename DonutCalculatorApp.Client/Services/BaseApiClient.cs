using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DonutCalculatorApp.Shared.DTOs;
using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Client.Services;

public sealed class BaseApiClient : IBaseApiClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<BaseApiClient> _logger;

    public BaseApiClient(
        HttpClient httpClient,
        ILogger<BaseApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<ApiResponse<TResponse>> GetAsync<TResponse>(
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
        return SendAsync<TResponse>(requestMessage, cancellationToken);
    }

    public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string requestUri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = JsonContent.Create(request, options: SerializerOptions)
        };

        return SendAsync<TResponse>(requestMessage, cancellationToken);
    }

    private async Task<ApiResponse<TResponse>> SendAsync<TResponse>(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(requestMessage, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogWarning(
                    "HTTP request failed. Method: {Method}, Uri: {Uri}, StatusCode: {StatusCode}, Body: {ResponseBody}",
                    requestMessage.Method.Method,
                    requestMessage.RequestUri,
                    (int)response.StatusCode,
                    errorBody);

                return ApiResponse<TResponse>.Failure(
                    $"The request to '{requestMessage.RequestUri}' failed.",
                    ExtractErrors(errorBody, response.StatusCode),
                    MapStatus(response.StatusCode));
            }

            if (typeof(TResponse) == typeof(string))
            {
                var stringResult = await response.Content.ReadAsStringAsync(cancellationToken);
                return ApiResponse<TResponse>.Success((TResponse)(object)stringResult);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(
                SerializerOptions,
                cancellationToken);

            if (result is null)
            {
                return ApiResponse<TResponse>.Failure(
                    "The response body was empty.",
                    status: RequestStatus.Failed);
            }

            return ApiResponse<TResponse>.Success(result);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(exception, "HTTP request timed out.");
            return ApiResponse<TResponse>.Failure(
                "The request timed out.",
                new[] { exception.Message },
                RequestStatus.Timeout);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "HTTP request failed.");
            return ApiResponse<TResponse>.Failure(
                "The request could not be completed.",
                new[] { exception.Message },
                RequestStatus.Failed);
        }
        catch (NotSupportedException exception)
        {
            _logger.LogError(exception, "The response content type is not supported.");
            return ApiResponse<TResponse>.Failure(
                "The response content type is not supported.",
                new[] { exception.Message },
                RequestStatus.Failed);
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "The response body could not be parsed.");
            return ApiResponse<TResponse>.Failure(
                "The response body could not be parsed.",
                new[] { exception.Message },
                RequestStatus.Failed);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unexpected error occurred while processing the request.");
            return ApiResponse<TResponse>.Failure(
                "An unexpected error occurred while processing the request.",
                new[] { exception.Message },
                RequestStatus.Failed);
        }
    }

    private static RequestStatus MapStatus(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => RequestStatus.ValidationError,
            HttpStatusCode.NotFound => RequestStatus.NotFound,
            HttpStatusCode.Unauthorized => RequestStatus.Unauthorized,
            _ => RequestStatus.Failed
        };
    }

    private static IReadOnlyCollection<string> ExtractErrors(string responseBody, HttpStatusCode statusCode)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return new[] { $"HTTP {(int)statusCode} {statusCode}." };
        }

        return new[] { responseBody.Trim() };
    }
}
