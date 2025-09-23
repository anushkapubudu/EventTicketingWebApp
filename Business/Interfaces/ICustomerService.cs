using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface ICustomerService
    {
        Task<User?> GetCustomerByIdAsync(Guid customerId);
        Task<bool> UpdateProfileAsync(User customer);
        Task<IEnumerable<Ticket>> GetMyTicketsAsync(Guid customerId);
        Task<IEnumerable<Booking>> GetMyBookingsAsync(Guid customerId);
        Task<Booking?> GetBookingByIdAsync(Guid bookingId, Guid customerId);
        Task<Ticket?> GetTicketByIdAsync(Guid ticketId, Guid customerId);
        Task<bool> BookTicketAsync(Guid customerId, Guid eventId, Guid ticketTypeId, int quantity);
        Task<int> GetLoyaltyPointsAsync(Guid customerId);
        Task<bool> RedeemLoyaltyPointsAsync(Guid customerId, int points);


    }
}
