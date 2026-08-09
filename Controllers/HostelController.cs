using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class HostelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HostelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show Hostel Form
        public IActionResult Create()
        {
            return View();
        }

        // Save Hostel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Hostel hostel)
        {
            if (ModelState.IsValid)
            {
                _context.Hostels.Add(hostel);
                _context.SaveChanges();

                TempData["Success"] = "Hostel information saved successfully.";

                return RedirectToAction("Index", "Dashboard");
            }

            return View(hostel);
        }
    }
}