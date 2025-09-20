using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Services.Interfaces
{
    public interface IOrganizerService
    {
        // Event services
        EventsViewModel GetEventViewModel(Guid eventId);
        EventsViewModel GetNewEventViewModel(Guid organizerId);
        List<EventSummary> GetOrganizerEvents(Guid organizerId);
        bool CreateEvent(EventsViewModel model);
        bool UpdateEvent(EventsViewModel model);
        bool DeleteEvent(Guid eventId);

        // Dashboard services
        OrganizerDashboardViewModel GetDashboardData(Guid organizerId);

        // Profile services
        User GetOrganizerProfile(Guid organizerId);
        bool UpdateOrganizerProfile(User user);

        // Report services
        ReportViewModel GetReportViewModel(Guid organizerId);
        SalesReportData GenerateSalesReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId);
        List<AttendeeReportData> GenerateAttendeeReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId);
        byte[] GeneratePdfReport(string reportType, Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId);

        // Utility services
        List<CategoryDropdownItem> GetCategoryDropdownItems();
        List<VenueDropdownItem> GetVenueDropdownItems();
        List<EventDropdownItem> GetEventDropdownItems(Guid organizerId);
    }
}