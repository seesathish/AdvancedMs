namespace Application
{
    public class CacheSettings
    {
        public string DistinationUrl { get; set; }
        public string ApplicationName { get; set; }
        public int SlidingExpiration { get; set; }
        public bool BypassCache { get; set; }
    }
}
