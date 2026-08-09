using HostelManagementSystem.Data;
using HostelManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardReportVM dashboard = new DashboardReportVM
            {
                TotalRooms = _context.Rooms.Count(),

                TotalBeds = _context.Beds.Count(),

                OccupiedBeds = _context.Beds.Count(x => x.IsOccupied),

                AvailableBeds = _context.Beds.Count(x => !x.IsOccupied),

                ActiveResidents = _context.Residents.Count(x => x.IsActive),

                CheckedOutResidents = _context.Residents.Count(x => !x.IsActive),

                BlockedResidents = _context.Residents.Count(x => x.IsBlocked),

                TotalPayments = _context.Payments.Sum(x => (decimal?)x.Amount) ?? 0,

                TodayCollection = _context.Payments
                    .Where(x => x.PaymentDate.Date == DateTime.Today)
                    .Sum(x => (decimal?)x.Amount) ?? 0,

                ThisMonthCollection = _context.Payments
                    .Where(x => x.PaymentDate.Month == DateTime.Today.Month &&
                                x.PaymentDate.Year == DateTime.Today.Year)
                    .Sum(x => (decimal?)x.Amount) ?? 0,

                PendingPayments = _context.Residents
                    .Count(x => x.NextPaymentDate <= DateTime.Today && x.IsActive),

                RecentResidents = _context.Residents
                    .Include(r => r.Bed)
                        .ThenInclude(b => b.Room)
                    .OrderByDescending(r => r.Id)
                    .Take(5)
                    .ToList()
            };

            return View(dashboard);
        }
    }
}