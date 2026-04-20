using Application;
using Application.Features.Notifications;
using Application.Features.Notifications.Commands;
using MediatR;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Infrastructure.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;
        private readonly ISender _sender;

        public EmailSender(IOptions<EmailSettings> settings, ISender sender)
        {
            _settings = settings.Value;
            _sender = sender;
        }

        public async Task SendEmailAsync<T>(T messageObject, string title, List<string> toEmails, string subject) 
            where T : class
        {
            var client = new SendGridClient(_settings.APIKey);
            var from = new EmailAddress(_settings.FromEmail, _settings.FromName);

            var tos = toEmails.Select(email => new EmailAddress(email)).ToList();

            var templatePath = Path
                .Combine(Directory.GetCurrentDirectory(), "Templates", "ProductCreatedEventTemplate.html");

            var htmlContent = File.ReadAllText(templatePath);

            foreach (var prop in typeof(T).GetProperties())
            {
                var placeHolder = $"{{{{{prop.Name}}}}}";
                var value = prop.GetValue(messageObject)?.ToString() ?? string.Empty;

                htmlContent = htmlContent.Replace(placeHolder, value);
            }

            htmlContent = htmlContent.Replace("{{Title}}", title);
            htmlContent = htmlContent.Replace("{{DateAdded}}", DateTime.Now.ToString("yyyy-MM-dd"));

            var msg = new SendGridMessage
            {
                From = from,
                Subject = subject,
                HtmlContent = htmlContent,
            };

            msg.AddTos(tos);

            var emailResponse = await client.SendEmailAsync(msg);

            await _sender.Send(new CreateNotificationCommand
            {
                CreateNotification = new()
                {
                    From = from.Email,
                    SentDate = DateTime.Now,
                    To = string.Join(",", toEmails),
                    IsSuccessful = emailResponse.IsSuccessStatusCode
                }
            });
        }
    }
}
