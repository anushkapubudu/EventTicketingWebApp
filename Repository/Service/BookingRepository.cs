using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Repository.Service
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            return _context.SaveChangesAsync();
        }

        public Task DeleteAsync(Guid bookingId)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }
            return _context.SaveChangesAsync();
        }

        public Task<bool> ExistsAsync(Guid bookingId)
        {
            return _context.Bookings.AnyAsync(b => b.BookingId == bookingId);
        }

        public Task<List<Booking>> GetAllAsync()
        {
            return _context.Bookings
                .Include(b => b.User)
                .Include(b => b.PromotionalDiscount)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public Task<Booking?> GetByIdAsync(Guid bookingId)
        {
            return _context.Bookings
                .Include(b => b.User)
                .Include(b => b.PromotionalDiscount)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public Task<List<Booking>> GetByUserEmailAsync(string email)
        {
            return _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Event)
                    .ThenInclude(e => e.Venue)
                .Include(b => b.TicketType)
                .Include(b => b.PromotionalDiscount)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .Where(b => b.User != null && b.User.Email == email)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            return _context.SaveChangesAsync();
        }

        public async Task<List<Booking>> GetBookingsByOrganizerAsync(Guid organizerId)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Event)
                    .ThenInclude(e => e.Venue)
                .Include(b => b.TicketType)
                .Include(b => b.PromotionalDiscount)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .Where(b => b.Event != null && b.Event.OrganizerId == organizerId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetBookingsByOrganizerAndDateRangeAsync(Guid organizerId, DateTime startDate, DateTime endDate)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Event)
                    .ThenInclude(e => e.Venue)
                .Include(b => b.TicketType)
                .Include(b => b.PromotionalDiscount)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .Where(b => b.Event != null && 
                           b.Event.OrganizerId == organizerId &&
                           b.BookingDate >= startDate && 
                           b.BookingDate <= endDate)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
