using System;

namespace Domain.Responses;

public class Result<T>
{
   public T? Data { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public List<string>? Errors { get; set; }
    public static Result<T> Success(T data, int statusCode = 200, string message = "Success")
    {
        return new Result<T>
        {
            Data = data,
            IsSuccess = true,
            StatusCode = statusCode,
            Message = message
        };
    }

    public static Result<T> Failure(string message, int statusCode = 400, List<string>? errors = null)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors
        };
    }
}
