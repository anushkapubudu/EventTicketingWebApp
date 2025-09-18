using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IEventService
    {
        /// <summary>
        /// Get all events (for admin view)
        /// </summary>
        Task<List<AdminEventViewModel>> GetAllEventsAsync();

        /// <summary>
        /// Get a single event by ID
        /// </summary>
        Task<AdminEventViewModel> GetEventByIdAsync(Guid eventId);

        /// <summary>
        /// Create a new event
        /// </summary>
        Task<bool> CreateEventAsync(AdminEventViewModel model);

        /// <summary>
        /// Update an existing event
        /// </summary>
        Task<bool> UpdateEventAsync(AdminEventViewModel model);

        /// <summary>
        /// Delete an event by ID
        /// </summary>
        Task<bool> DeleteEventAsync(Guid eventId);
        
    }
}
