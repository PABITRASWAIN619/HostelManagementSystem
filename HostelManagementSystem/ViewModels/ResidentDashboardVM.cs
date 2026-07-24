using HostelManagementSystem.Models;

namespace HostelManagementSystem.ViewModels
{
    public class ResidentDashboardVM
    {
        public Resident Resident { get; set; }

        public DailyMenu? TodayMenu { get; set; }

        public List<Rule> Rules { get; set; } = new();

        public List<Payment> Payments { get; set; } = new();

        public bool RentDueSoon { get; set; }

        public bool RentOverDue { get; set; }

        public int RemainingDays { get; set; }
    }
}