namespace EventManagement.Application.Common;

public enum ErrorKind { None, Validation, NotFound, Forbidden, Conflict }

public class Result<T>
{
    public bool Succeeded { get; private init; }
    public T? Data { get; private init; }
    public string? Error { get; private init; }
    public ErrorKind Kind { get; private init; }

    public static Result<T> Ok(T data) => new() { Succeeded = true, Data = data };
    public static Result<T> Fail(ErrorKind kind, string error) => new() { Kind = kind, Error = error };
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
