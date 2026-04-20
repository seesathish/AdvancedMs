namespace Domain
{
    public class Notification
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
