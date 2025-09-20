using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<Ticket>> GetMyTicketsAsync(Guid customerId);
        Task<IEnumerable<Booking>> GetMyBookingsAsync(Guid customerId);
        Task<Booking?> GetBookingByIdAsync(Guid bookingId, Guid customerId);
        Task<Ticket?> GetTicketByIdAsync(Guid ticketId, Guid customerId);
        Task<bool> GenerateTicketsAsync(Guid bookingId);
    }
}

