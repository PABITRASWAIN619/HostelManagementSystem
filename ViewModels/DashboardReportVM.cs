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

        public int PendingPayments { get; set; }

        public decimal TotalPayments { get; set; }

        public decimal TodayCollection { get; set; }

        public decimal ThisMonthCollection { get; set; }


        public List<Resident> RecentResidents { get; set; }
            = new List<Resident>();


        public List<Resident> DueResidents { get; set; }
            = new List<Resident>();
    }
}