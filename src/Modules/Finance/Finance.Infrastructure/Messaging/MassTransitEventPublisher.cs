using Finance.Application.Abstractions.Messaging;
using MassTransit;

namespace Finance.Infrastructure.Messaging;

public class MassTransitEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishAsync<TEvent>(
        TEvent message,
        CancellationToken cancellationToken = default)
        where TEvent : class
    {
        await _publishEndpoint.Publish(message, cancellationToken);
    }
}