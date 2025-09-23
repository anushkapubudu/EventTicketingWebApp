using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Models.ViewModels;
using EventTicketingWebApp.Repository.Interface;

namespace EventTicketingWebApp.Business.Services
{
    public class AdminService: IAdminService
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

        public async Task<SalesReportViewModel> GetSalesReportAsync(DateTime startDate, DateTime endDate)
        {
            return await _repo.GetSalesReportAsync(startDate, endDate);
        }

        public async Task<EventReportViewModel> GetEventReportAsync(DateTime startDate, DateTime endDate)
        {
            return await _repo.GetEventReportAsync(startDate, endDate);
        }
    }
}
