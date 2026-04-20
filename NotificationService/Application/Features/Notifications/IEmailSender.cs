namespace Application.Features.Notifications
{
    public interface IEmailSender
    {
        Task SendEmailAsync<T>(T messageObject, string title, List<string> toEmails, string subject) where T : class;
    }
}
