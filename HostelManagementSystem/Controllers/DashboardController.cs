using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var ownerId = _userManager.GetUserId(User);

            var hostel = _context.Hostels
                .FirstOrDefault(h => h.OwnerId == ownerId);

            if (hostel == null)
            {
                return RedirectToAction("Create", "Hostel");
            }

            DashboardReportVM dashboard = new DashboardReportVM
            {
                TotalRooms = _context.Rooms
                    .Count(r => r.HostelId == hostel.Id),

                TotalBeds = _context.Beds
                    .Count(b => b.Room.HostelId == hostel.Id),

                OccupiedBeds = _context.Beds
                    .Count(b => b.Room.HostelId == hostel.Id && b.IsOccupied),

                AvailableBeds = _context.Beds
                    .Count(b => b.Room.HostelId == hostel.Id && !b.IsOccupied),

                ActiveResidents = _context.Residents
                    .Count(r => r.Bed.Room.HostelId == hostel.Id && r.IsActive),

                CheckedOutResidents = _context.Residents
                    .Count(r => r.Bed.Room.HostelId == hostel.Id && !r.IsActive),

                BlockedResidents = _context.Residents
                    .Count(r => r.Bed.Room.HostelId == hostel.Id && r.IsBlocked),

                TotalPayments = _context.Payments
                    .Where(p => p.Resident.Bed.Room.HostelId == hostel.Id)
                    .Sum(p => (decimal?)p.Amount) ?? 0,

                TodayCollection = _context.Payments
                    .Where(p =>
                        p.Resident.Bed.Room.HostelId == hostel.Id &&
                        p.PaymentDate.Date == DateTime.Today)
                    .Sum(p => (decimal?)p.Amount) ?? 0,

                ThisMonthCollection = _context.Payments
                    .Where(p =>
                        p.Resident.Bed.Room.HostelId == hostel.Id &&
                        p.PaymentDate.Month == DateTime.Today.Month &&
                        p.PaymentDate.Year == DateTime.Today.Year)
                    .Sum(p => (decimal?)p.Amount) ?? 0,

                PendingPayments = _context.Residents
                    .Count(r =>
                        r.Bed.Room.HostelId == hostel.Id &&
                        r.NextPaymentDate <= DateTime.Today &&
                        r.IsActive),

                RecentResidents = _context.Residents
                    .Include(r => r.Bed)
                        .ThenInclude(b => b.Room)
                    .Where(r => r.Bed.Room.HostelId == hostel.Id)
                    .OrderByDescending(r => r.Id)
                    .Take(5)
                    .ToList()
            };

            return View(dashboard);
        }
    }
}