namespace OrderManagement.Shared.Result;

public sealed record Error(string Message)
{
    public static readonly Error None = new Error(string.Empty);
}