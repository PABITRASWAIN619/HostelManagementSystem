using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HostelManagementSystem.Controllers
{
    [Authorize(Roles = "Owner")]
    public class RulesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================
        // LIST RULES
        // ==========================
        public IActionResult Index()
        {
            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return RedirectToAction("Login", "Owner");
            }

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            var rules = _context.Rules
                .Where(r => r.HostelId == hostel.Id)
                .OrderBy(r => r.Id)
                .ToList();

            return View(rules);
        }

        // ==========================
        // ADD DEFAULT RULES
        // ==========================
        public IActionResult AddDefaultRules()
        {
            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            // Prevent duplicate default rules
            if (_context.Rules.Any(r => r.HostelId == hostel.Id))
            {
                TempData["Success"] = "Rules already exist for this hostel.";
                return RedirectToAction(nameof(Index));
            }

            var rules = new List<Rule>
            {
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Gate Closing Time",
                    Description = "Hostel gate closes at 10:00 PM. Residents returning late must obtain prior permission."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Visitor Policy",
                    Description = "Visitors are allowed only between 10:00 AM and 6:00 PM and must register at reception."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Monthly Fee Payment",
                    Description = "Hostel fees must be paid on or before the 5th of every month."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Cleanliness",
                    Description = "Residents must keep their rooms and common areas neat and clean."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Smoking & Alcohol",
                    Description = "Smoking, alcohol, and illegal substances are strictly prohibited."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Noise Control",
                    Description = "Maintain silence between 10:00 PM and 6:00 AM."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Electricity Usage",
                    Description = "Switch off lights, fans, and AC when leaving the room."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Room Damage",
                    Description = "Residents are responsible for any damage caused to hostel property."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "ID Card",
                    Description = "Hostel ID card must be carried at all times."
                },
                new Rule
                {
                    HostelId = hostel.Id,
                    Title = "Cooking in Rooms",
                    Description = "Cooking inside hostel rooms using gas or electric appliances is not allowed."
                }
            };

            _context.Rules.AddRange(rules);
            _context.SaveChanges();

            TempData["Success"] = "Default hostel rules added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // CREATE (GET)
        // ==========================
        public IActionResult Create()
        {
            return View();
        }

        // ==========================
        // CREATE (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Rule rule)
        {
            if (!ModelState.IsValid)
            {
                return View(rule);
            }

            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Dashboard", "Owner");
            }

            rule.HostelId = hostel.Id;

            _context.Rules.Add(rule);
            _context.SaveChanges();

            TempData["Success"] = "Rule Added Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // EDIT (GET)
        // ==========================
        public IActionResult Edit(int id)
        {
            var rule = _context.Rules.Find(id);

            if (rule == null)
            {
                return NotFound();
            }

            return View(rule);
        }

        // ==========================
        // EDIT (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Rule rule)
        {
            if (!ModelState.IsValid)
            {
                return View(rule);
            }

            _context.Rules.Update(rule);
            _context.SaveChanges();

            TempData["Success"] = "Rule Updated Successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // DELETE
        // ==========================
        public IActionResult Delete(int id)
        {
            var rule = _context.Rules.Find(id);

            if (rule == null)
            {
                TempData["Success"] = "Rule Not Found.";
                return RedirectToAction(nameof(Index));
            }

            _context.Rules.Remove(rule);
            _context.SaveChanges();

            TempData["Success"] = "Rule Deleted Successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}