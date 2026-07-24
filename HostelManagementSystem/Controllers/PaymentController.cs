using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================= PAYMENT LIST =================

        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);

            var payments = _context.Payments
                .Include(p => p.Resident)
                    .ThenInclude(r => r.Bed)
                        .ThenInclude(b => b.Room)
                            .ThenInclude(r => r.Hostel)
                .Where(p => p.Resident.Bed.Room.Hostel.OwnerId == ownerId)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            return View(payments);
        }

        // ================= CREATE GET =================

        [HttpGet]
        public IActionResult Create()
        {
            LoadResidents();

            Payment payment = new Payment
            {
                PaymentDate = DateTime.Today,
                PaymentMode = "Cash",
                Status = "Paid"
            };

            return View(payment);
        }

        // ================= CREATE POST =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Payment payment)
        {
            var ownerId = _userManager.GetUserId(User);

            if (!ModelState.IsValid)
            {
                LoadResidents();
                return View(payment);
            }

            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == payment.ResidentId &&
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
            {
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

            return RedirectToAction(nameof(Index));
        }

        // ================= GET RESIDENT RENT =================

        [HttpGet]
        public JsonResult GetResidentRent(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Bed.Room.Hostel.OwnerId == ownerId);

            if (resident == null)
                return Json(0);

            return Json(resident.MonthlyRent);
        }

        // ================= LOAD RESIDENTS =================

        private void LoadResidents()
        {
            var ownerId = _userManager.GetUserId(User);

            ViewBag.Residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)
                .Where(r =>
                    r.IsActive &&
                    !r.IsBlocked &&
                    r.Bed.Room.Hostel.OwnerId == ownerId)
                .OrderBy(r => r.FullName)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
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

        [Authorize(Roles = "Owner")]
        public IActionResult CollectMoney()
        {
            var ownerId = _userManager.GetUserId(User);

            var residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)
                .Where(r => r.Bed.Room.Hostel.OwnerId == ownerId)
                .OrderBy(r => r.FullName)
                .ToList();

            return View(residents);
        }
    }
}