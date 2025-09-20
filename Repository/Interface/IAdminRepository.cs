using EventTicketingWebApp.Models;
using EventTicketingWebApp.Models.ViewModels;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IAdminRepository
    {
        int GetTotalUsers();
        int GetTotalEvents();
        int GetTotalTickets();
        decimal GetPlatformRevenue();
        List<UserDetails> GetUserReport();
        UserReportViewModel GetUserReportWithTotals();
        Task<SalesReportViewModel> GetSalesReportAsync(DateTime startDate, DateTime endDate);
        Task<EventReportViewModel> GetEventReportAsync(DateTime startDate, DateTime endDate);
    }
}
