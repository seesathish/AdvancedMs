namespace Application.Common.Services
{
    public interface IEventPublisher
    {
        Task PublishAync<T>(T @event, CancellationToken cancellation = default) where T : class;
    }
}
