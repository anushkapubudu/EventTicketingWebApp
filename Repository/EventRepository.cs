using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EventTicketingWebApp.Repository
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context;
        public EventRepository(ApplicationDbContext context) => _context = context;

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
            return await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Include(e => e.Organizer)
                .Where(e => e.Status == EventStatus.Published)
                .ToListAsync();
        }


        public Task<Event?> GetEventByIdAsync(Guid eventId)
        {
            return _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .FirstOrDefaultAsync(e => e.EventId == eventId);
        }
        
        public async Task<List<Event>> SearchEventsAsync(string? venue, DateTime? date, string? category, List<string>? priceRange)
        {
            var query = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Include(e => e.Organizer)
                .Where(e => e.Status == EventStatus.Published); // Only Published events

            if (!string.IsNullOrEmpty(venue))
                query = query.Where(e => e.Venue.Name.ToLower().Contains(venue.ToLower()));
            if (date.HasValue)
                query = query.Where(e => e.Date.Date == date.Value.Date);
            if (!string.IsNullOrEmpty(category))
                query = query.Where(e => e.Category.Name.ToLower().Contains(category.ToLower()));
            if (priceRange != null && priceRange.Any())
            {
                if (priceRange.Contains("0-50"))
                    query = query.Where(e => e.TicketTypes.Any(t => t.Price >= 0 && t.Price <= 50));
                if (priceRange.Contains("50-100"))
                    query = query.Where(e => e.TicketTypes.Any(t => t.Price > 50 && t.Price <= 100));
                if (priceRange.Contains("100-200"))
                    query = query.Where(e => e.TicketTypes.Any(t => t.Price > 100 && t.Price <= 200));
                if (priceRange.Contains("200+"))
                    query = query.Where(e => e.TicketTypes.Any(t => t.Price > 200));
            }

            var results = await query.ToListAsync();
            Console.WriteLine($"SearchEventsAsync returned {results.Count} events for venue: {venue}, date: {date}, category: {category}, priceRange: {string.Join(",", priceRange ?? new List<string>())}");
            return results;
        }

        public Task UpdateEventAsync(Event eventEntity)
        {
            throw new NotImplementedException();
        }
    }
}
