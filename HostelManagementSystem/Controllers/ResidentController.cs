using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class ResidentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;


        public ResidentController(
            ApplicationDbContext context,
            EmailService emailService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _emailService = emailService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ===================== Resident List =====================

        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);


            var residents = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
                .Where(r => r.Hostel.OwnerId == ownerId)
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
                var bed = _context.Beds
                    .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                    .FirstOrDefault(b => b.Id == resident.BedId);

                if (bed == null)
                {
                    ModelState.AddModelError("", "Selected bed not found.");
                    LoadBeds();
                    return View(resident);
                }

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
                resident.NextPaymentDate = DateTime.Now.AddMonths(1);

                // Assign Hostel automatically

                resident.HostelId = bed.Room.HostelId;

                // Save first to get Database ID

                _context.Residents.Add(resident);
                _context.SaveChanges();

                // Generate Hostel Login ID

                resident.HostelLoginId = GenerateHostelLoginId(resident.Id);

                resident.IsVerified = false;

                string otp = GenerateOTP();

                resident.LoginOTP = otp;
                resident.OTPExpiry = DateTime.Now.AddMinutes(10);

                // Occupy Bed

                // Occupy Bed
                bed.IsOccupied = true;

                _context.SaveChanges();

                // ================= SEND EMAIL =================

                string body = $@"
<h2>Welcome to HostelHub</h2>

<p>Hello {resident.FullName},</p>

<p>Your Hostel Login Details are:</p>

<b>Hostel Login ID:</b> {resident.HostelLoginId}<br/>
<b>Mobile Number:</b> {resident.PhoneNumber}<br/>
<b>OTP:</b> {resident.LoginOTP}<br/>

<p>This OTP is valid for 10 minutes.</p>

<p>Thank You.</p>";

                _emailService.SendEmail(
                    resident.Email!,
                    "HostelHub Resident Login",
                    body);

                // ================= SUCCESS =================

                TempData["Success"] =
                    $"Resident Added Successfully. Login ID : {resident.HostelLoginId}";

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
                TempData["Error"] = "Resident not found.";
                return RedirectToAction(nameof(Index));
            }

            resident.IsActive = false;
            resident.CheckOutDate = DateTime.Now;

            if (resident.Bed != null)
            {
                resident.Bed.IsOccupied = false;
            }

            _context.SaveChanges();

            TempData["Success"] = "Resident Checked Out Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ===================== DETAILS =====================

        public IActionResult Details(int id)
        {
            var resident = _context.Residents
                .Include(r => r.Hostel)
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Room)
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
            dbResident.IsBlocked = resident.IsBlocked;
            dbResident.BlockReason = resident.BlockReason;

            _context.SaveChanges();

            TempData["Success"] = "Resident updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        // ===================== LOAD AVAILABLE BEDS =====================

        private void LoadBeds()
        {
            var ownerId = _userManager.GetUserId(User);


            ViewBag.Beds = _context.Beds
                .Include(b => b.Room)
                .ThenInclude(r => r.Hostel)
                .Where(b =>
                    !b.IsOccupied &&
                    b.Room.Hostel.OwnerId == ownerId
                )
                .OrderBy(b => b.Room.Floor)
                .ThenBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),

                    Text =
                    $"{b.Room.Hostel.HostelName} | Floor {b.Room.Floor} | Room {b.Room.RoomNumber} | Bed {b.BedNumber}"

                })
                .ToList();
        }

        // ===================== LOAD BEDS FOR EDIT =====================

        private void LoadBedsForEdit(int selectedBedId)
        {
            var ownerId = _userManager.GetUserId(User);


            ViewBag.Beds = _context.Beds
                .Include(b => b.Room)
                .ThenInclude(r => r.Hostel)
                .Where(b =>
                    (!b.IsOccupied || b.Id == selectedBedId)
                    &&
                    b.Room.Hostel.OwnerId == ownerId
                )
                .OrderBy(b => b.Room.Floor)
                .ThenBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),

                    Text =
                    $"{b.Room.Hostel.HostelName} | Room {b.Room.RoomNumber} | Bed {b.BedNumber}",

                    Selected = b.Id == selectedBedId
                })
                .ToList();
      
        }

        // ===================== GENERATE OTP =====================

        private string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        // ===================== GENERATE HOSTEL LOGIN ID =====================

        private string GenerateHostelLoginId(int residentId)
        {
            return $"HST{residentId:D6}";
        }
        // ================= TODAY MENU =================

        public IActionResult Menu()
        {
            return View();
        }

        // ================= NOTICES =================

        public IActionResult Notices()
        {
            return View();
        }

        // ================= HOSTEL RULES =================

        public IActionResult Rules()
        {
            return View();
        }

        // ================= CONTACT WARDEN =================

        public IActionResult ContactWarden()
        {
            return View();
        }

        // ================= HELP & SUPPORT =================

        public IActionResult Support()
        {
            return View();
        }

        // ================= LOGOUT =================

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Support(SupportVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int? residentId = HttpContext.Session.GetInt32("ResidentId");

            if (residentId == null)
                return RedirectToAction("Login");

            var resident = _context.Residents
                .FirstOrDefault(x => x.Id == residentId);

            if (resident == null)
                return RedirectToAction("Login");

            SupportMessage support = new SupportMessage
            {
                ResidentId = resident.Id,
                HostelId = resident.HostelId,
                Subject = model.Subject,
                Message = model.Message,
                SentDate = DateTime.Now
            };

            _context.SupportMessages.Add(support);

            _context.SaveChanges();

            TempData["Success"] = "Message sent successfully.";

            return RedirectToAction(nameof(Support));
        }
    }
}