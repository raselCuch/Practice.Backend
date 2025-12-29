namespace Practice.Api.Responses;

public class ApiResponse
{
    public bool IsSuccess { get; init; }
    public object? Data { get; init; }
    public ApiError? Error { get; init; }

    public static ApiResponse Success(object? data)
        => new()
        {
            IsSuccess = true,
            Data = data,
            Error = null
        };

    public static ApiResponse Fail(string message)
        => new()
        {
            IsSuccess = false,
            Data = null,
            Error = new ApiError(400, message)
        };
}

public record ApiError(int Code, string Message);
