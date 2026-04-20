namespace Application
{
    public class ServiceBusSettings
    {
        public string ConnectionString { get; set; }
        public string TopicName { get; set; }
        public string ProductCreatedEventSubscription { get; set; }
        public string ProductDeletedEventSubscription { get; set; }
        public int RetryInMilliseconds { get; set; }
    }
}
