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

<<<<<<< HEAD
        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("Payment Reminder Service Started");
            Console.WriteLine("======================================");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope =
                        _scopeFactory.CreateScope();

                    var context =
                        scope.ServiceProvider
                            .GetRequiredService<ApplicationDbContext>();

                    var emailService =
                        scope.ServiceProvider
                            .GetRequiredService<EmailService>();

                    Console.WriteLine(
                        $"Checking residents at {DateTime.Now}");

                    var residents =
                        await context.Residents
                            .ToListAsync(stoppingToken);

                    foreach (var resident in residents)
                    {
                        // ==============================
                        // EMAIL CHECK
                        // ==============================

                        if (string.IsNullOrWhiteSpace(resident.Email))
                        {
                            continue;
                        }

                        if (!resident.EmailNotification)
                        {
                            continue;
                        }

                        // ==============================
                        // CALCULATE DAYS
                        // ==============================

                        int days =
                            (resident.NextPaymentDate.Date -
                             DateTime.Today).Days;

                        Console.WriteLine(
                            $"{resident.FullName} | " +
                            $"Payment: {resident.NextPaymentDate:dd-MM-yyyy} | " +
                            $"Days: {days}");

                        // ==================================================
                        // 5 DAY WARNING
                        // ==================================================

                        if (days == 5 &&
                            !resident.RentPaid)
                        {
                            // Already sent for this payment cycle?
                            bool alreadySent =
                                resident.RentReminderSentDate.HasValue &&
                                resident.RentReminderSentDate.Value.Date ==
                                resident.NextPaymentDate.Date;

                            if (!alreadySent)
                            {
                                string body = $@"
<html>
<body style='font-family:Arial,sans-serif;'>

<h2 style='color:#f39c12;'>
    HostelHub Rent Reminder
</h2>

<p>Dear <b>{resident.FullName}</b>,</p>

<p>
This is a friendly reminder that your monthly hostel rent
is due in <b>5 days</b>.
</p>

<table style='border-collapse:collapse;'>
<tr>
<td style='padding:8px;'><b>Monthly Rent</b></td>
<td style='padding:8px;'>₹ {resident.MonthlyRent}</td>
</tr>

<tr>
<td style='padding:8px;'><b>Payment Date</b></td>
<td style='padding:8px;'>
{resident.NextPaymentDate:dd-MM-yyyy}
</td>
</tr>

<tr>
<td style='padding:8px;'><b>Days Remaining</b></td>
<td style='padding:8px;'>5 Days</td>
</tr>
</table>

<p style='color:#f39c12;'>
⚠ Please make your payment on time.
</p>

<p>
Thank you for staying with HostelHub.
</p>

<hr>

<p>
<b>HostelHub</b><br>
Smart Hostel Management System
</p>

</body>
</html>";

                                emailService.SendEmail(
                                    resident.Email,
                                    "⚠ Rent Payment Reminder - 5 Days Remaining",
                                    body
                                );

                                // IMPORTANT
                                // Save the payment date, not today's date.
                                resident.RentReminderSentDate =
                                    resident.NextPaymentDate;

                                await context.SaveChangesAsync(
                                    stoppingToken);

                                Console.WriteLine(
                                    $"5-Day Reminder Sent: {resident.Email}");
                            }
                        }

                        // ==================================================
                        // OVERDUE
                        // ==================================================

                        if (days < 0 &&
                            !resident.RentPaid)
                        {
                            bool alreadySent =
                                resident.OverdueReminderSentDate.HasValue &&
                                resident.OverdueReminderSentDate.Value.Date ==
                                resident.NextPaymentDate.Date;

                            if (!alreadySent)
                            {
                                int overdueDays = Math.Abs(days);

                                string body = $@"
<html>
<body style='font-family:Arial,sans-serif;'>

<h2 style='color:#dc3545;'>
    HostelHub Payment Overdue
</h2>

<p>Dear <b>{resident.FullName}</b>,</p>

<p>
Your hostel rent payment is currently
<b>overdue by {overdueDays} day(s)</b>.
</p>

<table style='border-collapse:collapse;'>

<tr>
<td style='padding:8px;'>
<b>Monthly Rent</b>
</td>

<td style='padding:8px;'>
₹ {resident.MonthlyRent}
</td>
</tr>

<tr>
<td style='padding:8px;'>
<b>Payment Date</b>
</td>

<td style='padding:8px;'>
{resident.NextPaymentDate:dd-MM-yyyy}
</td>
</tr>

<tr>
<td style='padding:8px;'>
<b>Overdue Days</b>
</td>

<td style='padding:8px;'>
{overdueDays}
</td>
</tr>

</table>

<p style='color:#dc3545;'>
❌ Please contact the hostel administration
and complete your payment as soon as possible.
</p>

<hr>

<p>
<b>HostelHub</b><br>
Smart Hostel Management System
</p>

</body>
</html>";

                                emailService.SendEmail(
                                    resident.Email,
                                    "❌ Hostel Rent Payment Overdue",
                                    body
                                );

                                resident.OverdueReminderSentDate =
                                    resident.NextPaymentDate;

                                await context.SaveChangesAsync(
                                    stoppingToken);

                                Console.WriteLine(
                                    $"Overdue Email Sent: {resident.Email}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "======================================");

                    Console.WriteLine(
                        "PAYMENT REMINDER SERVICE ERROR");

                    Console.WriteLine(ex.Message);

                    Console.WriteLine(
                        "======================================");
                }

                // ==========================================
                // TESTING
                // Check every 30 seconds
                // ==========================================

                await Task.Delay(
                    TimeSpan.FromSeconds(30),
                    stoppingToken);
=======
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
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
            }
        }
    }
}