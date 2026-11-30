using Microsoft.Extensions.DependencyInjection;
using Order.Application.Mapping;

namespace Order.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderApplication(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddAutoMapper(cfg => { },
            typeof(OrderProfile));

        return services;
    }
}