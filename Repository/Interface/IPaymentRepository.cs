using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IPaymentRepository
    {
        // Booking operations
        Task<Booking?> GetBookingByIdAsync(Guid bookingId);
        Task<Booking?> GetBookingWithUserAndTicketsAsync(Guid bookingId);
        Task<bool> AddBookingAsync(Booking booking);
        Task<bool> UpdateBookingAsync(Booking booking);
        Task<bool> BookingExistsAsync(Guid bookingId);

        // Transaction operations
        Task<bool> AddTransactionAsync(Transaction transaction);
        Task<Transaction?> GetTransactionByBookingIdAsync(Guid bookingId);

        // Ticket operations
        Task<bool> AddTicketsAsync(IEnumerable<Ticket> tickets);
        Task<List<Ticket>> GetTicketsByBookingIdAsync(Guid bookingId);

        // User operations (for loyalty points)
        Task<User?> GetUserByIdAsync(Guid userId);
        Task<bool> UpdateUserAsync(User user);

        // Loyalty Points operations
        Task<bool> AddLoyaltyPointsTransactionAsync(LoyaltyPointsTransaction transaction);
        Task<List<LoyaltyPointsTransaction>> GetLoyaltyPointsTransactionsByUserIdAsync(Guid userId);

        // Save changes
        Task<int> SaveChangesAsync();
    }
}

