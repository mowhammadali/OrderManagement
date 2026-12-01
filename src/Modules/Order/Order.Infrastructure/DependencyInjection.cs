using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Abstractions.Caching;
using Order.Application.Abstractions.Messaging;
using Order.Application.Abstractions.Persistence;
using Order.Infrastructure.Caching;
using Order.Infrastructure.Messaging;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Persistence.Repositories;

namespace Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("OrderConnection")));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration =
                configuration["Redis:Configuration"];

            options.InstanceName = "OrderManagement:";
        });

        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

        return services;
    }
}