using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
using HostelManagementSystem.ViewModels;
=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

namespace HostelManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailService _emailService;
<<<<<<< HEAD
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AdminController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
=======

     public AdminController(
     ApplicationDbContext context,
     UserManager<ApplicationUser> userManager,
     EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
            _emailService = emailService;
        }

        // =====================================
        // DASHBOARD
        // =====================================

        public IActionResult Dashboard()
        {
            ViewBag.TotalOwners = _context.Users.Count();

            ViewBag.TotalHostels = _context.Hostels.Count();

            ViewBag.TotalRooms = _context.Rooms.Count();

            ViewBag.TotalBeds = _context.Beds.Count();

            ViewBag.TotalResidents = _context.Residents.Count();

            ViewBag.TotalIncome =
                _context.Payments.Sum(x => (decimal?)x.Amount) ?? 0;

            return View();
        }

        // =====================================
        // OWNER REQUESTS
        // =====================================

        public IActionResult OwnerRequests()
        {
            var requests = _context.OwnerRequests
                .OrderByDescending(x => x.RequestDate)
                .ToList();

            return View(requests);
        }

        // =====================================
        // REQUEST DETAILS
        // =====================================

        public IActionResult RequestDetails(int id)
        {
            var request = _context.OwnerRequests
                .FirstOrDefault(x => x.Id == id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // =====================================
        // APPROVE OWNER (GET)
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveOwner(int id)
        {

            var request = await _context.OwnerRequests
                .FirstOrDefaultAsync(x => x.Id == id);


            if (request == null)
                return NotFound();



            if (request.IsApproved)
            {
                TempData["Error"] =
                "Owner already approved.";

                return RedirectToAction(nameof(OwnerRequests));
            }



            var existingUser =
                await _userManager.FindByEmailAsync(request.Email);



            if (existingUser != null)
            {
                TempData["Error"] =
                "Email already exists.";

                return RedirectToAction(nameof(OwnerRequests));
            }




            // Generate password automatically

            string password =
                "Owner@" + new Random().Next(10000, 99999);





            // Create Identity Owner Account

            var owner = new ApplicationUser
            {
                FullName = request.OwnerName,

                UserName = request.Email,

                Email = request.Email,

                PhoneNumber = request.PhoneNumber,

                EmailConfirmed = true,

                IsActive = true,

                CreatedDate = DateTime.Now
            };




            var result =
                await _userManager.CreateAsync(
                    owner,
                    password
                );



            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description
                    );
                }


                return RedirectToAction(nameof(OwnerRequests));
            }





            // Assign Owner Role

            await _userManager.AddToRoleAsync(
                owner,
                "Owner"
            );

            Console.WriteLine("OWNER ID : " + owner.Id);




            // Create Hostel

            Hostel hostel = new Hostel
            {

                HostelName = request.HostelName,

                HostelType = request.HostelType,

                OwnerName = request.OwnerName,

                OwnerId = owner.Id.ToString(),

                PhoneNumber = request.PhoneNumber,

                Email = request.Email,

                Address = request.Address,

                City = request.City,

                State = request.State,

                PinCode = request.PinCode,

                Description = request.Message,

                CreatedDate = DateTime.Now
            };
            Console.WriteLine("HOSTEL OWNER ID : " + hostel.OwnerId);

            var checkUser = await _userManager.FindByIdAsync(hostel.OwnerId);

            if (checkUser == null)
            {
                Console.WriteLine("OWNER NOT FOUND IN DATABASE");
            }
            else
            {
                Console.WriteLine("OWNER FOUND : " + checkUser.Email);
            }


            _context.Hostels.Add(hostel);



            request.IsApproved = true;



            await _context.SaveChangesAsync();







            // Send Email


            string emailBody = $@"

    <h2>HostelHub</h2>


    <p>Hello {request.OwnerName},</p>


    <p>
    Your hostel registration request has been approved.
    </p>



    <h3>Your Login Details</h3>


    <p>
    Email:
    {request.Email}
    </p>


    <p>
    Password:
    {password}
    </p>



    <p>
    Login URL:
    https://localhost:7265/Owner/Login
    </p>



    <br/>

    <p>
    HostelHub Admin Team
    </p>

    ";




            _emailService.SendEmail(
                request.Email,
                "HostelHub Owner Approval",
                emailBody
            );





            TempData["Success"] =
            "Owner approved and login details sent.";





            return RedirectToAction(nameof(OwnerRequests));

        }
        // =====================================
        // REJECT OWNER
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectOwner(int id)
        {
            var request = await _context.OwnerRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            _context.OwnerRequests.Remove(request);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Owner request rejected successfully.";

            return RedirectToAction(nameof(OwnerRequests));
        }

        // =====================================
        // OWNERS LIST
        // =====================================

        public IActionResult Owners()
        {
            var owners = _context.Users
                                 .OrderBy(x => x.FullName)
                                 .ToList();

            return View(owners);
        }

        // =====================================
        // OWNER DETAILS
        // =====================================

        public IActionResult OwnerDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var owner = _context.Users
                                .FirstOrDefault(x => x.Id == id);

            if (owner == null)
                return NotFound();

            return View(owner);
        }

        // =====================================
        // EDIT OWNER (GET)
        // =====================================

        [HttpGet]
        public IActionResult EditOwner(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var owner = _context.Users.Find(id);

            if (owner == null)
                return NotFound();

            return View(owner);
        }

        // =====================================
        // EDIT OWNER (POST)
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditOwner(ApplicationUser model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var owner = await _context.Users.FindAsync(model.Id);

            if (owner == null)
                return NotFound();

            owner.FullName = model.FullName;
            owner.Email = model.Email;
            owner.UserName = model.Email;
            owner.PhoneNumber = model.PhoneNumber;
            owner.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Owner updated successfully.";

            return RedirectToAction(nameof(Owners));
        }

        // =====================================
        // DELETE OWNER (GET)
        // =====================================

        [HttpGet]
        public IActionResult DeleteOwner(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var owner = _context.Users.Find(id);

            if (owner == null)
                return NotFound();

            return View(owner);
        }

        // =====================================
        // DELETE OWNER (POST)
        // =====================================

        [HttpPost, ActionName("DeleteOwner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOwnerConfirmed(string id)
        {
            var owner = await _context.Users.FindAsync(id);

            if (owner == null)
                return NotFound();

            _context.Users.Remove(owner);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Owner deleted successfully.";

            return RedirectToAction(nameof(Owners));
        }
        // =====================================
        // HOSTELS
        // =====================================

        public IActionResult Hostels()
        {
            var hostels = _context.Hostels
    .OrderBy(h => h.HostelName)
    .ToList();

            return View("SelectHostel", hostels);
        }

        public IActionResult HostelDetails(int id)
        {
            var hostel = _context.Hostels
                                 .Include(h => h.Owner)
                                 .Include(h => h.Rooms)
                                 .FirstOrDefault(h => h.Id == id);

            if (hostel == null)
                return NotFound();

            return View(hostel);
        }

        // =====================================
        // ROOMS
        // =====================================

        public IActionResult Rooms(int? hostelId)
        {
            if (hostelId == null)
            {
                var hostels = _context.Hostels
                    .OrderBy(h => h.HostelName)
                    .ToList();

                return View("SelectHostel", hostels);
            }

            ViewBag.Hostel = _context.Hostels.Find(hostelId);

            var rooms = _context.Rooms
                .Include(r => r.Hostel)
                .Where(r => r.HostelId == hostelId)
                .OrderBy(r => r.RoomNumber)
                .ToList();

            Console.WriteLine("Hostel ID = " + hostelId);
            Console.WriteLine("Rooms Count = " + rooms.Count);

            return View(rooms);
        }

        // =====================================
        // BEDS
        // =====================================

        public IActionResult Beds(int roomId)
        {
            ViewBag.Room = _context.Rooms.Find(roomId);

            var beds = _context.Beds
                               .Include(b => b.Room)
                               .Where(b => b.RoomId == roomId)
                               .OrderBy(b => b.BedNumber)
                               .ToList();

            return View(beds);
        }

        // =====================================
        // RESIDENTS
        // =====================================

        public IActionResult Residents(int bedId)
        {
            ViewBag.Bed = _context.Beds.Find(bedId);

            var residents = _context.Residents
                                    .Include(r => r.Bed)
                                    .Where(r => r.BedId == bedId)
                                    .ToList();

            return View(residents);
        }

        // =====================================
        // PAYMENTS
        // =====================================

        public IActionResult Payments(int residentId)
        {
            ViewBag.Resident = _context.Residents.Find(residentId);

            var payments = _context.Payments
                                   .Include(p => p.Resident)
                                   .Where(p => p.ResidentId == residentId)
                                   .OrderByDescending(p => p.PaymentDate)
                                   .ToList();

            return View(payments);
        }

        // =====================================
        // REPORTS
        // =====================================

        public IActionResult Reports()
        {
            ViewBag.TotalIncome =
                _context.Payments.Sum(x => (decimal?)x.Amount) ?? 0;

            ViewBag.TotalOwners = _context.Users.Count();

            ViewBag.TotalHostels = _context.Hostels.Count();

            ViewBag.TotalRooms = _context.Rooms.Count();

            ViewBag.TotalBeds = _context.Beds.Count();

            ViewBag.TotalResidents = _context.Residents.Count();

            return View();
        }


        // =====================================
        // SETTINGS
        // =====================================

        public IActionResult Settings()
        {
            return View();
        }
<<<<<<< HEAD


        // =====================================
        // LOGOUT
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Owner");
        }
        // =====================================
        // ADMIN PROFILE
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Owner");
            }

            var model = new AdminProfileViewModel
            {
                FullName = user.FullName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber
            };

            return View(model);
        }
        // =====================================
        // UPDATE ADMIN PROFILE
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(AdminProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Owner");
            }


            // Check whether another user already has this email

            var existingUser =
                await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null &&
                existingUser.Id != user.Id)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email address is already being used."
                );

                return View(model);
            }


            user.FullName = model.FullName;

            user.Email = model.Email;

            user.UserName = model.Email;

            user.PhoneNumber = model.PhoneNumber;


            var result =
                await _userManager.UpdateAsync(user);


            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);

                TempData["Success"] =
                    "Your profile has been updated successfully.";

                return RedirectToAction(nameof(Profile));
            }


            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }


            return View(model);
        }
        // =====================================
        // CHANGE PASSWORD - GET
        // =====================================

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }


        // =====================================
        // CHANGE PASSWORD - POST
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Owner");
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            if (result.Succeeded)
            {
                // Refresh login cookie
                await _signInManager.RefreshSignInAsync(user);

                TempData["Success"] =
                    "Password changed successfully.";

                return RedirectToAction(nameof(Settings));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }

            return View(model);
        }
=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
    }
}