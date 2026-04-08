namespace DonutCalculatorApp.Shared.Enums;

public enum RequestStatus
{
    Unknown = 0,
    Success = 1,
    Failed = 2,
    ValidationError = 3,
    NotFound = 4,
    Unauthorized = 5,
    Timeout = 6
}
