using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class BedController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BedController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================
        // BED LIST
        // ==========================

        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);

            var beds = _context.Beds
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                .Include(b => b.Resident)
                .Where(b => b.Room.Hostel.OwnerId == ownerId)
                .OrderBy(b => b.Room.Floor)
                .ThenBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .ToList();

            return View(beds);
        }

        // ==========================
        // BED DETAILS
        // ==========================

        public IActionResult Details(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var bed = _context.Beds
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                .Include(b => b.Resident)
                .FirstOrDefault(b =>
                    b.Id == id &&
                    b.Room.Hostel.OwnerId == ownerId);

            if (bed == null)
                return NotFound();

            return View(bed);
        }

        // ==========================
        // BED STATUS
        // ==========================

        [HttpPost]
        public IActionResult ChangeStatus(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var bed = _context.Beds
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hostel)
                .FirstOrDefault(b =>
                    b.Id == id &&
                    b.Room.Hostel.OwnerId == ownerId);

            if (bed == null)
                return NotFound();

            bed.IsOccupied = !bed.IsOccupied;

            _context.SaveChanges();

            TempData["Success"] = "Bed status updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}