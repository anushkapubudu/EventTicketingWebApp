using EventTicketingWebApp.Models;
using EventTicketingWebApp.Models.ViewModels;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IAdminService
    {
        DashboardViewModel GetDashboardSummary();
        UserReportViewModel GetUserReport();
        Task<SalesReportViewModel> GetSalesReportAsync(DateTime startDate, DateTime endDate);
        Task<EventReportViewModel> GetEventReportAsync(DateTime startDate, DateTime endDate);
    }
}
