namespace Order.Application.Common;

public static class OrderCacheKeys
{
    public static string UserOrders(int userId)
        => $"orders:user:{userId}";
}