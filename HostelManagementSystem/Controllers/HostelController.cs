using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HostelManagementSystem.Controllers
{
    [Authorize(Roles = "Owner")]
    public class HostelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HostelController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =====================================
        // MY HOSTEL
        // =====================================

        public async Task<IActionResult> Index()
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction(nameof(Create));
            }

            return View(hostel);
        }

        // =====================================
        // CREATE HOSTEL
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(h => h.OwnerId == ownerId);

            if (hostel != null)
            {
                TempData["Error"] = "You already have a hostel.";

                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hostel hostel)
        {
            if (!ModelState.IsValid)
                return View(hostel);

            var owner = await _userManager.GetUserAsync(User);

            hostel.OwnerId = owner.Id;
            hostel.OwnerName = owner.FullName;
            hostel.Email = owner.Email;
            hostel.PhoneNumber = owner.PhoneNumber;
            hostel.CreatedDate = DateTime.Now;

            _context.Hostels.Add(hostel);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hostel created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // EDIT HOSTEL
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(h => h.Id == id && h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            return View(hostel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Hostel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(h => h.Id == model.Id && h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            hostel.HostelName = model.HostelName;
            hostel.HostelType = model.HostelType;
            hostel.Address = model.Address;
            hostel.City = model.City;
            hostel.State = model.State;
            hostel.PinCode = model.PinCode;
            hostel.Description = model.Description;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hostel updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // DETAILS
        // =====================================

        public async Task<IActionResult> Details(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Id == id && h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            return View(hostel);
        }

        // =====================================
        // DELETE
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(h => h.Id == id && h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            return View(hostel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = await _context.Hostels
                .FirstOrDefaultAsync(h => h.Id == id && h.OwnerId == ownerId);

            if (hostel == null)
                return NotFound();

            _context.Hostels.Remove(hostel);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hostel deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}