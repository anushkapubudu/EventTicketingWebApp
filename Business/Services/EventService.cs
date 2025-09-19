using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.Extensions.Logging;

namespace EventTicketingWebApp.Business.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly ILogger<EventService> _logger;

        public EventService(IEventRepository eventRepository, ILogger<EventService> logger)
        {
            _eventRepository = eventRepository;
            _logger = logger;
        }

        public async Task AddEventAsync(Event eventEntity)
        {
            await _eventRepository.AddEventAsync(eventEntity);
        }

        public async Task<bool> DeleteEventAsync(Guid eventId)
        {
            return await _eventRepository.DeleteEventAsync(eventId);
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            return await _eventRepository.GetAllEventsAsync();
        }

        public async Task<Event?> GetEventByIdAsync(Guid eventId)
        {
            return await _eventRepository.GetEventByIdAsync(eventId);
        }

        public async Task<List<Event>> SearchEventsAsync(string? search, string? venue, DateTime? date, string? category, List<string>? priceRange)
        {
            // The repository handles the search logic based on the provided parameters.
            return await _eventRepository.SearchEventsAsync(search, venue, date, category, priceRange);
        }

        public async Task UpdateEventAsync(Event eventEntity)
        {
            await _eventRepository.UpdateEventAsync(eventEntity);
        }
    }
}
