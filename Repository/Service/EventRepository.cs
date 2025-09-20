using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EventTicketingWebApp.Repository.Service
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context;
        public EventRepository(ApplicationDbContext context) => _context = context;

        public async Task AddEventAsync(Event eventEntity)
        {
            _context.Events.Add(eventEntity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteEventAsync(Guid eventId)
        {
            var eventEntity = await _context.Events.FindAsync(eventId);
            if (eventEntity == null)
                return false;
            
            _context.Events.Remove(eventEntity);
            await _context.SaveChangesAsync();
            return true;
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
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.EventId == eventId);
        }
        
        public async Task<List<Event>> SearchEventsAsync(string? search, string? venue, DateTime? date, string? category, List<string>? priceRange)
        {
            var query = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Include(e => e.Organizer)
                .Where(e => e.Status == EventStatus.Published); // Only Published events

            // Search functionality
            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(e => 
                    e.Title.ToLower().Contains(searchLower) ||
                    e.Description.ToLower().Contains(searchLower) ||
                    e.Venue.Name.ToLower().Contains(searchLower) ||
                    e.Category.Name.ToLower().Contains(searchLower)
                );
            }

            if (!string.IsNullOrEmpty(venue))
                query = query.Where(e => e.Venue.Name.ToLower().Contains(venue.ToLower()));
            if (date.HasValue)
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                var nextWeek = today.AddDays(7);
                var nextMonth = today.AddDays(30);
                
                if (date.Value.Date == today)
                {
                    // Today: show events happening today
                    query = query.Where(e => e.Date.Date == today);
                }
                else if (date.Value.Date == tomorrow)
                {
                    // Tomorrow: show events happening tomorrow
                    query = query.Where(e => e.Date.Date == tomorrow);
                }
                else if (date.Value.Date == nextWeek)
                {
                    // This Week: show events happening within the next 7 days
                    query = query.Where(e => e.Date.Date >= today && e.Date.Date <= nextWeek);
                }
                else if (date.Value.Date == nextMonth)
                {
                    // This Month: show events happening within the next 30 days
                    query = query.Where(e => e.Date.Date >= today && e.Date.Date <= nextMonth);
                }
                else
                {
                    // Exact date match for other cases
                    query = query.Where(e => e.Date.Date == date.Value.Date);
                }
            }
            if (!string.IsNullOrEmpty(category))
                query = query.Where(e => e.Category.Name.ToLower().Contains(category.ToLower()));
            if (priceRange != null && priceRange.Any())
            {
                query = query.Where(e => 
                    (priceRange.Contains("0-50") && e.TicketTypes.Any(t => t.Price >= 0 && t.Price <= 50)) ||
                    (priceRange.Contains("50-100") && e.TicketTypes.Any(t => t.Price > 50 && t.Price <= 100)) ||
                    (priceRange.Contains("100-200") && e.TicketTypes.Any(t => t.Price > 100 && t.Price <= 200)) ||
                    (priceRange.Contains("200+") && e.TicketTypes.Any(t => t.Price > 200))
                );
            }

            var results = await query.ToListAsync();
            Console.WriteLine($"SearchEventsAsync returned {results.Count} events for search: {search}, venue: {venue}, date: {date}, category: {category}, priceRange: {string.Join(",", priceRange ?? new List<string>())}");
            return results;
        }

        public async Task UpdateEventAsync(Event eventEntity)
        {
            _context.Events.Update(eventEntity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Event>> GetOrganizerEventsAsync(Guid organizerId)
        {
            return await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Include(e => e.Organizer)
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task AddTicketTypeAsync(TicketType ticketType)
        {
            _context.TicketTypes.Add(ticketType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTicketTypeAsync(TicketType ticketType)
        {
            _context.TicketTypes.Update(ticketType);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteTicketTypeAsync(Guid ticketTypeId)
        {
            var ticketType = await _context.TicketTypes.FindAsync(ticketTypeId);
            if (ticketType == null)
                return false;
            
            _context.TicketTypes.Remove(ticketType);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
