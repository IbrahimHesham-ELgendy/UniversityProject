namespace University.API.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public object? Errors { get; set; }

    private ApiResponse() { }

    public static ApiResponse<T> Ok(T data, string? message = null)
        => new()
        {
            Success = true,
            Data = data,
            Message = message,
            Errors = null
        };

    public static ApiResponse<T> Fail(string message, object? errors = null)
        => new()
        {
            Success = false,
            Message = message,
            Data = default,
            Errors = errors
        };

    public static ApiResponse<T> Ok(string message)
        => new()
        {
            Success = true,
            Data = default,
            Message = message,
            Errors = null
        };
}
