using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IEventRepository
    {

        Task<List<Event>> SearchEventsAsync(string? search, string? venue, DateTime? date, string? category, List<string>? priceRange);
        Task<Event?> GetEventByIdAsync(Guid eventId);
        Task<List<Event>> GetAllEventsAsync();
        Task AddEventAsync(Event eventEntity);
        Task UpdateEventAsync(Event eventEntity);
        Task<bool> DeleteEventAsync(Guid eventId);
    }
}
