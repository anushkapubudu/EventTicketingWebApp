using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Repository.Interface;

namespace EventTicketingWebApp.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        }

        // Get all bookings
        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _bookingRepository.GetAllAsync();
        }

        // Get a booking by Id
        public async Task<Booking?> GetBookingByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid booking Id");

            return await _bookingRepository.GetByIdAsync(id);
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

            // Note: Complex validation logic that requires direct database access
            // This should be moved to a dedicated validation service or repository
            // For now, we'll use the repository for the main operation

            booking.BookingId = Guid.NewGuid();
            booking.CreatedAt = DateTime.UtcNow;

            await _bookingRepository.AddAsync(booking);
            return booking;
        }

        // Update an existing booking
        public async Task<bool> UpdateBookingAsync(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            var existingBooking = await _bookingRepository.GetByIdAsync(booking.BookingId);

            if (existingBooking == null)
                return false;

            if (booking.BookingDate < DateTime.UtcNow)
                throw new ArgumentException("Booking date cannot be in the past");

            if (booking.Tickets == null || !booking.Tickets.Any())
                throw new ArgumentException("Booking must have at least one ticket");

            // Note: Complex validation logic that requires direct database access
            // This should be moved to a dedicated validation service or repository

            // Update relevant fields
            existingBooking.BookingDate = booking.BookingDate;
            existingBooking.DiscountId = booking.DiscountId;
            existingBooking.ModifiedAt = DateTime.UtcNow;

            // Optional: update tickets if needed
            // This depends on your business logic

            await _bookingRepository.UpdateAsync(existingBooking);
            return true;
        }

        // Delete a booking
        public async Task<bool> DeleteBookingAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid booking Id");

            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
                return false;

            await _bookingRepository.DeleteAsync(id);
            return true;
        }
    }
}
