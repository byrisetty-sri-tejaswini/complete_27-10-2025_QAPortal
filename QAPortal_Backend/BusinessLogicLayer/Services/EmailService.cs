using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Configuration;

namespace QAPortal_Backend.BusinessLogicLayer.Services{

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string username)
        {
            var apiKey = _config["SendGridSettings:ApiKey"];
            var fromEmail = _config["SendGridSettings:FromEmail"];
            var fromName = _config["SendGridSettings:FromName"];

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromEmail, fromName);
            var to = new EmailAddress(toEmail);
            var subject = "Welcome to Q&A Portal!";
            var htmlContent = $@"
            <h2>Hello {username}!</h2>
            <p>Welcome to <strong>Q&A Portal</strong> — your go-to platform for developer knowledge sharing.</p>
            <p>We're thrilled to have you on board!</p>
            <br/>
            <p>Happy coding!<br/>
            — The Q&A Portal Team</p>
        ";

            var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlContent);
            var response = await client.SendEmailAsync(msg);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"SendGrid failed with status: {response.StatusCode}");
            }
        }
    }
}