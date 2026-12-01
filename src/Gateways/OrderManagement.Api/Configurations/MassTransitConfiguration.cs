using Finance.Infrastructure.Messaging;
using MassTransit;
using Order.Infrastructure.Messaging;

namespace OrderManagement.Api.Configurations;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<OrderConfirmedConsumer>();
            x.AddConsumer<PaymentCreatedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitConfig = configuration.GetSection("RabbitMQ");

                cfg.Host(
                    rabbitConfig["Host"],
                    ushort.Parse(rabbitConfig["Port"]!),
                    rabbitConfig["VirtualHost"],
                    h =>
                    {
                        h.Username(rabbitConfig["Username"]!);
                        h.Password(rabbitConfig["Password"]!);
                    });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}