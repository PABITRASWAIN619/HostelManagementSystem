using HostelManagementSystem.Models;

namespace HostelManagementSystem.ViewModels
{
    public class DashboardReportVM
    {
        public int TotalRooms { get; set; }

        public int TotalBeds { get; set; }

        public int OccupiedBeds { get; set; }

        public int AvailableBeds { get; set; }

        public int ActiveResidents { get; set; }

        public int CheckedOutResidents { get; set; }

        public int BlockedResidents { get; set; }

        // ADD THIS PROPERTY
        public int PendingPayments { get; set; }

        public decimal TotalPayments { get; set; }

        public decimal TodayCollection { get; set; }

        public decimal ThisMonthCollection { get; set; }

        public List<Resident> RecentResidents { get; set; } = new();

        public List<Resident> DueResidents { get; set; } = new();
        public int DueSoon { get; set; }

        public int OverDue { get; set; }

        public int PaidResidents { get; set; }
    }
}