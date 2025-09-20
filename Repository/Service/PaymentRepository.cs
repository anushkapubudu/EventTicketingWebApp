using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Repository.Service
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region Booking Operations

        public async Task<Booking?> GetBookingByIdAsync(Guid bookingId)
        {
            return await _context.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<Booking?> GetBookingWithUserAndTicketsAsync(Guid bookingId)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Tickets)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<bool> AddBookingAsync(Booking booking)
        {
            try
            {
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateBookingAsync(Booking booking)
        {
            try
            {
                _context.Bookings.Update(booking);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> BookingExistsAsync(Guid bookingId)
        {
            return await _context.Bookings
                .AsNoTracking()
                .AnyAsync(b => b.BookingId == bookingId);
        }

        #endregion

        #region Transaction Operations

        public async Task<bool> AddTransactionAsync(Transaction transaction)
        {
            try
            {
                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Transaction?> GetTransactionByBookingIdAsync(Guid bookingId)
        {
            return await _context.Transactions
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.BookingId == bookingId);
        }

        #endregion

        #region Ticket Operations

        public async Task<bool> AddTicketsAsync(IEnumerable<Ticket> tickets)
        {
            try
            {
                _context.Tickets.AddRange(tickets);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Ticket>> GetTicketsByBookingIdAsync(Guid bookingId)
        {
            return await _context.Tickets
                .AsNoTracking()
                .Where(t => t.BookingId == bookingId)
                .ToListAsync();
        }

        #endregion

        #region User Operations

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Loyalty Points Operations

        public async Task<bool> AddLoyaltyPointsTransactionAsync(LoyaltyPointsTransaction transaction)
        {
            try
            {
                _context.LoyaltyPointsTransactions.Add(transaction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<LoyaltyPointsTransaction>> GetLoyaltyPointsTransactionsByUserIdAsync(Guid userId)
        {
            return await _context.LoyaltyPointsTransactions
                .AsNoTracking()
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.TransactionDate)
                .ToListAsync();
        }

        #endregion

        #region Save Changes

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        #endregion
    }
}

