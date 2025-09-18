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
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region Booking Operations

        public async Task<bool> BookTicketAsync(Guid customerId, Guid eventId, Guid ticketTypeId, int quantity)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");
            if (eventId == Guid.Empty) throw new ArgumentException("Invalid event ID");
            if (ticketTypeId == Guid.Empty) throw new ArgumentException("Invalid ticket type ID");
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero");

            // Transaction ensures atomic operation
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ticketType = await _context.TicketTypes
                    .Include(tt => tt.Event)
                    .FirstOrDefaultAsync(tt => tt.TicketTypeId == ticketTypeId && tt.EventId == eventId);

                if (ticketType == null) throw new InvalidOperationException("Ticket type not found");
                if (ticketType.AvailableQuantity < quantity) throw new InvalidOperationException("Not enough tickets available");
                if (ticketType.Event.Date < DateTime.UtcNow) throw new InvalidOperationException("Cannot book past events");

                // Create booking
                var booking = new Booking
                {
                    BookingId = Guid.NewGuid(),
                    UserId = customerId,
                    BookingDate = DateTime.UtcNow,
                    Subtotal = ticketType.Price * quantity,
                    TotalAmount = ticketType.Price * quantity,
                    PaymentStatus = PaymentStatus.Pending,
                    Status = BookingStatus.Pending
                };

                _context.Bookings.Add(booking);

                // Create tickets
                for (int i = 0; i < quantity; i++)
                {
                    var ticket = new Ticket
                    {
                        TicketId = Guid.NewGuid(),
                        TicketTypeId = ticketTypeId,
                        BookingId = booking.BookingId,
                        TicketNumber = Guid.NewGuid().ToString("N").ToUpper(),
                        Status = TicketStatus.Reserved
                    };
                    _context.Tickets.Add(ticket);
                }

                ticketType.AvailableQuantity -= quantity;

                // Award loyalty points
                var user = await _context.Users.FindAsync(customerId);
                if (user != null)
                {
                    int earnedPoints = (int)(ticketType.Price * quantity * 0.05m); // 5% of value
                    user.LoyaltyPointsBalance += earnedPoints;

                    var transactionRecord = new LoyaltyPointsTransaction
                    {
                        TransactionId = Guid.NewGuid(),
                        UserId = customerId,
                        Points = earnedPoints,
                        TransactionType = LoyaltyTransactionType.Earned,
                        Description = $"Earned for booking {quantity} tickets",
                        TransactionDate = DateTime.UtcNow
                    };

                    _context.LoyaltyPointsTransactions.Add(transactionRecord);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Ticket>> GetMyTicketsAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            return await _context.Tickets
                .Include(t => t.TicketType)
                .ThenInclude(tt => tt.Event)
                .Include(t => t.Booking)
                .Where(t => t.Booking.UserId == customerId)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion

        #region Customer Operations

        public async Task<User?> GetCustomerByIdAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == customerId &&
                                          u.Role == UserRole.Customer &&
                                          u.IsActive);
        }

        public async Task<int> GetLoyaltyPointsAsync(Guid customerId)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            var user = await _context.Users.FindAsync(customerId);
            return user?.LoyaltyPointsBalance ?? 0;
        }

        public async Task<bool> RedeemLoyaltyPointsAsync(Guid customerId, int points)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid customer ID");
            if (points <= 0) throw new ArgumentException("Points must be greater than zero");

            var user = await _context.Users.FindAsync(customerId);
            if (user == null) throw new InvalidOperationException("Customer not found");
            if (user.LoyaltyPointsBalance < points) throw new InvalidOperationException("Insufficient loyalty points");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                user.LoyaltyPointsBalance -= points;

                var transactionRecord = new LoyaltyPointsTransaction
                {
                    TransactionId = Guid.NewGuid(),
                    UserId = customerId,
                    Points = -points,
                    TransactionType = LoyaltyTransactionType.Redeemed,
                    Description = $"Redeemed {points} points",
                    TransactionDate = DateTime.UtcNow
                };

                _context.LoyaltyPointsTransactions.Add(transactionRecord);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateProfileAsync(User customer)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            if (customer.UserId == Guid.Empty) throw new ArgumentException("Invalid customer ID");

            var existing = await _context.Users.FindAsync(customer.UserId);
            if (existing == null || existing.Role != UserRole.Customer)
                throw new InvalidOperationException("Customer not found or invalid role");

            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.PhoneNumber = customer.PhoneNumber;

            _context.Users.Update(existing);
            await _context.SaveChangesAsync();

            return true;
        }

        #endregion
    }
}
