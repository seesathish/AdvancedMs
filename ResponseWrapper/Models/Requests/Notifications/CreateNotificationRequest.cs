namespace ResponseWrapperLib.Models.Requests.Notifications
{
    public class CreateNotificationRequest
    {
        public string From { get; set; }
        public string To { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
