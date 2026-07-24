using HostelManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Services
{
    public class PaymentReminderService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public PaymentReminderService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Payment Reminder Service Started...");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var emailService = scope.ServiceProvider
                    .GetRequiredService<EmailService>();

                Console.WriteLine("Checking Residents...");

                var residents = await context.Residents
                    .Include(r => r.Hostel)
                    .ToListAsync();

                foreach (var resident in residents)
                {
                    if (string.IsNullOrEmpty(resident.Email))
                        continue;

                    int days =
                        (resident.NextPaymentDate.Date - DateTime.Today).Days;

                    // 5 Days Before
                    if (days == 5 && !resident.RentPaid)
                    {
                        emailService.SendEmail(
                            resident.Email,
                            "Rent Reminder",
                            $@"
<h2>HostelHub</h2>

<p>Hello <b>{resident.FullName}</b>,</p>

<p>Your rent is due in 5 days.</p>

<p>
Due Date :
<b>{resident.NextPaymentDate:dd-MM-yyyy}</b>
</p>

<p>Please pay before the due date.</p>

<p>Thank You</p>
");

                        Console.WriteLine("Reminder Sent : " + resident.Email);
                    }

                    // Overdue

                    if (days < 0 && !resident.RentPaid)
                    {
                        emailService.SendEmail(
                            resident.Email,
                            "Payment Overdue",
                            $@"
<h2>HostelHub</h2>

<p>Hello <b>{resident.FullName}</b>,</p>

<p style='color:red'>
Your payment is overdue.
</p>

<p>
Due Date :
<b>{resident.NextPaymentDate:dd-MM-yyyy}</b>
</p>

<p>Please pay immediately.</p>

<p>Thank You</p>
");

                        Console.WriteLine("Overdue Mail Sent : " + resident.Email);
                    }
                }

                // Change to 24 hours after testing
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}