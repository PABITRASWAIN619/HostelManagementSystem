using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
<<<<<<< HEAD
using HostelManagementSystem.Services;

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
<<<<<<< HEAD
        private readonly EmailService _emailService;

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public PaymentController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }


        // =========================================================
        // PAYMENT LIST
        // =========================================================

        [Authorize(Roles = "Owner")]
=======

        public PaymentController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================= PAYMENT LIST =================

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);

<<<<<<< HEAD
            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }

            var payments = _context.Payments
                .Include(p => p.Resident)
                    .ThenInclude(r => r!.Bed)
                        .ThenInclude(b => b!.Room)
                            .ThenInclude(r => r!.Hostel)
                .Where(p =>
                    p.Resident != null &&
                    p.Resident.Bed != null &&
                    p.Resident.Bed.Room != null &&
                    p.Resident.Bed.Room.Hostel != null &&
                    p.Resident.Bed.Room.Hostel.OwnerId == ownerId)
=======
            var payments = _context.Payments
                .Include(p => p.Resident)
                    .ThenInclude(r => r.Bed)
                        .ThenInclude(b => b.Room)
                            .ThenInclude(r => r.Hostel)
                .Where(p => p.Resident.Bed.Room.Hostel.OwnerId == ownerId)
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            return View(payments);
        }

<<<<<<< HEAD

        // =========================================================
        // CREATE PAYMENT - GET
        // =========================================================

        [HttpGet]
        [Authorize(Roles = "Owner")]
=======
        // ================= CREATE GET =================

        [HttpGet]
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public IActionResult Create()
        {
            LoadResidents();

<<<<<<< HEAD
            var payment = new Payment
=======
            Payment payment = new Payment
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
            {
                PaymentDate = DateTime.Today,
                PaymentMode = "Cash",
                Status = "Paid"
            };

            return View(payment);
        }

<<<<<<< HEAD

        // =========================================================
        // CREATE PAYMENT - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Owner")]
=======
        // ================= CREATE POST =================

        [HttpPost]
        [ValidateAntiForgeryToken]
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public IActionResult Create(Payment payment)
        {
            var ownerId = _userManager.GetUserId(User);

<<<<<<< HEAD
            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
            if (!ModelState.IsValid)
            {
                LoadResidents();
                return View(payment);
            }

            var resident = _context.Residents
                .Include(r => r.Bed)
<<<<<<< HEAD
                    .ThenInclude(b => b!.Room)
                        .ThenInclude(r => r!.Hostel)
                .FirstOrDefault(r =>
                    r.Id == payment.ResidentId &&
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed != null &&
                    r.Bed.Room != null &&
                    r.Bed.Room.Hostel != null &&
=======
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == payment.ResidentId &&
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
            {
<<<<<<< HEAD
                ModelState.AddModelError(
                    "",
                    "Resident not found or you do not have permission to collect this payment."
                );

                LoadResidents();

                return View(payment);
            }

            if (resident.Bed?.Room?.Hostel == null)
            {
                ModelState.AddModelError(
                    "",
                    "Resident hostel information is missing."
                );

                LoadResidents();

                return View(payment);
            }

            // =====================================================
            // PAYMENT DETAILS
            // =====================================================

            payment.HostelId = resident.Bed.Room.HostelId;

            payment.PaymentDate = DateTime.Now;

            if (string.IsNullOrWhiteSpace(payment.Status))
            {
                payment.Status = "Paid";
            }

            if (payment.Amount <= 0)
            {
                payment.Amount = resident.MonthlyRent;
            }

            // =====================================================
            // SAVE PAYMENT
            // =====================================================

            _context.Payments.Add(payment);

            // =====================================================
            // UPDATE RESIDENT
            // =====================================================

            resident.RentPaid = true;

            resident.NextPaymentDate =
                resident.NextPaymentDate.AddMonths(1);

            // =====================================================
            // RESET REMINDER FOR NEW PAYMENT CYCLE
            // =====================================================

            resident.RentReminderSentDate = null;

            resident.OverdueReminderSentDate = null;

            _context.SaveChanges();

            TempData["Success"] =
                $"Payment collected successfully from {resident.FullName}.";
=======
                ModelState.AddModelError("", "Resident not found.");

                LoadResidents();
                return View(payment);
            }

            payment.HostelId = resident.Bed.Room.HostelId;
            payment.PaymentDate = DateTime.Now;

            if (string.IsNullOrEmpty(payment.Status))
                payment.Status = "Paid";

            _context.Payments.Add(payment);

            resident.RentPaid = true;
            resident.NextPaymentDate =
                resident.NextPaymentDate.AddMonths(1);

            _context.SaveChanges();

            TempData["Success"] =
                "Payment collected successfully.";
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

            return RedirectToAction(nameof(Index));
        }

<<<<<<< HEAD

        // =========================================================
        // GET RESIDENT RENT
        // =========================================================

        [HttpGet]
        [Authorize(Roles = "Owner")]
=======
        // ================= GET RESIDENT RENT =================

        [HttpGet]
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public JsonResult GetResidentRent(int id)
        {
            var ownerId = _userManager.GetUserId(User);

<<<<<<< HEAD
            if (string.IsNullOrEmpty(ownerId))
            {
                return Json(0);
            }

            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b!.Room)
                        .ThenInclude(r => r!.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed != null &&
                    r.Bed.Room != null &&
                    r.Bed.Room.Hostel != null &&
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
            {
                return Json(0);
            }
=======
            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
                return Json(0);
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

            return Json(resident.MonthlyRent);
        }

<<<<<<< HEAD

        // =========================================================
        // LOAD RESIDENTS
        // =========================================================
=======
        // ================= LOAD RESIDENTS =================
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

        private void LoadResidents()
        {
            var ownerId = _userManager.GetUserId(User);

<<<<<<< HEAD
            if (string.IsNullOrEmpty(ownerId))
            {
                ViewBag.Residents =
                    new List<SelectListItem>();

                return;
            }

            ViewBag.Residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b!.Room)
                        .ThenInclude(rm => rm!.Hostel)
                .Where(r =>
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed != null &&
                    r.Bed.Room != null &&
                    r.Bed.Room.Hostel != null &&
=======
            ViewBag.Residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)
                .Where(r =>
                    r.IsActive &&
                    !r.IsBlocked &&
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                    r.Bed.Room.Hostel.OwnerId == ownerId)
                .OrderBy(r => r.FullName)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
<<<<<<< HEAD

                    Text =
                        r.FullName +
                        " | " +
                        (r.Bed!.Room!.Hostel!.HostelName ?? "") +
                        " | Room " +
                        r.Bed.Room.RoomNumber +
                        " | Bed " +
                        r.Bed.BedNumber
                })
                .ToList();
        }


        // =========================================================
        // COLLECT MONEY PAGE
        // =========================================================
=======
                    Text =
                        $"{r.FullName} | " +
                        $"{r.Bed.Room.Hostel.HostelName} | " +
                        $"Room {r.Bed.Room.RoomNumber} | " +
                        $"Bed {r.Bed.BedNumber}"
                })
                .ToList();
        }
        // ======================================
        // COLLECT MONEY
        // ======================================
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

        [Authorize(Roles = "Owner")]
        public IActionResult CollectMoney()
        {
            var ownerId = _userManager.GetUserId(User);

<<<<<<< HEAD
            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }

            var residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b!.Room)
                        .ThenInclude(rm => rm!.Hostel)
                .Where(r =>
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed != null &&
                    r.Bed.Room != null &&
                    r.Bed.Room.Hostel != null &&
                    r.Bed.Room.Hostel.OwnerId == ownerId)
=======
            var residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)
                .Where(r => r.Bed.Room.Hostel.OwnerId == ownerId)
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
                .OrderBy(r => r.FullName)
                .ToList();

            return View(residents);
        }
<<<<<<< HEAD


        // =========================================================
        // SEND WARNING EMAIL
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Owner")]
        public IActionResult SendWarningEmail(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }

            // =====================================================
            // FIND RESIDENT
            // =====================================================

            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b!.Room)
                        .ThenInclude(r => r!.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed != null &&
                    r.Bed.Room != null &&
                    r.Bed.Room.Hostel != null &&
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
            {
                TempData["Error"] =
                    "Resident not found.";

                return RedirectToAction(nameof(CollectMoney));
            }


            // =====================================================
            // CHECK EMAIL
            // =====================================================

            if (string.IsNullOrWhiteSpace(resident.Email))
            {
                TempData["Error"] =
                    "This resident does not have an email address.";

                return RedirectToAction(nameof(CollectMoney));
            }


            // =====================================================
            // CHECK PAYMENT
            // =====================================================

            if (resident.RentPaid)
            {
                TempData["Error"] =
                    "Rent is already paid.";

                return RedirectToAction(nameof(CollectMoney));
            }


            // =====================================================
            // CALCULATE DAYS
            // =====================================================

            int days =
                (resident.NextPaymentDate.Date - DateTime.Today).Days;


            // =====================================================
            // WARNING ONLY WITHIN 5 DAYS
            // =====================================================

            if (days < 0 || days > 5)
            {
                TempData["Error"] =
                    "Warning email can only be sent within 5 days before the payment date.";

                return RedirectToAction(nameof(CollectMoney));
            }


            // =====================================================
            // CHECK IF ALREADY SENT FOR THIS PAYMENT CYCLE
            // =====================================================

            bool alreadySent =
                resident.RentReminderSentDate.HasValue &&
                resident.RentReminderSentDate.Value.Date ==
                resident.NextPaymentDate.Date;

            if (alreadySent)
            {
                TempData["Error"] =
                    "Warning email has already been sent for this payment cycle.";

                return RedirectToAction(nameof(CollectMoney));
            }


            // =====================================================
            // MESSAGE
            // =====================================================

            string dayMessage;

            if (days == 0)
            {
                dayMessage =
                    "Your rent payment is due today.";
            }
            else if (days == 1)
            {
                dayMessage =
                    "Your rent payment is due tomorrow.";
            }
            else
            {
                dayMessage =
                    $"Your rent payment is due in {days} days.";
            }


            // =====================================================
            // HOSTEL NAME
            // =====================================================

            string hostelName =
                resident.Bed?.Room?.Hostel?.HostelName
                ?? "HostelHub";


            // =====================================================
            // EMAIL SUBJECT
            // =====================================================

            string subject =
                "HostelHub - Rent Payment Reminder";


            // =====================================================
            // EMAIL BODY
            // =====================================================

            string body = $@"
<html>

<head>

<style>

body {{
    font-family: Arial, sans-serif;
    background-color: #f4f6f8;
    padding: 20px;
}}

.container {{
    max-width: 600px;
    margin: auto;
    background: white;
    padding: 30px;
    border-radius: 12px;
}}

.header {{
    background: #ffc107;
    padding: 18px;
    text-align: center;
    border-radius: 10px;
}}

.details {{
    margin-top: 20px;
    line-height: 1.8;
}}

.warning {{
    background: #fff3cd;
    padding: 15px;
    border-radius: 8px;
    margin-top: 20px;
}}

.amount {{
    font-size: 22px;
    font-weight: bold;
    color: #198754;
}}

.footer {{
    margin-top: 25px;
    color: #777;
}}

</style>

</head>

<body>

<div class='container'>

    <div class='header'>

        <h2>⚠ Rent Payment Reminder</h2>

    </div>

    <h3>Hello {resident.FullName},</h3>

    <p>
        This is a friendly rent payment reminder from
        <strong>HostelHub</strong>.
    </p>

    <div class='warning'>

        <strong>
            {dayMessage}
        </strong>

    </div>

    <div class='details'>

        <p>
            <strong>Hostel:</strong>
            {hostelName}
        </p>

        <p>
            <strong>Monthly Rent:</strong>
            <span class='amount'>
                ₹{resident.MonthlyRent:N2}
            </span>
        </p>

        <p>
            <strong>Payment Date:</strong>
            {resident.NextPaymentDate:dd-MM-yyyy}
        </p>

    </div>

    <p>
        Please make your rent payment on time to avoid
        any inconvenience.
    </p>

    <p>
        Thank you for staying with us.
    </p>

    <div class='footer'>

        Regards,<br>

        <strong>HostelHub Admin</strong>

    </div>

</div>

</body>

</html>
";


            // =====================================================
            // SEND EMAIL
            // =====================================================

            try
            {
                _emailService.SendEmail(
                    resident.Email,
                    subject,
                    body
                );


                // =================================================
                // SAVE REMINDER DATE
                // =================================================

                resident.RentReminderSentDate =
                    resident.NextPaymentDate;

                _context.SaveChanges();


                TempData["Success"] =
                    $"Warning email sent successfully to {resident.Email}.";
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    "Email sending failed: " + ex.Message;
            }


            return RedirectToAction(nameof(CollectMoney));
        }
=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
    }
}