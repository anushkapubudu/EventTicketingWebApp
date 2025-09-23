using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IEventRepository
    {
        Task<List<Event>> SearchEventsAsync(string? search, string? venue, DateTime? date, string? category, List<string>? priceRange);
        Task<Event?> GetEventByIdAsync(Guid eventId);
        Task<List<Event>> GetAllEventsAsync();
        Task<List<Event>> GetOrganizerEventsAsync(Guid organizerId);
        Task AddEventAsync(Event eventEntity);
        Task UpdateEventAsync(Event eventEntity);
        Task<bool> DeleteEventAsync(Guid eventId);
        Task<List<TicketType>> GetTicketTypesByEventIdAsync(Guid eventId);
        Task AddTicketTypeAsync(TicketType ticketType);
        Task UpdateTicketTypeAsync(TicketType ticketType);
        Task<bool> HasTicketTypeBookingsAsync(Guid ticketTypeId);
        Task<bool> DeleteTicketTypeAsync(Guid ticketTypeId);
    }
}
