using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync();                       // Get all bookings
        Task<Booking?> GetByIdAsync(Guid bookingId);              // Get a booking by ID
        Task<List<Booking>> GetByUserEmailAsync(string email);   // Get all bookings for a user
        Task<List<Booking>> GetBookingsByOrganizerAsync(Guid organizerId); // Get bookings for organizer's events
        Task<List<Booking>> GetBookingsByOrganizerAndDateRangeAsync(Guid organizerId, DateTime startDate, DateTime endDate); // Get bookings by date range
        Task AddAsync(Booking booking);                          // Create a new booking
        Task UpdateAsync(Booking booking);                       // Update a booking
        Task DeleteAsync(Guid bookingId);                          // Delete a booking
        Task<bool> ExistsAsync(Guid bookingId);                   // Check if booking exists
    }
}
