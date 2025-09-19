using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IEventService
    {
        Task<List<Event>> SearchEventsAsync(string? venue, DateTime? date, string? category, List<string>? priceRange);
        Task<Event?> GetEventByIdAsync(Guid eventId);
        Task<List<Event>> GetAllEventsAsync();
        Task AddEventAsync(Event eventEntity);
        Task UpdateEventAsync(Event eventEntity);
        Task DeleteEventAsync(Guid eventId);
    }
}
