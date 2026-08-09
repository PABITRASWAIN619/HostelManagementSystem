using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HostelManagementSystem.Controllers
{
    public class DailyMenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DailyMenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================
        // INDEX (Today's Menu)
        // ==========================
        public IActionResult Index()
        {
            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            var menu = _context.DailyMenus
                .FirstOrDefault(m =>
                    m.HostelId == hostel.Id &&
                    m.MenuDate.Date == DateTime.Today);

            return View(menu);
        }

        // ==========================
        // CREATE (GET)
        // ==========================
        public IActionResult Create()
        {
            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            var todayMenu = _context.DailyMenus
                .FirstOrDefault(m =>
                    m.HostelId == hostel.Id &&
                    m.MenuDate.Date == DateTime.Today);

            if (todayMenu != null)
            {
                return RedirectToAction(nameof(Edit), new { id = todayMenu.Id });
            }

            return View(new DailyMenu
            {
                MenuDate = DateTime.Today
            });
        }

        // ==========================
        // CREATE (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DailyMenu menu)
        {
            if (!ModelState.IsValid)
            {
                return View(menu);
            }

            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            bool exists = _context.DailyMenus.Any(m =>
                m.HostelId == hostel.Id &&
                m.MenuDate.Date == DateTime.Today);

            if (exists)
            {
                TempData["Error"] = "Today's menu already exists.";
                return RedirectToAction(nameof(Index));
            }

            menu.HostelId = hostel.Id;
            menu.MenuDate = DateTime.Today;

            _context.DailyMenus.Add(menu);
            _context.SaveChanges();

            TempData["Success"] = "Today's menu created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // EDIT (GET)
        // ==========================
        public IActionResult Edit(int id)
        {
            var menu = _context.DailyMenus.Find(id);

            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // ==========================
        // EDIT (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DailyMenu menu)
        {
            if (!ModelState.IsValid)
            {
                return View(menu);
            }

            _context.DailyMenus.Update(menu);
            _context.SaveChanges();

            TempData["Success"] = "Menu updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // DELETE (GET)
        // ==========================
        public IActionResult Delete(int id)
        {
            var menu = _context.DailyMenus.Find(id);

            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // ==========================
        // DELETE (POST)
        // ==========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var menu = _context.DailyMenus.Find(id);

            if (menu == null)
            {
                return NotFound();
            }

            _context.DailyMenus.Remove(menu);
            _context.SaveChanges();

            TempData["Success"] = "Menu deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}