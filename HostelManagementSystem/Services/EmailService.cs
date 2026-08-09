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

        public bool SendEmail(
            string toEmail,
            string subject,
            string body)
        {
            try
            {
                var emailAddress =
                    _configuration["EmailSettings:Email"];

                var password =
                    _configuration["EmailSettings:Password"];

                var host =
                    _configuration["EmailSettings:Host"];

                var portString =
                    _configuration["EmailSettings:Port"];

                if (string.IsNullOrWhiteSpace(emailAddress))
                {
                    Console.WriteLine(
                        "EMAIL ERROR: Email address is missing.");

                    return false;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine(
                        "EMAIL ERROR: Email password is missing.");

                    return false;
                }

                if (string.IsNullOrWhiteSpace(host))
                {
                    Console.WriteLine(
                        "EMAIL ERROR: SMTP host is missing.");

                    return false;
                }

                if (!int.TryParse(portString, out int port))
                {
                    Console.WriteLine(
                        "EMAIL ERROR: Invalid SMTP port.");

                    return false;
                }

                var email = new MimeMessage();

                email.From.Add(
                    new MailboxAddress(
                        "HostelHub Admin",
                        emailAddress
                    )
                );

                email.To.Add(
                    MailboxAddress.Parse(toEmail)
                );

                email.Subject = subject;

                email.Body = new TextPart("html")
                {
                    Text = body
                };

                using var smtp = new SmtpClient();

                smtp.Connect(
                    host,
                    port,
                    SecureSocketOptions.StartTls
                );

                smtp.Authenticate(
                    emailAddress,
                    password
                );

                smtp.Send(email);

                smtp.Disconnect(true);

                Console.ForegroundColor =
                    ConsoleColor.Green;

                Console.WriteLine(
                    $"EMAIL SENT SUCCESSFULLY -> {toEmail}");

                Console.ResetColor();

                return true;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor =
                    ConsoleColor.Red;

                Console.WriteLine(
                    "======================================");

                Console.WriteLine(
                    "EMAIL SENDING FAILED");

                Console.WriteLine(
                    $"To: {toEmail}");

                Console.WriteLine(
                    $"Error: {ex.Message}");

                Console.WriteLine(
                    "======================================");

                Console.ResetColor();

                return false;
            }
        }
    }
}