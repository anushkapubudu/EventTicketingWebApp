using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> BookTicketAsync(Guid customerId, Guid eventId, Guid ticketTypeId, int quantity)
        {
            if (quantity <= 0) return false;

            var ticketType = await _context.TicketTypes
                .Include(tt => tt.Event)
                .FirstOrDefaultAsync(tt => tt.TicketTypeId == ticketTypeId && tt.EventId == eventId);

            if (ticketType == null || ticketType.AvailableQuantity < quantity) return false;
            if (ticketType.Event.Date < DateTime.UtcNow) return false; // Cannot book past events

            // Create a booking
            var booking = new Booking
            {
                BookingId = Guid.NewGuid(),
                UserId = customerId,
                BookingDate = DateTime.UtcNow,
                Subtotal = ticketType.Price * quantity,
                DiscountAmount = 0,
                LoyaltyPointsUsed = 0,
                LoyaltyPointsDiscount = 0,
                TotalAmount = ticketType.Price * quantity,
                PaymentStatus = PaymentStatus.Pending,
                Status = BookingStatus.Pending
            };

            _context.Bookings.Add(booking);

            // Create tickets for the booking
            for (int i = 0; i < quantity; i++)
            {
                var ticket = new Ticket
                {
                    TicketId = Guid.NewGuid(),
                    TicketTypeId = ticketTypeId,
                    BookingId = booking.BookingId,
                    TicketNumber = Guid.NewGuid().ToString().Replace("-", "").ToUpper(),
                    Status = TicketStatus.Reserved
                };
                _context.Tickets.Add(ticket);
            }

            ticketType.AvailableQuantity -= quantity;

            await _context.SaveChangesAsync();

            // Award loyalty points
            var user = await _context.Users.FindAsync(customerId);
            if (user != null)
            {
                int earnedPoints = (int)(ticketType.Price * quantity * 0.05m); // 5% of value
                user.LoyaltyPointsBalance += earnedPoints;

                var transaction = new LoyaltyPointsTransaction
                {
                    TransactionId = Guid.NewGuid(),
                    UserId = customerId,
                    Points = earnedPoints,
                    TransactionType = LoyaltyTransactionType.Earned,
                    Description = $"Earned for booking {quantity} tickets",
                    TransactionDate = DateTime.UtcNow
                };

                _context.LoyaltyPointsTransactions.Add(transaction);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<User?> GetCustomerByIdAsync(Guid customerId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == customerId && u.Role == UserRole.Customer && u.IsActive);
        }

        public async Task<int> GetLoyaltyPointsAsync(Guid customerId)
        {
            var user = await _context.Users.FindAsync(customerId);
            return user?.LoyaltyPointsBalance ?? 0;
        }

        public async Task<IEnumerable<Ticket>> GetMyTicketsAsync(Guid customerId)
        {
            return await _context.Tickets
               .Include(t => t.TicketType)
               .ThenInclude(tt => tt.Event)
               .Include(t => t.Booking)
               .Where(t => t.Booking.UserId == customerId)
               .ToListAsync();
        }

        public async Task<bool> RedeemLoyaltyPointsAsync(Guid customerId, int points)
        {
            var user = await _context.Users.FindAsync(customerId);
            if (user == null || user.LoyaltyPointsBalance < points) return false;

            user.LoyaltyPointsBalance -= points;

            var transaction = new LoyaltyPointsTransaction
            {
                TransactionId = Guid.NewGuid(),
                UserId = customerId,
                Points = -points,
                TransactionType = LoyaltyTransactionType.Redeemed,
                Description = $"Redeemed {points} points",
                TransactionDate = DateTime.UtcNow
            };

            _context.LoyaltyPointsTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProfileAsync(User customer)
        {
            var existing = await _context.Users.FindAsync(customer.UserId);
            if (existing == null || existing.Role != UserRole.Customer) return false;

            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.PhoneNumber = customer.PhoneNumber;

            _context.Users.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
