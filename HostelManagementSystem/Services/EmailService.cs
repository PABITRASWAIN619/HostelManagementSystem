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

<<<<<<< HEAD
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

=======
        public void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                var email = new MimeMessage();

                email.From.Add(
                    new MailboxAddress(
                        "HostelHub Admin",
<<<<<<< HEAD
                        emailAddress
                    )
                );

                email.To.Add(
                    MailboxAddress.Parse(toEmail)
                );
=======
                        _configuration["EmailSettings:Email"]!
                    )
                );

                email.To.Add(MailboxAddress.Parse(toEmail));
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

                email.Subject = subject;

                email.Body = new TextPart("html")
                {
                    Text = body
                };

                using var smtp = new SmtpClient();

                smtp.Connect(
<<<<<<< HEAD
                    host,
                    port,
=======
                    _configuration["EmailSettings:Host"]!,
                    int.Parse(_configuration["EmailSettings:Port"]!),
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                    SecureSocketOptions.StartTls
                );

                smtp.Authenticate(
<<<<<<< HEAD
                    emailAddress,
                    password
=======
                    _configuration["EmailSettings:Email"]!,
                    _configuration["EmailSettings:Password"]!
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                );

                smtp.Send(email);

                smtp.Disconnect(true);

<<<<<<< HEAD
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
=======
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
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
            }
        }
    }
}