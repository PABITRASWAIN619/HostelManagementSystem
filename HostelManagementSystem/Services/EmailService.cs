using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace HostelManagementSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var email = new MimeMessage();

                email.From.Add(
                    new MailboxAddress(
                        "HostelHub Admin",
                        _configuration["EmailSettings:Email"]!
                    )
                );

                email.To.Add(MailboxAddress.Parse(toEmail));

                email.Subject = subject;

                email.Body = new TextPart("html")
                {
                    Text = body
                };

                using var smtp = new SmtpClient();

                smtp.Connect(
                    _configuration["EmailSettings:Host"]!,
                    int.Parse(_configuration["EmailSettings:Port"]!),
                    SecureSocketOptions.StartTls
                );

                smtp.Authenticate(
                    _configuration["EmailSettings:Email"]!,
                    _configuration["EmailSettings:Password"]!
                );

                smtp.Send(email);

                smtp.Disconnect(true);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Email sent successfully to {toEmail}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("=======================================");
                Console.WriteLine("EMAIL SENDING FAILED");
                Console.WriteLine(ex.Message);
                Console.WriteLine("=======================================");
                Console.ResetColor();
            }
        }
    }
}