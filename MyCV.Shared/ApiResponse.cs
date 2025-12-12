using Microsoft.AspNetCore.Http;

namespace MyCV.Shared;

public class ApiResponse<T>
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Success(T data, string message = "Success", int statusCode = StatusCodes.Status200OK)
        => new() { Data = data, Message = message, StatusCode = statusCode };

    public static ApiResponse<T> Fail(string message, int statusCode = StatusCodes.Status400BadRequest, List<string>? errors = null)
        => new() { Message = message, StatusCode = statusCode, Errors = errors };
}

