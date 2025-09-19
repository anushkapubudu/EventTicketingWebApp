using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Repository.Interface;

namespace EventTicketingWebApp.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IEventRepository _eventRepository;

        public CustomerService(IUserRepository userRepository, IBookingRepository bookingRepository, IEventRepository eventRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
            _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        }

        #region Customer Operations

        public async Task<User?> GetCustomerByIdAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            return await _userRepository.GetUserByIdAsync(customerId);
        }

        public async Task<bool> UpdateProfileAsync(User customer)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            if (customer.UserId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            var existing = await _userRepository.GetUserByIdAsync(customer.UserId);
            if (existing == null || existing.Role != UserRole.Customer)
                throw new InvalidOperationException("Customer not found or invalid role");

            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.PhoneNumber = customer.PhoneNumber;

            return await _userRepository.UpdateUserAsync(existing);
        }

        public async Task<int> GetLoyaltyPointsAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            var user = await _userRepository.GetUserByIdAsync(customerId);
            return user?.LoyaltyPointsBalance ?? 0;
        }

        public async Task<bool> RedeemLoyaltyPointsAsync(Guid customerId, int points)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");
            if (points <= 0) throw new ArgumentException("Points must be greater than zero");

            var user = await _userRepository.GetUserByIdAsync(customerId);
            if (user == null) throw new InvalidOperationException("Customer not found");
            if (user.LoyaltyPointsBalance < points) throw new InvalidOperationException("Insufficient loyalty points");

            user.LoyaltyPointsBalance -= points;
            return await _userRepository.UpdateUserAsync(user);
        }

        #endregion

        #region Booking Operations

        public async Task<bool> BookTicketAsync(Guid customerId, Guid eventId, Guid ticketTypeId, int quantity)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");
            if (eventId == Guid.Empty) throw new ArgumentException("Invalid event ID");
            if (ticketTypeId == Guid.Empty) throw new ArgumentException("Invalid ticket type ID");
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero");

            // Note: This method requires complex business logic that involves multiple entities
            // For now, we'll keep the existing implementation but mark it for future refactoring
            // This should be moved to a dedicated BookingService that handles the complex transaction logic
            throw new NotImplementedException("Complex booking logic should be handled by BookingService");
        }

        public async Task<IEnumerable<Ticket>> GetMyTicketsAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            // This method requires complex queries with multiple includes
            // For now, we'll keep the existing implementation but mark it for future refactoring
            throw new NotImplementedException("Complex ticket queries should be handled by TicketService");
        }

        public async Task<IEnumerable<Booking>> GetMyBookingsAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            // Get user by ID first
            var user = await _userRepository.GetUserByIdAsync(customerId);
            if (user == null) return new List<Booking>();

            // Get bookings for this user
            var bookings = await _bookingRepository.GetByUserEmailAsync(user.Email);
            
            // Filter for completed and confirmed bookings only and convert to List
            // Also include bookings with tickets (regardless of status for debugging)
            var filteredBookings = bookings.Where(b => 
                (b.PaymentStatus == PaymentStatus.Completed && b.Status == BookingStatus.Confirmed) ||
                (b.Tickets != null && b.Tickets.Any())
            ).ToList();
            
            return filteredBookings;
        }

        public async Task<Booking?> GetBookingByIdAsync(Guid bookingId, Guid customerId)
        {
            if (bookingId == Guid.Empty) throw new ArgumentException("Invalid booking ID");
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            // Get user by ID first
            var user = await _userRepository.GetUserByIdAsync(customerId);
            if (user == null) return null;

            // Get all bookings for this user
            var bookings = await _bookingRepository.GetByUserEmailAsync(user.Email);
            
            // Find the specific booking
            return bookings.FirstOrDefault(b => b.BookingId == bookingId);
        }

        public async Task<Ticket?> GetTicketByIdAsync(Guid ticketId, Guid customerId)
        {
            if (ticketId == Guid.Empty) throw new ArgumentException("Invalid ticket ID");
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            // Get user by ID first
            var user = await _userRepository.GetUserByIdAsync(customerId);
            if (user == null) return null;

            // Get all bookings for this user
            var bookings = await _bookingRepository.GetByUserEmailAsync(user.Email);
            
            // Find the ticket in any of the user's bookings
            foreach (var booking in bookings)
            {
                var ticket = booking.Tickets?.FirstOrDefault(t => t.TicketId == ticketId);
                if (ticket != null) return ticket;
            }
            
            return null;
        }

        #endregion
    }
}