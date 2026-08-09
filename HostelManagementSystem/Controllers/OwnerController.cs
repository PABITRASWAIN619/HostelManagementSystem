using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Controllers
{
    public class OwnerController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly EmailService _emailService;

        public OwnerController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }



        // =========================
        // OWNER REGISTER REQUEST
        // =========================


        [HttpGet]
        public IActionResult Register()
        {
            return View(new OwnerRequest());
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(OwnerRequest model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }


            bool exists = await _context.OwnerRequests
                .AnyAsync(x => x.Email == model.Email);



            if (exists)
            {
                ModelState.AddModelError(
                    "",
                    "Request already exists."
                );

                return View(model);
            }



            model.RequestDate = DateTime.Now;
            model.IsApproved = false;



            _context.OwnerRequests.Add(model);

            await _context.SaveChangesAsync();



            TempData["Success"] =
                "Registration request sent successfully.";



            return RedirectToAction(nameof(Register));

        }





        // =========================
        // LOGIN
        // =========================


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {


            if (!ModelState.IsValid)
            {
                return View(model);
            }



            var user =
                await _userManager.FindByEmailAsync(model.Email);



            if (user == null)
            {

                ModelState.AddModelError(
                    "",
                    "Email not found."
                );

                return View(model);

            }





            var result =
                await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    model.RememberMe,
                    false
                );





            if (!result.Succeeded)
            {

                ModelState.AddModelError(
                    "",
                    "Invalid password."
                );


                return View(model);

            }





            // SUPER ADMIN

            if (await _userManager.IsInRoleAsync(user, "SuperAdmin"))
            {

                return RedirectToAction(
                    "Dashboard",
                    "Admin"
                );

            }





            // OWNER

            if (await _userManager.IsInRoleAsync(user, "Owner"))
            {

                return RedirectToAction(
                    "Dashboard",
                    "Owner"
                );

            }





            // RESIDENT

            if (await _userManager.IsInRoleAsync(user, "Resident"))
            {

                return RedirectToAction(
                    "Dashboard",
                    "Resident"
                );

            }





            await _signInManager.SignOutAsync();



            ModelState.AddModelError(
                "",
                "Role not assigned."
            );



            return View(model);

        }





        // =========================
        // OWNER DASHBOARD
        // =========================

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(x => x.OwnerId == userId);

            var dashboard = new DashboardReportVM();

            if (hostel != null)
            {
                // =========================
                // ROOMS
                // =========================

                dashboard.TotalRooms = await _context.Rooms
                    .CountAsync(x => x.HostelId == hostel.Id);

                // =========================
                // BEDS
                // =========================

                dashboard.TotalBeds = await _context.Beds
                    .CountAsync(x => x.Room.HostelId == hostel.Id);

                dashboard.OccupiedBeds = await _context.Beds
                    .CountAsync(x =>
                        x.Room.HostelId == hostel.Id &&
                        x.IsOccupied);

                dashboard.AvailableBeds =
                    dashboard.TotalBeds - dashboard.OccupiedBeds;

                // =========================
                // RESIDENTS
                // =========================

                dashboard.ActiveResidents = await _context.Residents
                    .CountAsync(x =>
                        x.HostelId == hostel.Id &&
                        x.IsActive);

                dashboard.BlockedResidents = await _context.Residents
                    .CountAsync(x =>
                        x.HostelId == hostel.Id &&
                        x.IsBlocked);

                // =========================
                // PAYMENTS
                // =========================

                dashboard.PendingPayments = await _context.Payments
                    .CountAsync(x =>
                        x.HostelId == hostel.Id &&
                        x.Status == "Pending");

                dashboard.TotalPayments = await _context.Payments
                    .Where(x => x.HostelId == hostel.Id)
                    .SumAsync(x => (decimal?)x.Amount) ?? 0;

                // =========================
                // RECENT RESIDENTS
                // =========================

                dashboard.RecentResidents = await _context.Residents
                    .Include(r => r.Bed)
                        .ThenInclude(b => b.Room)
                    .Where(x => x.HostelId == hostel.Id)
                    .OrderByDescending(x => x.Id)
                    .Take(5)
                    .ToListAsync();

                // =========================
                // PAYMENT STATUS
                // =========================

                var residents = await _context.Residents
                    .Where(x => x.HostelId == hostel.Id)
                    .ToListAsync();

                dashboard.DueSoon = residents.Count(x =>
                    (x.NextPaymentDate.Date - DateTime.Today).Days <= 5 &&
                    (x.NextPaymentDate.Date - DateTime.Today).Days >= 0);

                dashboard.OverDue = residents.Count(x =>
                    x.NextPaymentDate.Date < DateTime.Today &&
                    !x.RentPaid);

                dashboard.PaidResidents = residents.Count(x =>
                    x.RentPaid);
            }

            return View(
                "~/Views/Dashboard/Index.cshtml",
                dashboard
            );
        }

        // ==========================================
        // SUPPORT MESSAGES
        // ==========================================
        [Authorize(Roles = "Owner")]
        public IActionResult SupportMessages()
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = _context.Hostels.FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return View("~/Views/Owner/SupportMessages.cshtml",
                    new List<SupportMessage>());
            }

            var messages = _context.SupportMessages
                .Include(x => x.Resident)
                    .ThenInclude(r => r.Bed)
                        .ThenInclude(b => b.Room)
                .Include(x => x.Hostel)
                .Where(x => x.HostelId == hostel.Id)
                .OrderByDescending(x => x.SentDate)
                .ToList();

            return View("~/Views/Owner/SupportMessages.cshtml", messages);
        }
        // ==========================================
        // SUPPORT DETAILS
        // ==========================================
        [Authorize(Roles = "Owner")]
        public IActionResult SupportDetails(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = _context.Hostels.FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            var message = _context.SupportMessages
                .Include(x => x.Resident)
                    .ThenInclude(r => r.Bed)
                        .ThenInclude(b => b.Room)
                .Include(x => x.Hostel)
                .FirstOrDefault(x => x.Id == id && x.HostelId == hostel.Id);

            if (message == null)
                return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }

            return View("~/Views/Owner/SupportDetails.cshtml", message);
        }
        // ==========================================
        // REPLY TO SUPPORT MESSAGE
        // ==========================================
        // ==========================================
        // REPLY TO SUPPORT MESSAGE
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Owner")]
        public IActionResult Reply(int id, string reply)
        {
            var message = _context.SupportMessages
                .Include(x => x.Resident)
                .Include(x => x.Hostel)
                .FirstOrDefault(x => x.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            // Save reply
            message.Reply = reply;
            message.IsRead = true;
            message.IsReplied = true;

            _context.SaveChanges();

            // Send reply email to resident
            if (!string.IsNullOrWhiteSpace(message.Resident?.Email))
            {
                string body = $@"
Dear {message.Resident.FullName},

Your support request has been answered.

-----------------------------------------

Subject:
{message.Subject}

-----------------------------------------

Your Message:

{message.Message}

-----------------------------------------

Owner Reply:

{reply}

-----------------------------------------

Thank you for using HostelHub.

Regards,
Hostel Owner
";

                _emailService.SendEmail(
                    message.Resident.Email,
                    "Reply to your Support Request",
                    body);
            }

            TempData["Success"] = "Reply sent successfully.";

            return RedirectToAction(nameof(SupportMessages));
        }
        // ==========================================
        // LOGOUT
        // ==========================================
        [HttpPost]
<<<<<<< HEAD
        [ValidateAntiForgeryToken]
        [Authorize]
=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

<<<<<<< HEAD
            return RedirectToAction(nameof(Login));
=======
            return RedirectToAction("Login", "Owner");
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        }
    }
}