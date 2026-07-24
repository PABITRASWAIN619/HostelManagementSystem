using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.ViewModels;
using HostelManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HostelManagementSystem.Controllers
{
    public class OwnerRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailService _emailService;


        public OwnerRequestController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }



        // OWNER REQUEST FORM

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }



        // SAVE OWNER REQUEST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OwnerRequestViewModel model)
        {

            if (!ModelState.IsValid)
                return View(model);



            bool exists = _context.OwnerRequests
                .Any(x => x.Email == model.Email);


            if (exists)
            {
                ModelState.AddModelError(
                    "",
                    "Request already exists with this email."
                );

                return View(model);
            }



            OwnerRequest request = new OwnerRequest
            {
                OwnerName = model.OwnerName,
                HostelName = model.HostelName,
                HostelType = model.HostelType,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                City = model.City,
                State = model.State,
                PinCode = model.PinCode,
                Message = model.Message,

                IsApproved = false,
                RequestDate = DateTime.Now
            };


            _context.OwnerRequests.Add(request);
            _context.SaveChanges();



            return RedirectToAction(nameof(Success));
        }



        public IActionResult Success()
        {
            return View();
        }






        // ADMIN APPROVE OWNER

        [HttpGet]
        public async Task<IActionResult> Approve(int id)
        {

            var request = _context.OwnerRequests
                .FirstOrDefault(x => x.Id == id);



            if (request == null)
            {
                return NotFound();
            }



            if (request.IsApproved)
            {
                TempData["Error"] =
                "Owner already approved.";

                return RedirectToAction("Index", "Admin");
            }




            // Generate Password

            string password =
                "Owner@" + new Random().Next(10000, 99999);



            // Create Identity User

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.OwnerName,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = true,
                IsActive = true,
                CreatedDate = DateTime.Now
            };



            var result =
                await _userManager.CreateAsync(
                    user,
                    password
                );



            if (result.Succeeded)
            {

                await _userManager.AddToRoleAsync(
                    user,
                    "Owner"
                );



                request.IsApproved = true;


                _context.SaveChanges();




                // SEND EMAIL


                string emailBody = $@"

                <h2>Welcome to HostelHub</h2>

                <p>Hello <b>{request.OwnerName}</b></p>


                <p>
                Your hostel registration request
                has been approved by Admin.
                </p>


                <h3>Login Details</h3>


                <p>
                Email :
                {request.Email}
                </p>


                <p>
                Password :
                {password}
                </p>



                <p>
                Login here:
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

            }


            else
            {

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description
                    );
                }

            }



            return RedirectToAction(
                "Index",
                "Admin"
            );
        }

    }
}