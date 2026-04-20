using Application.Common.Services;
using MassTransit;

namespace Infrastructure.Services
{
    public class EventPublisher : IEventPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public EventPublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task PublishAync<T>(T @event, CancellationToken cancellation = default) where T : class
        {
            await _publishEndpoint.Publish(@event, context => 
            { 
               context.Headers.Set("EventName", typeof(T).Name);
            }, cancellation);
        }
    }
}
