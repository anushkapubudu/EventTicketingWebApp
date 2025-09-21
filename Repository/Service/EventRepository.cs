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
                var endOfYear = new DateTime(today.Year, 12, 31);
                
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
                else if (date.Value.Date == endOfYear)
                {
                    // This Year: show events happening within the current year
                    query = query.Where(e => e.Date.Date >= today && e.Date.Year == today.Year);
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
                    (priceRange.Contains("0-1000") && e.TicketTypes.Any(t => t.Price >= 0 && t.Price <= 1000)) ||
                    (priceRange.Contains("1000-2000") && e.TicketTypes.Any(t => t.Price > 1000 && t.Price <= 2000)) ||
                    (priceRange.Contains("2000-5000") && e.TicketTypes.Any(t => t.Price > 2000 && t.Price <= 5000)) ||
                    (priceRange.Contains("5000+") && e.TicketTypes.Any(t => t.Price > 5000))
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

        public async Task<List<TicketType>> GetTicketTypesByEventIdAsync(Guid eventId)
        {
            return await _context.TicketTypes
                .Where(tt => tt.EventId == eventId)
                .ToListAsync();
        }

        public async Task AddTicketTypeAsync(TicketType ticketType)
        {
            _context.TicketTypes.Add(ticketType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTicketTypeAsync(TicketType ticketType)
        {
            var existingTicketType = await _context.TicketTypes.FindAsync(ticketType.TicketTypeId);
            if (existingTicketType != null)
            {
                existingTicketType.Name = ticketType.Name;
                existingTicketType.Description = ticketType.Description;
                existingTicketType.Price = ticketType.Price;
                existingTicketType.AvailableQuantity = ticketType.AvailableQuantity;
                existingTicketType.TotalQuantity = ticketType.TotalQuantity;
                existingTicketType.SaleStartDate = ticketType.SaleStartDate;
                existingTicketType.SaleEndDate = ticketType.SaleEndDate;
                existingTicketType.ModifiedAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasTicketTypeBookingsAsync(Guid ticketTypeId)
        {
            return await _context.Bookings
                .AnyAsync(b => b.TicketTypeId == ticketTypeId);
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
