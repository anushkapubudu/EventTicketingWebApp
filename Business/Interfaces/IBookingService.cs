using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IBookingService
    {
        // Get all bookings
        Task<IEnumerable<Booking>> GetAllBookingsAsync();

        // Get a single booking by Guid
        Task<Booking?> GetBookingByIdAsync(Guid id);

        // Create a new booking
        Task<Booking> CreateBookingAsync(Booking booking);

        // Update an existing booking
        Task<bool> UpdateBookingAsync(Booking booking);

        // Delete a booking
        Task<bool> DeleteBookingAsync(Guid id);
    }
}
