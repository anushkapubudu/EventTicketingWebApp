using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Data.Seeders
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;

        public DataSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Check if Bookings and Tickets are empty to avoid duplicates
            if (!_context.Bookings.Any() && !_context.Tickets.Any())
            {
                // Use existing User or create new
                var customerId = _context.Users
                    .Where(u => u.Email == "testuser@eventticketing.com")
                    .Select(u => u.UserId)
                    .FirstOrDefault();

                if (customerId == Guid.Empty)
                {
                    customerId = Guid.NewGuid();
                    _context.Users.Add(new User
                    {
                        UserId = customerId,
                        Username = "testuser",
                        Email = "testuser@eventticketing.com",
                        PasswordHash = "hashed_password",
                        FirstName = "Test",
                        LastName = "User",
                        Role = UserRole.Customer, // 1
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    });
                    await _context.SaveChangesAsync();
                }

                // Seed Booking for Rock Concert 2024
                var rockTicketTypeId = Guid.Parse("BEEE7006-6213-4012-87AC-008FB0B9BAA8"); // Rock Concert 2024
                var bookingId = Guid.NewGuid();
                var booking = new Booking
                {
                    BookingId = bookingId,
                    UserId = customerId,
                    BookingDate = DateTime.UtcNow,
                    Subtotal = 89.99m,
                    DiscountAmount = 10.00m,
                    LoyaltyPointsUsed = 0,
                    LoyaltyPointsDiscount = 0,
                    TotalAmount = 79.99m,
                    PaymentStatus = PaymentStatus.Completed, // 3
                    Status = BookingStatus.Confirmed, // 2
                    CreatedAt = DateTime.UtcNow
                };
                _context.Bookings.Add(booking);

                // Seed Ticket for Rock Concert 2024
                var ticket = new Ticket
                {
                    TicketId = Guid.NewGuid(),
                    TicketTypeId = rockTicketTypeId,
                    BookingId = bookingId,
                    TicketNumber = "TKT001",
                    QrCode = "QR12345",
                    Status = TicketStatus.Confirmed, // 2
                    CreatedAt = DateTime.UtcNow
                };
                _context.Tickets.Add(ticket);

                // Seed Booking for Jazz Festival
                var jazzTicketTypeId = Guid.Parse("F8592217-9CD8-4AC6-A45F-D21F9A8FB03D"); // Jazz Festival
                var bookingId2 = Guid.NewGuid();
                var booking2 = new Booking
                {
                    BookingId = bookingId2,
                    UserId = customerId,
                    BookingDate = DateTime.UtcNow,
                    Subtotal = 75.00m,
                    DiscountAmount = 5.00m,
                    LoyaltyPointsUsed = 0,
                    LoyaltyPointsDiscount = 0,
                    TotalAmount = 70.00m,
                    PaymentStatus = PaymentStatus.Completed, // 3
                    Status = BookingStatus.Confirmed, // 2
                    CreatedAt = DateTime.UtcNow
                };
                _context.Bookings.Add(booking2);

                // Seed Ticket for Jazz Festival
                var ticket2 = new Ticket
                {
                    TicketId = Guid.NewGuid(),
                    TicketTypeId = jazzTicketTypeId,
                    BookingId = bookingId2,
                    TicketNumber = "TKT002",
                    QrCode = "QR67890",
                    Status = TicketStatus.Confirmed, // 2
                    CreatedAt = DateTime.UtcNow
                };
                _context.Tickets.Add(ticket2);

                await _context.SaveChangesAsync();
                Console.WriteLine("Bookings and Tickets seeded successfully!");
            }
        }
    }
}