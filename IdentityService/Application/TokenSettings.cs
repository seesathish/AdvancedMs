namespace Application
{
    public class TokenSettings
    {
        public string Secret { get; set; }
        public int TokenExpiryInMunites { get; set; }
        public int RefreshTokenExpiryInDays { get; set; }
    }
}
