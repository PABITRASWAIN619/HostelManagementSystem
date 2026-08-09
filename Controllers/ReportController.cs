using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DASHBOARD REPORT =================

        public IActionResult Index()
        {
            DashboardReportVM report = new DashboardReportVM
            {
                TotalRooms = _context.Rooms.Count(),

                TotalBeds = _context.Beds.Count(),

                OccupiedBeds = _context.Beds.Count(x => x.IsOccupied),

                AvailableBeds = _context.Beds.Count(x => !x.IsOccupied),

                ActiveResidents = _context.Residents.Count(x => x.IsActive),

                CheckedOutResidents = _context.Residents.Count(x => !x.IsActive),

                TotalPayments = _context.Payments.Sum(x => (decimal?)x.Amount) ?? 0,

                TodayCollection = _context.Payments
                    .Where(x => x.PaymentDate.Date == DateTime.Today)
                    .Sum(x => (decimal?)x.Amount) ?? 0,

                ThisMonthCollection = _context.Payments
                    .Where(x => x.PaymentDate.Month == DateTime.Today.Month &&
                                x.PaymentDate.Year == DateTime.Today.Year)
                    .Sum(x => (decimal?)x.Amount) ?? 0
            };

            return View(report);
        }

        // ================= OCCUPANCY REPORT =================

        public IActionResult Occupancy()
        {
            var rooms = _context.Rooms
                .Include(r => r.Beds)
                    .ThenInclude(b => b.Resident)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.RoomNumber)
                .ToList();

            return View(rooms);
        }
    }
}