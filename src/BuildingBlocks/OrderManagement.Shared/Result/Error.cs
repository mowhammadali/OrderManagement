namespace OrderManagement.Shared.Result;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new Error(string.Empty, string.Empty);

    public static readonly Error NotFound =
        new("NotFound", "The requested resource was not found.");

    public static readonly Error BadRequest =
        new("BadRequest", "The request is invalid.");

    public static readonly Error Unauthorized =
        new("Unauthorized", "User identification is required.");

    public static readonly Error Forbidden =
        new("Forbidden", "You are not authorized to perform this action.");
}