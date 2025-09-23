using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IEventService
    {
        /// <summary>
        /// Search for events based on various criteria.
        /// </summary>
        Task<List<Event>> SearchEventsAsync(string? search, string? venue, DateTime? date, string? category, List<string>? priceRange);

        /// <summary>
        /// Get a single event by ID for detailed view.
        /// </summary>
        Task<Event?> GetEventByIdAsync(Guid eventId);

        /// <summary>
        /// Get a list of all events.
        /// </summary>
        Task<List<Event>> GetAllEventsAsync();

        /// <summary>
        /// Add a new event to the system.
        /// </summary>
        Task AddEventAsync(Event eventEntity);

        /// <summary>
        /// Update an existing event.
        /// </summary>
        Task UpdateEventAsync(Event eventEntity);

        /// <summary>
        /// Delete an event by ID.
        /// </summary>
        Task<bool> DeleteEventAsync(Guid eventId);
    }
}
