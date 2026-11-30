namespace OrderManagement.Shared.Result;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string? message = null) =>
        new("NotFound", message ?? "The requested resource was not found.");

    public static Error BadRequest(string? message = null) =>
        new("BadRequest", message ?? "The request is invalid.");

    public static Error Unauthorized(string? message = null) =>
        new("Unauthorized", message ?? "User identification is required.");

    public static Error Forbidden(string? message = null) =>
        new("Forbidden", message ?? "You are not authorized to perform this action.");

    public static Error Conflict(string? message = null) =>
        new("Conflict", message ?? "A conflict occurred.");
}