using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= ROOM LIST =================

        public IActionResult Index()
        {
            var rooms = _context.Rooms
                .Include(r => r.Beds)
                .Include(r => r.Hostel)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.RoomNumber)
                .ToList();

            return View(rooms);
        }

        // ================= ROOM DETAILS =================

        public IActionResult Details(int id)
        {
            var room = _context.Rooms
                .Include(r => r.Beds)
                .ThenInclude(b => b.Resident)
                .FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // ================= CREATE =================

        [HttpGet]
        public IActionResult Create()
        {
            var hostel = _context.Hostels.FirstOrDefault();

            if (hostel == null)
            {
                TempData["Error"] = "Please create Hostel Information first.";
                return RedirectToAction("Create", "Hostel");
            }

            var room = new Room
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
            if (!ModelState.IsValid)
            {
                return View(room);
            }

            _context.Rooms.Add(room);
            _context.SaveChanges();

            // Automatically Create Beds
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
            var room = _context.Rooms.Find(id);

            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Room room)
        {
            if (!ModelState.IsValid)
            {
                return View(room);
            }

            _context.Rooms.Update(room);
            _context.SaveChanges();

            TempData["Success"] = "Room Updated Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var room = _context.Rooms
                .FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = _context.Rooms
                .FirstOrDefault(r => r.Id == id);

            if (room != null)
            {
                var beds = _context.Beds
                    .Where(b => b.RoomId == room.Id)
                    .ToList();

                _context.Beds.RemoveRange(beds);

                _context.Rooms.Remove(room);

                _context.SaveChanges();

                TempData["Success"] = "Room Deleted Successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}