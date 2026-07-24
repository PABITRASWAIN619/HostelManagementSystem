using HostelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class BedController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BedController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var beds = _context.Beds
                .Include(b => b.Room)
                .ThenInclude(r => r.Hostel)
                .Include(b => b.Resident)
                .OrderBy(b => b.Room.Floor)
                .ThenBy(b => b.Room.RoomNumber)
                .ThenBy(b => b.BedNumber)
                .ToList();

            return View(beds);
        }
    }
}