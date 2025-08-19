namespace RealEstate.Application.Common.Responses;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public ApiError? Error { get; set; }

    public static ApiResponse<T> Ok(T data) => new ApiResponse<T>
    {
        Success = true,
        Data = data
    };

    public static ApiResponse<T> Fail(string errorCode, string message) => new ApiResponse<T>
    {
        Success = false,
        Error = new ApiError(errorCode, message)
    };
}

public class ApiError
{
    public string ErrorCode { get; set; }
    public string Message { get; set; }

    public ApiError(string errorCode, string message)
    {
        ErrorCode = errorCode;
        Message = message;
    }
}