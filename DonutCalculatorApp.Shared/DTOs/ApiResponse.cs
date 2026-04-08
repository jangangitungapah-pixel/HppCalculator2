using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.DTOs;

public sealed class ApiResponse<T>
{
    public bool IsSuccess { get; init; }

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public RequestStatus Status { get; init; } = RequestStatus.Unknown;

    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();

    public DateTimeOffset TimestampUtc { get; init; } = DateTimeOffset.UtcNow;

    public static ApiResponse<T> Success(
        T data,
        string message = "The request completed successfully.")
    {
        return new ApiResponse<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message,
            Status = RequestStatus.Success,
            Errors = Array.Empty<string>(),
            TimestampUtc = DateTimeOffset.UtcNow
        };
    }

    public static ApiResponse<T> Failure(
        string message,
        IEnumerable<string>? errors = null,
        RequestStatus status = RequestStatus.Failed)
    {
        return new ApiResponse<T>
        {
            IsSuccess = false,
            Data = default,
            Message = message,
            Status = status,
            Errors = errors?.ToArray() ?? Array.Empty<string>(),
            TimestampUtc = DateTimeOffset.UtcNow
        };
    }
}
