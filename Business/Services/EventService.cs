using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Repository;
using Microsoft.Extensions.Logging;

namespace EventTicketingWebApp.Business.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        public EventService(IEventRepository eventRepository) => _eventRepository = eventRepository;

        public Task AddEventAsync(Event eventEntity)
        {
            throw new NotImplementedException();
        }

        public Task DeleteEventAsync(Guid eventId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            return await _eventRepository.GetAllEventsAsync();
        }

        public async Task<Event?> GetEventByIdAsync(Guid eventId)
        {
            return await _eventRepository.GetEventByIdAsync(eventId);
        }

        public Task<List<Event>> SearchEventsAsync(string? venue, DateTime? date, string? category, List<string>? priceRange)
        {
            // Add business logic here if needed
            return _eventRepository.SearchEventsAsync(venue, date, category, priceRange);
        }

        public Task UpdateEventAsync(Event eventEntity)
        {
            throw new NotImplementedException();
        }
    }
}
