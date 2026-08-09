using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    public class ResidentLoginController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly EmailService _emailService;

        public ResidentLoginController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            EmailService emailService)
        {
            _context = context;
            _environment = environment;
            _emailService = emailService;
        }
        // ==========================
        // LOGIN PAGE
        // ==========================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ==========================
        // LOGIN
        // ==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(ResidentLoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resident = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                .FirstOrDefault(r =>
                    r.HostelLoginId == model.HostelLoginId &&
                    r.PhoneNumber == model.PhoneNumber &&
                    r.Email == model.Email &&
                    r.IsActive);

            if (resident == null)
            {
                ViewBag.Error = "Invalid Hostel Login ID, Mobile Number or Email.";
                return View(model);
            }

            HttpContext.Session.SetInt32("ResidentId", resident.Id);

            return RedirectToAction(nameof(Dashboard));
        }
        // ==========================================
        // DASHBOARD
        // ==========================================

        public IActionResult Dashboard()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                .FirstOrDefault(r => r.Id == residentId);

            if (resident == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction(nameof(Login));
            }

            var menu = _context.DailyMenus
                .FirstOrDefault(x =>
                    x.HostelId == resident.HostelId &&
                    x.MenuDate.Date == DateTime.Today);

            var rules = _context.Rules
                .Where(x => x.HostelId == resident.HostelId)
                .ToList();

            var payments = _context.Payments
                .Where(x => x.ResidentId == resident.Id)
                .OrderByDescending(x => x.PaymentDate)
                .Take(5)
                .ToList();

            int days =
                (resident.NextPaymentDate.Date - DateTime.Today).Days;

            ResidentDashboardVM vm = new ResidentDashboardVM
            {
                Resident = resident,
                TodayMenu = menu,
                Rules = rules,
                Payments = payments,
                RemainingDays = days,
                RentDueSoon = days >= 0 && days <= 5,
                RentOverDue = days < 0
            };

            return View(vm);
        }

        // ==========================================
        // PROFILE (GET)
        // ==========================================

        [HttpGet]
        public IActionResult Profile()
        {
            int? id = HttpContext.Session.GetInt32("ResidentId");

            if (id == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                .FirstOrDefault(r => r.Id == id);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            return View(resident);
        }

        // ==========================================
        // PROFILE (POST)
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Resident model)
        {
            int? id = HttpContext.Session.GetInt32("ResidentId");

            if (id == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .FirstOrDefault(x => x.Id == id);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            resident.FullName = model.FullName;
            resident.PhoneNumber = model.PhoneNumber;
            resident.Email = model.Email;
            resident.Address = model.Address;
            resident.AadhaarNumber = model.AadhaarNumber;

            if (model.PhotoFile != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "ResidentPhotos");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(model.PhotoFile.FileName);

                string filePath =
                    Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.PhotoFile.CopyTo(stream);
                }

                resident.PhotoPath = "/ResidentPhotos/" + fileName;
            }

            _context.SaveChanges();

            TempData["Success"] = "Profile Updated Successfully.";

            return RedirectToAction(nameof(Profile));
        }

        // ==========================================
        // MY PAYMENTS
        // ==========================================

        public IActionResult Payments()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var payments = _context.Payments
                .Where(x => x.ResidentId == residentId)
                .OrderByDescending(x => x.PaymentDate)
                .ToList();

            return View(payments);
        }
        // ==========================================
        // TODAY'S MENU
        // ==========================================

        public IActionResult TodayMenu()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .FirstOrDefault(x => x.Id == residentId);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            var menu = _context.DailyMenus
                .Where(x =>
                    x.HostelId == resident.HostelId &&
                    x.MenuDate.Date == DateTime.Today)
                .FirstOrDefault();

            return View(menu);
        }

        // ==========================================
        // NOTICES
        // ==========================================

        // ==========================================
        // NOTICES
        // ==========================================

        public IActionResult Notices()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .FirstOrDefault(x => x.Id == residentId);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            var notices = _context.Notices
                .Where(x => x.HostelId == resident.HostelId && x.IsActive)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(notices);
        }

        // ==========================================
        // HOSTEL RULES
        // ==========================================

        public IActionResult Rules()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .FirstOrDefault(x => x.Id == residentId);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            var rules = _context.Rules
                .Where(x => x.HostelId == resident.HostelId)
                .OrderBy(x => x.Id)
                .ToList();

            return View(rules);
        }

        // ==========================================
        // CONTACT WARDEN
        // ==========================================

        [HttpGet]
        public IActionResult ContactWarden()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .Include(x => x.Hostel)
                .FirstOrDefault(x => x.Id == residentId);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            return View(resident);
        }
        [HttpGet]
        public IActionResult Support()
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction("Login");

            var resident = _context.Residents
                .Include(r => r.Hostel)
                .FirstOrDefault(r => r.Id == residentId);

            if (resident == null)
                return RedirectToAction("Login");

            SupportVM vm = new SupportVM
            {
                HostelName = resident.Hostel?.HostelName,
                OwnerName = resident.Hostel?.OwnerName,
                Email = resident.Hostel?.Email,
                Phone = resident.Hostel?.PhoneNumber
            };

            return View(vm);
        }
        // ==========================================
        // HELP & SUPPORT (POST)
        // ==========================================
        // ==========================================
        // HELP & SUPPORT (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Support(SupportVM model)
        {
            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction(nameof(Login));

            var resident = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                .FirstOrDefault(r => r.Id == residentId);

            if (resident == null)
                return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
            {
                model.HostelName = resident.Hostel?.HostelName ?? "";
                model.OwnerName = resident.Hostel?.OwnerName ?? "";
                model.Email = resident.Hostel?.Email ?? "";
                model.Phone = resident.Hostel?.PhoneNumber ?? "";

                model.Messages = _context.SupportMessages
                    .Where(x => x.ResidentId == resident.Id)
                    .OrderByDescending(x => x.SentDate)
                    .ToList();

                return View(model);
            }

            // Save support message
            SupportMessage support = new SupportMessage
            {
                ResidentId = resident.Id,
                HostelId = resident.HostelId,
                Subject = model.Subject,
                Message = model.Message,
                Reply = "",
                IsRead = false,
                IsReplied = false,
                SentDate = DateTime.Now
            };

            _context.SupportMessages.Add(support);
            _context.SaveChanges();

            // Send email to owner
            if (!string.IsNullOrWhiteSpace(resident.Hostel?.Email))
            {
                string body = $@"
Dear Owner,

A new support request has been submitted.

-----------------------------------------

Resident Name : {resident.FullName}
Resident Email: {resident.Email}
Phone         : {resident.PhoneNumber}

Hostel        : {resident.Hostel?.HostelName}
Room          : {resident.Bed?.Room?.RoomNumber}
Bed           : {resident.Bed?.BedNumber}

-----------------------------------------

Subject:
{model.Subject}

-----------------------------------------

Message:

{model.Message}

-----------------------------------------

Please login to HostelHub Owner Panel to reply.

";

                _emailService.SendEmail(
                    resident.Hostel.Email,
                    "Resident Support Request",
                    body);
            }

            TempData["Success"] = "Support request sent successfully.";

            return RedirectToAction(nameof(Support));
        }
        // ==========================================
        // LOGOUT
        // ==========================================

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            TempData["Success"] = "Logged out successfully.";

            return RedirectToAction(nameof(Login));
        }
    }
}