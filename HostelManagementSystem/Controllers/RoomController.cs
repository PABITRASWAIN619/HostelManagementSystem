using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoomController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================= ROOM LIST =================

        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);

            var rooms = _context.Rooms
                .Include(r => r.Hostel)
                .Include(r => r.Beds)
                .Where(r => r.Hostel.OwnerId == ownerId)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.RoomNumber)
                .ToList();

            return View(rooms);
        }

        // ================= ROOM DETAILS =================

        public IActionResult Details(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var room = _context.Rooms
                .Include(r => r.Hostel)
                .Include(r => r.Beds)
                    .ThenInclude(b => b.Resident)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Hostel.OwnerId == ownerId);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // ================= CREATE =================

        [HttpGet]
        public IActionResult Create()
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                TempData["Error"] = "Please create your hostel first.";
                return RedirectToAction("Create", "Hostel");
            }

            Room room = new Room
            {
                HostelId = hostel.Id,
                IsActive = true
            };

            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Room room)
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.Id == room.HostelId && h.OwnerId == ownerId);

            if (hostel == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(room);

            _context.Rooms.Add(room);
            _context.SaveChanges();

            // Create Beds Automatically

            for (int i = 1; i <= room.TotalBeds; i++)
            {
                _context.Beds.Add(new Bed
                {
                    RoomId = room.Id,
                    BedNumber = $"Bed {i}",
                    IsOccupied = false
                });
            }

            _context.SaveChanges();

            TempData["Success"] = "Room Added Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT =================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var room = _context.Rooms
                .Include(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Hostel.OwnerId == ownerId);

            if (room == null)
                return NotFound();

            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Room room)
        {
            var ownerId = _userManager.GetUserId(User);

            var existingRoom = _context.Rooms
                .Include(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == room.Id &&
                    r.Hostel.OwnerId == ownerId);

            if (existingRoom == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(room);

            existingRoom.RoomNumber = room.RoomNumber;
            existingRoom.Floor = room.Floor;
            existingRoom.RoomType = room.RoomType;
            existingRoom.TotalBeds = room.TotalBeds;
            existingRoom.MonthlyRent = room.MonthlyRent;
            existingRoom.IsActive = room.IsActive;

            _context.SaveChanges();

            TempData["Success"] = "Room Updated Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var room = _context.Rooms
                .Include(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Hostel.OwnerId == ownerId);

            if (room == null)
                return NotFound();

            return View(room);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ownerId = _userManager.GetUserId(User);

            var room = _context.Rooms
                .Include(r => r.Hostel)
                .FirstOrDefault(r =>
                    r.Id == id &&
                    r.Hostel.OwnerId == ownerId);

            if (room == null)
                return NotFound();

            var beds = _context.Beds
                .Where(b => b.RoomId == room.Id)
                .ToList();

            _context.Beds.RemoveRange(beds);

            _context.Rooms.Remove(room);

            _context.SaveChanges();

            TempData["Success"] = "Room Deleted Successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}