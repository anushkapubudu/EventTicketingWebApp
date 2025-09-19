using EventTicketingWebApp.Models;
using EventTicketingWebApp.Repository;

namespace EventTicketingWebApp.Business.Services
{
    public class AdminService: Interfaces.IAdminService
    {
        private readonly IAdminRepository _repo;

        public AdminService(IAdminRepository repo)
        {
            _repo = repo;
        }

        public DashboardViewModel GetDashboardSummary()
        {
            return new DashboardViewModel
            {
                TotalUsers = _repo.GetTotalUsers(),
                TotalEvents = _repo.GetTotalEvents(),
                TotalTickets = _repo.GetTotalTickets(),
                PlatformRevenue = _repo.GetPlatformRevenue()
            };
        }
        public UserReportViewModel GetUserReport()
        {
            return _repo.GetUserReportWithTotals();
        }
    }
}
