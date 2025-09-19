using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all bookings
        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .ToListAsync();
        }

        // Get a booking by Id
        public async Task<Booking> GetBookingByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid booking Id");

            return await _context.Bookings
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.DiscountUsages)
                .Include(b => b.LoyaltyPointsTransactions)
                .FirstOrDefaultAsync(b => b.BookingId == id);
        }

        // Create a new booking
        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            if (booking.BookingDate < DateTime.UtcNow)
                throw new ArgumentException("Booking date cannot be in the past");

            if (booking.Tickets == null || !booking.Tickets.Any())
                throw new ArgumentException("Booking must have at least one ticket");

            // If a discount is applied, check if it exists
            if (booking.DiscountId != null)
            {
                var discountExists = await _context.PromotionalDiscounts.AnyAsync(d => d.DiscountId == booking.DiscountId);
                if (!discountExists)
                    throw new ArgumentException("Invalid discount Id");
            }

            booking.BookingId = Guid.NewGuid();
            booking.CreatedAt = DateTime.UtcNow;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        // Update an existing booking
        public async Task<bool> UpdateBookingAsync(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            var existingBooking = await _context.Bookings
                .Include(b => b.Tickets)
                .FirstOrDefaultAsync(b => b.BookingId == booking.BookingId);

            if (existingBooking == null)
                return false;

            if (booking.BookingDate < DateTime.UtcNow)
                throw new ArgumentException("Booking date cannot be in the past");

            if (booking.Tickets == null || !booking.Tickets.Any())
                throw new ArgumentException("Booking must have at least one ticket");

            if (booking.DiscountId != null)
            {
                var discountExists = await _context.PromotionalDiscounts.AnyAsync(d => d.DiscountId == booking.DiscountId);
                if (!discountExists)
                    throw new ArgumentException("Invalid discount Id");
            }

            // Update relevant fields
            existingBooking.BookingDate = booking.BookingDate;
            existingBooking.DiscountId = booking.DiscountId;
            existingBooking.ModifiedAt = DateTime.UtcNow;

            // Optional: update tickets if needed
            // This depends on your business logic

            _context.Bookings.Update(existingBooking);
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete a booking
        public async Task<bool> DeleteBookingAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid booking Id");

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
                return false;

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
