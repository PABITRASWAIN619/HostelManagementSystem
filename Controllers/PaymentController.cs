using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= PAYMENT LIST =================

        public IActionResult Index()
        {
            var payments = _context.Payments
                .Include(p => p.Resident)
                    .ThenInclude(r => r.Bed)
                        .ThenInclude(b => b.Room)
                            .ThenInclude(r => r.Hostel)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            return View(payments);
        }

        // ================= CREATE (GET) =================

        [HttpGet]
        public IActionResult Create()
        {
            LoadResidents();

            Payment payment = new Payment
            {
                PaymentDate = DateTime.Today
            };

            return View(payment);
        }

        // ================= CREATE (POST) =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Payment payment)
        {
            if (!ModelState.IsValid)
            {
                LoadResidents();
                return View(payment);
            }

            try
            {
                var resident = _context.Residents
                    .FirstOrDefault(r => r.Id == payment.ResidentId);

                if (resident == null)
                {
                    ModelState.AddModelError("", "Resident not found.");
                    LoadResidents();
                    return View(payment);
                }

                // Save Payment
                payment.PaymentDate = DateTime.Now;

                _context.Payments.Add(payment);

                // Update Resident Payment Status
                resident.RentPaid = true;

                resident.NextPaymentDate =
                    resident.NextPaymentDate.AddMonths(1);

                _context.SaveChanges();

                TempData["Success"] = "Payment Collected Successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                LoadResidents();

                return View(payment);
            }
        }

        // ================= MONTHLY RENT =================

        [HttpGet]
        public JsonResult GetResidentRent(int id)
        {
            var resident = _context.Residents
                .FirstOrDefault(r => r.Id == id);

            if (resident == null)
            {
                return Json(0);
            }

            return Json(resident.MonthlyRent);
        }

        // ================= LOAD RESIDENTS =================

        private void LoadResidents()
        {
            ViewBag.Residents = _context.Residents

                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)

                .Where(r => r.IsActive && !r.IsBlocked)

                .OrderBy(r => r.FullName)

                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),

                    Text = $"{r.FullName} | {r.Bed.Room.Hostel.HostelName} | Room {r.Bed.Room.RoomNumber} | {r.Bed.BedNumber}"
                })

                .ToList();
        }
    }
}