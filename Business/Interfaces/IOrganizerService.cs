using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models.ViewModels;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IOrganizerService
    {
        /// <summary>
        /// Get dashboard statistics for an organizer
        /// </summary>
        Task<OrganizerDashboardViewModel> GetDashboardStatsAsync(Guid organizerId);

        /// <summary>
        /// Get all events for a specific organizer
        /// </summary>
        Task<List<Event>> GetOrganizerEventsAsync(Guid organizerId);

        /// <summary>
        /// Create a new event with ticket types
        /// </summary>
        Task<bool> CreateEventWithTicketTypesAsync(Event eventEntity, List<TicketType> ticketTypes);

        /// <summary>
        /// Update an existing event with ticket types
        /// </summary>
        Task<bool> UpdateEventWithTicketTypesAsync(Event eventEntity, List<TicketType> ticketTypes);

        /// <summary>
        /// Delete an event and its associated ticket types
        /// </summary>
        Task<bool> DeleteEventAsync(Guid eventId, Guid organizerId);

        /// <summary>
        /// Get organizer profile information
        /// </summary>
        Task<User?> GetOrganizerProfileAsync(Guid organizerId);

        /// <summary>
        /// Update organizer profile information
        /// </summary>
        Task<bool> UpdateOrganizerProfileAsync(User organizer);

        /// <summary>
        /// Generate sales report for organizer's events
        /// </summary>
        Task<OrganizerReportViewModel> GenerateSalesReportAsync(Guid organizerId, DateTime startDate, DateTime endDate);

        /// <summary>
        /// Get revenue report for organizer's events
        /// </summary>
        Task<OrganizerReportViewModel> GenerateRevenueReportAsync(Guid organizerId, DateTime startDate, DateTime endDate);
    }
}
