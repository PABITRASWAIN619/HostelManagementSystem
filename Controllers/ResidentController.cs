using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class ResidentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResidentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== Resident List =====================

        public IActionResult Index()
        {
            var residents = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Hostel)
                .OrderByDescending(r => r.Id)
                .ToList();

            return View(residents);
        }

        // ===================== CREATE (GET) =====================

        [HttpGet]
        public IActionResult Create()
        {
            LoadBeds();

            Resident resident = new Resident
            {
                CheckInDate = DateTime.Today,
                DateOfBirth = DateTime.Today.AddYears(-18),

                IsActive = true,
                IsBlocked = false,

                // Default next payment after 1 month
                NextPaymentDate = DateTime.Today.AddMonths(1)
            };

            return View(resident);
        }

        // ===================== CREATE (POST) =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Resident resident)
        {
            if (!ModelState.IsValid)
            {
                LoadBeds();
                return View(resident);
            }

            try
            {
                // Check Bed Exists
                var bed = _context.Beds
                    .Include(b => b.Room)
                    .FirstOrDefault(b => b.Id == resident.BedId);

                if (bed == null)
                {
                    ModelState.AddModelError("", "Selected bed not found.");
                    LoadBeds();
                    return View(resident);
                }

                // Bed already occupied
                if (bed.IsOccupied)
                {
                    ModelState.AddModelError("", "This bed is already occupied.");
                    LoadBeds();
                    return View(resident);
                }

                // Resident Details
                resident.IsActive = true;
                resident.IsBlocked = false;

                resident.CheckInDate = DateTime.Now;

                // First rent due after one month
                resident.NextPaymentDate = resident.CheckInDate.AddMonths(1);

                // Save Resident
                _context.Residents.Add(resident);

                // Occupy Bed
                bed.IsOccupied = true;

                _context.SaveChanges();

                TempData["Success"] = "Resident Checked In Successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);

                LoadBeds();

                return View(resident);
            }
        }

        // ===================== CHECK OUT =====================

        public IActionResult CheckOut(int id)
        {
            var resident = _context.Residents
                .Include(r => r.Bed)
                .FirstOrDefault(r => r.Id == id);

            if (resident == null)
            {
                TempData["Success"] = "Resident not found.";
                return RedirectToAction(nameof(Index));
            }

            resident.IsActive = false;
            resident.CheckOutDate = DateTime.Now;

            // Free Bed
            if (resident.Bed != null)
            {
                resident.Bed.IsOccupied = false;
            }

            _context.SaveChanges();

            TempData["Success"] = "Resident Checked Out Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ===================== LOAD AVAILABLE BEDS =====================

        private void LoadBeds()
        {
            ViewBag.Beds = _context.Beds
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                .Where(b => !b.IsOccupied)
                .OrderBy(b => b.Room.Floor)
                .ThenBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Room.Hostel.HostelName} | Floor {b.Room.Floor} | Room {b.Room.RoomNumber} | {b.BedNumber}"
                })
                .ToList();
        }
        // ===================== DETAILS =====================

        public IActionResult Details(int id)
        {
            var resident = _context.Residents
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(rm => rm.Hostel)
                .Include(r => r.Payments)
                .FirstOrDefault(r => r.Id == id);

            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }
        // ===================== EDIT (GET) =====================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var resident = _context.Residents
                .FirstOrDefault(r => r.Id == id);

            if (resident == null)
            {
                return NotFound();
            }

            LoadBedsForEdit(resident.BedId);

            return View(resident);
        }
        // ===================== EDIT (POST) =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Resident resident)
        {
            if (!ModelState.IsValid)
            {
                LoadBedsForEdit(resident.BedId);
                return View(resident);
            }

            var dbResident = _context.Residents
                .FirstOrDefault(r => r.Id == resident.Id);

            if (dbResident == null)
            {
                return NotFound();
            }

            dbResident.FullName = resident.FullName;
            dbResident.PhoneNumber = resident.PhoneNumber;
            dbResident.Email = resident.Email;
            dbResident.AadhaarNumber = resident.AadhaarNumber;
            dbResident.Address = resident.Address;
            dbResident.DateOfBirth = resident.DateOfBirth;
            dbResident.Gender = resident.Gender;
            dbResident.MonthlyRent = resident.MonthlyRent;
            dbResident.SecurityDeposit = resident.SecurityDeposit;
            dbResident.NextPaymentDate = resident.NextPaymentDate;
            dbResident.RentPaid = resident.RentPaid;

            _context.SaveChanges();

            TempData["Success"] = "Resident updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        // ===================== LOAD BEDS FOR EDIT =====================

        private void LoadBedsForEdit(int selectedBedId)
        {
            ViewBag.Beds = _context.Beds
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                .Where(b => !b.IsOccupied || b.Id == selectedBedId)
                .OrderBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Room.RoomNumber} - {b.BedNumber}",
                    Selected = b.Id == selectedBedId
                })
                .ToList();
        }

    }
}