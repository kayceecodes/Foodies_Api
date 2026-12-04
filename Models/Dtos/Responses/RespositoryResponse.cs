using System.Net;

namespace foodies_api.Models.Dtos.Responses;

public class RepositoryResponse<T>
{
    public bool Success { get; init; }
    public HttpStatusCode StatusCode { get; init; } = HttpStatusCode.OK;
    public T? Data { get; init; }
    public string? Message { get; init; }
    public List<string> Errors { get; init; } = [];

    public static RepositoryResponse<T> Pass(T data, string? message = null)
    {
        return new RepositoryResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static RepositoryResponse<T> Unavailable(string message)
    {
        return new RepositoryResponse<T>
        {
            Success = false,
            StatusCode = HttpStatusCode.Conflict,
            Data = default,
            Errors = [message]
        };
    }

    public static RepositoryResponse<T> NotFound(string message)
    {
        return new RepositoryResponse<T>
        {
            Success = false,
            StatusCode = HttpStatusCode.NotFound,
            Data = default,
            Errors = [message]
        };
    }

    public static RepositoryResponse<T> Fail(Exception exception)
    {
        return new RepositoryResponse<T>
        {
            Success = false,
            StatusCode = HttpStatusCode.InternalServerError,
            Data = default,
            Errors = [exception.Message]
        };
    }
}

public class RepositoryResponse
{
    public bool Success { get; init; }
    public HttpStatusCode StatusCode { get; init; } = HttpStatusCode.OK;
    public string? Message { get; init; }
    public List<string> Errors { get; init; } = [];

    public static RepositoryResponse Pass(string message)
    {
        return new RepositoryResponse
        {
            Success = true,
            Message = message
        };
    }

    public static RepositoryResponse NotFound(string message)
    {
        return new RepositoryResponse
        {
            Success = false,
            StatusCode = HttpStatusCode.NotFound,
            Errors = [message]
        };
    }

    public static RepositoryResponse Fail(Exception exception)
    {
        return new RepositoryResponse
        {
            Success = false,
            StatusCode = HttpStatusCode.InternalServerError,
            Errors = [exception.Message]
        };
    }
}
