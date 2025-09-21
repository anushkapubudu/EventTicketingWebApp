using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models.SeedData;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EventTicketingWebApp.Business.Services
{
    public class DataSeedingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DataSeedingService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public DataSeedingService(
            ApplicationDbContext context, 
            ILogger<DataSeedingService> logger,
            IConfiguration configuration,
            IAuthService authService)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _authService = authService;
        }

        public async Task SeedDataAsync()
        {
            var seedingConfig = _configuration.GetSection("Seeding");
            
            if (!seedingConfig.GetValue<bool>("Enabled"))
            {
                _logger.LogInformation("Data seeding is disabled in configuration.");
                    return;
                }

            try
            {
                _logger.LogInformation("Starting improved data seeding process...");

                using var transaction = await _context.Database.BeginTransactionAsync();
                
                try
                {
                    // Seed in dependency order
                    if (seedingConfig.GetValue<bool>("SeedAdminUser"))
                        await SeedAdminUserAsync();

                    if (seedingConfig.GetValue<bool>("SeedUsers"))
                        await SeedUsersAsync();

                    if (seedingConfig.GetValue<bool>("SeedEventCategories"))
                await SeedEventCategoriesAsync();

                    if (seedingConfig.GetValue<bool>("SeedEventVenues"))
                await SeedEventVenuesAsync();

                    if (seedingConfig.GetValue<bool>("SeedEvents"))
                await SeedEventsAsync();

                    if (seedingConfig.GetValue<bool>("SeedTicketTypes"))
                await SeedTicketTypesAsync();

                    if (seedingConfig.GetValue<bool>("SeedPromotionalDiscounts"))
                await SeedPromotionalDiscountsAsync();

                    if (seedingConfig.GetValue<bool>("SeedBookings"))
                        await SeedBookingsAsync();

                    if (seedingConfig.GetValue<bool>("SeedTickets"))
                        await SeedTicketsAsync();

                    if (seedingConfig.GetValue<bool>("SeedLoyaltyPoints"))
                        await SeedLoyaltyPointsAsync();

                    await transaction.CommitAsync();
                _logger.LogInformation("Data seeding completed successfully.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error during data seeding, transaction rolled back.");
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during data seeding");
                throw;
            }
        }

        private async Task SeedAdminUserAsync()
        {
            _logger.LogInformation("Seeding admin user...");
            
            var adminEmail = _configuration["AdminUser:Email"] ?? "admin@eventticketing.com";
            var adminPassword = _configuration["AdminUser:Password"] ?? "Admin123!";
            var adminUsername = _configuration["AdminUser:Username"] ?? "admin";

            // Check if admin user already exists
            if (await _context.Users.AnyAsync(u => u.Email == adminEmail))
            {
                _logger.LogInformation("Admin user already exists with email: {Email}", adminEmail);
                return;
            }

            // Create admin user
            var adminUser = new User
            {
                UserId = Guid.NewGuid(),
                Username = adminUsername,
                Email = adminEmail,
                PasswordHash = "/1q/C8BVy+mhbg5/8xTYjCzeE5fqifD0whQt/bzwRqI=",
                FirstName = "System",
                LastName = "Administrator",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin user created successfully with email: {Email}", adminEmail);
        }

        private async Task SeedUsersAsync()
        {
            _logger.LogInformation("Seeding users...");
            
            var usersData = await LoadJsonDataAsync<UserSeedData[]>("SeedData/Users.json");
            var usersCreated = 0;

            foreach (var userData in usersData)
            {
                if (await _context.Users.AnyAsync(u => u.Email == userData.Email))
                {
                    _logger.LogDebug("User with email {Email} already exists, skipping.", userData.Email);
                    continue;
                }

                var user = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = userData.Username,
                    Email = userData.Email,
                    PasswordHash = "/1q/C8BVy+mhbg5/8xTYjCzeE5fqifD0whQt/bzwRqI=",
                    FirstName = userData.FirstName,
                    LastName = userData.LastName,
                    PhoneNumber = userData.PhoneNumber,
                    Role = Enum.Parse<UserRole>(userData.Role),
                    IsActive = userData.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                // Add optional organization fields for organizers
                if (!string.IsNullOrEmpty(userData.OrganizationName))
                {
                    user.OrganizationName = userData.OrganizationName;
                    user.OrganizationTelephone = userData.OrganizationTelephone;
                    user.OrganizationAddress = userData.OrganizationAddress;
                    user.OrganizationDescription = userData.OrganizationDescription;
                }

                _context.Users.Add(user);
                usersCreated++;
            }

            if (usersCreated > 0)
            {
            await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new users.", usersCreated);
            }
            else
            {
                _logger.LogInformation("All users already exist, skipping user creation.");
            }
        }

        private async Task SeedEventCategoriesAsync()
        {
            _logger.LogInformation("Seeding event categories...");
            
            var categoriesData = await LoadJsonDataAsync<EventCategorySeedData[]>("SeedData/EventCategories.json");
            var categoriesCreated = 0;

            foreach (var categoryData in categoriesData)
            {
                if (await _context.EventCategories.AnyAsync(c => c.Name == categoryData.Name))
                {
                    _logger.LogDebug("Category {Name} already exists, skipping.", categoryData.Name);
                    continue;
                }

                var category = new EventCategory
                {
                    CategoryId = Guid.NewGuid(),
                    Name = categoryData.Name,
                    Description = categoryData.Description,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                _context.EventCategories.Add(category);
                categoriesCreated++;
            }

            if (categoriesCreated > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new event categories.", categoriesCreated);
            }
            else
            {
                _logger.LogInformation("All event categories already exist, skipping category creation.");
            }
        }

        private async Task SeedEventVenuesAsync()
        {
            _logger.LogInformation("Seeding event venues...");
            
            var venuesData = await LoadJsonDataAsync<EventVenueSeedData[]>("SeedData/EventVenues.json");
            var venuesCreated = 0;

            foreach (var venueData in venuesData)
            {
                if (await _context.EventVenues.AnyAsync(v => v.Name == venueData.Name))
                {
                    _logger.LogDebug("Venue {Name} already exists, skipping.", venueData.Name);
                    continue;
                }

                var venue = new EventVenue
                {
                    VenueId = Guid.NewGuid(),
                    Name = venueData.Name,
                    Address = venueData.Address,
                    Capacity = venueData.Capacity,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                _context.EventVenues.Add(venue);
                venuesCreated++;
            }

            if (venuesCreated > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new event venues.", venuesCreated);
            }
            else
            {
                _logger.LogInformation("All event venues already exist, skipping venue creation.");
            }
        }

        private async Task SeedEventsAsync()
        {
            _logger.LogInformation("Seeding events...");
            
            var eventsData = await LoadJsonDataAsync<EventSeedData[]>("SeedData/Events.json");
            var eventsCreated = 0;

            foreach (var eventData in eventsData)
            {
                if (await _context.Events.AnyAsync(e => e.Title == eventData.Title))
                {
                    _logger.LogDebug("Event {Title} already exists, skipping.", eventData.Title);
                    continue;
                }

                var category = await _context.EventCategories.FirstOrDefaultAsync(c => c.Name == eventData.CategoryName);
                var venue = await _context.EventVenues.FirstOrDefaultAsync(v => v.Name == eventData.VenueName);
                var organizer = await _context.Users.FirstOrDefaultAsync(u => u.Email == eventData.OrganizerEmail);

                if (category == null || venue == null || organizer == null)
                {
                    _logger.LogWarning("Skipping event {Title} - missing dependencies (category: {Category}, venue: {Venue}, organizer: {Organizer})", 
                        eventData.Title, eventData.CategoryName, eventData.VenueName, eventData.OrganizerEmail);
                    continue;
                }

                var eventEntity = new Event
                {
                    EventId = Guid.NewGuid(),
                    Title = eventData.Title,
                    Description = eventData.Description,
                    Date = DateTime.Parse(eventData.Date),
                    OrganizerId = organizer.UserId,
                    CategoryId = category.CategoryId,
                    VenueId = venue.VenueId,
                    Status = Enum.Parse<EventStatus>(eventData.Status),
                    EventBanner = eventData.EventBanner,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                _context.Events.Add(eventEntity);
                eventsCreated++;
            }

            if (eventsCreated > 0)
            {
            await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new events.", eventsCreated);
            }
            else
            {
                _logger.LogInformation("All events already exist, skipping event creation.");
            }
        }

        private async Task SeedTicketTypesAsync()
        {
            _logger.LogInformation("Seeding ticket types...");
            
            var ticketTypesData = await LoadJsonDataAsync<TicketTypeSeedData[]>("SeedData/TicketTypes.json");
            var ticketTypesCreated = 0;

            foreach (var ticketTypeData in ticketTypesData)
            {
                var eventEntity = await _context.Events.FirstOrDefaultAsync(e => e.Title == ticketTypeData.EventTitle);
                if (eventEntity == null)
                {
                    _logger.LogWarning("Skipping ticket type {TicketTypeName} - event {EventTitle} not found.", ticketTypeData.Name, ticketTypeData.EventTitle);
                    continue;
                }

                if (await _context.TicketTypes.AnyAsync(t => t.EventId == eventEntity.EventId && t.Name == ticketTypeData.Name))
                {
                    _logger.LogDebug("Ticket type {TicketTypeName} for event {EventTitle} already exists, skipping.", ticketTypeData.Name, ticketTypeData.EventTitle);
                    continue;
                }

                var ticketType = new TicketType
                {
                    TicketTypeId = Guid.NewGuid(),
                    EventId = eventEntity.EventId,
                    Name = ticketTypeData.Name,
                    Description = ticketTypeData.Description,
                    Price = ticketTypeData.Price,
                    AvailableQuantity = ticketTypeData.AvailableQuantity,
                    TotalQuantity = ticketTypeData.TotalQuantity,
                    SaleStartDate = DateTime.UtcNow.AddDays(ticketTypeData.SaleStartDateOffset),
                    SaleEndDate = eventEntity.Date.AddDays(ticketTypeData.SaleEndDateOffset),
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                _context.TicketTypes.Add(ticketType);
                ticketTypesCreated++;
            }

            if (ticketTypesCreated > 0)
            {
            await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new ticket types.", ticketTypesCreated);
            }
            else
            {
                _logger.LogInformation("All ticket types already exist, skipping ticket type creation.");
            }
        }

        private async Task SeedPromotionalDiscountsAsync()
        {
            _logger.LogInformation("Seeding promotional discounts...");
            
            var discountsData = await LoadJsonDataAsync<PromotionalDiscountSeedData[]>("SeedData/PromotionalDiscounts.json");
            var discountsCreated = 0;

            foreach (var discountData in discountsData)
            {
                if (await _context.PromotionalDiscounts.AnyAsync(d => d.PromoCode == discountData.PromoCode))
                {
                    _logger.LogDebug("Promotional discount {PromoCode} already exists, skipping.", discountData.PromoCode);
                    continue;
                }

                var discount = new PromotionalDiscount
                {
                    DiscountId = Guid.NewGuid(),
                    PromoCode = discountData.PromoCode,
                    Description = discountData.Description,
                    Value = discountData.Value,
                    ValidFrom = DateTime.UtcNow.AddDays(discountData.ValidFromOffset),
                    ValidTo = DateTime.UtcNow.AddDays(discountData.ValidToOffset),
                    TotalUsageLimit = discountData.TotalUsageLimit,
                    PerUserLimit = discountData.PerUserLimit,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                _context.PromotionalDiscounts.Add(discount);
                discountsCreated++;
            }

            if (discountsCreated > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new promotional discounts.", discountsCreated);
            }
            else
            {
                _logger.LogInformation("All promotional discounts already exist, skipping discount creation.");
            }
        }

        private async Task SeedBookingsAsync()
        {
            _logger.LogInformation("Seeding bookings...");
            
            var bookingsData = await LoadJsonDataAsync<BookingSeedData[]>("SeedData/Bookings.json");
            var bookingsCreated = 0;

            foreach (var bookingData in bookingsData)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == bookingData.UserEmail);
                var eventEntity = await _context.Events.FirstOrDefaultAsync(e => e.Title == bookingData.EventTitle);
                
                if (user == null || eventEntity == null)
                {
                    _logger.LogWarning("Skipping booking - user {UserEmail} or event {EventTitle} not found.", bookingData.UserEmail, bookingData.EventTitle);
                    continue;
                }

                var ticketType = await _context.TicketTypes.FirstOrDefaultAsync(t => 
                    t.EventId == eventEntity.EventId && t.Name == bookingData.TicketTypeName);
                
                if (ticketType == null)
                {
                    _logger.LogWarning("Skipping booking - ticket type {TicketTypeName} for event {EventTitle} not found.", bookingData.TicketTypeName, bookingData.EventTitle);
                    continue;
                }

                var booking = new Booking
                {
                    BookingId = Guid.NewGuid(),
                    UserId = user.UserId,
                    EventId = eventEntity.EventId,
                    TicketTypeId = ticketType.TicketTypeId,
                    Quantity = bookingData.Quantity,
                    BookingDate = DateTime.UtcNow.AddDays(bookingData.BookingDateOffset),
                    Subtotal = bookingData.Subtotal,
                    DiscountAmount = bookingData.DiscountAmount,
                    LoyaltyPointsUsed = bookingData.LoyaltyPointsUsed,
                    LoyaltyPointsDiscount = bookingData.LoyaltyPointsDiscount,
                    TotalAmount = bookingData.TotalAmount,
                    PaymentStatus = Enum.Parse<PaymentStatus>(bookingData.PaymentStatus),
                    Status = Enum.Parse<BookingStatus>(bookingData.Status),
                    CreatedAt = DateTime.UtcNow.AddDays(bookingData.BookingDateOffset)
                };

                _context.Bookings.Add(booking);
                bookingsCreated++;
            }

            if (bookingsCreated > 0)
            {
            await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new bookings.", bookingsCreated);
            }
            else
            {
                _logger.LogInformation("All bookings already exist, skipping booking creation.");
            }
        }

        private async Task SeedTicketsAsync()
        {
            _logger.LogInformation("Seeding tickets...");
            
            var bookings = await _context.Bookings
                .Include(b => b.TicketType)
                .ToListAsync();

            var ticketsCreated = 0;

            foreach (var booking in bookings)
            {
                if (await _context.Tickets.AnyAsync(t => t.BookingId == booking.BookingId))
                {
                    continue; // Tickets already exist for this booking
                }

                for (int i = 0; i < booking.Quantity; i++)
                {
                    var ticket = new Ticket
                    {
                        TicketId = Guid.NewGuid(),
                        TicketTypeId = booking.TicketTypeId,
                        BookingId = booking.BookingId,
                        TicketNumber = $"TKT{booking.BookingId.ToString().Substring(0, 8).ToUpper()}{i + 1:D3}",
                        QrCode = $"QR{booking.BookingId.ToString().Replace("-", "").Substring(0, 10).ToUpper()}{i + 1:D3}",
                        Status = TicketStatus.Confirmed,
                        CreatedAt = booking.CreatedAt
                    };

                    _context.Tickets.Add(ticket);
                    ticketsCreated++;
                }
            }

            if (ticketsCreated > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new tickets.", ticketsCreated);
            }
            else
            {
                _logger.LogInformation("All tickets already exist, skipping ticket creation.");
            }
        }

        private async Task SeedLoyaltyPointsAsync()
        {
            _logger.LogInformation("Seeding loyalty points...");
            
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .ToListAsync();

            var loyaltyTransactionsCreated = 0;

            foreach (var booking in bookings)
            {
                if (await _context.LoyaltyPointsTransactions.AnyAsync(l => l.BookingId == booking.BookingId))
                {
                    continue; // Loyalty points already exist for this booking
                }

                // Award 1 point per dollar spent
                var pointsEarned = (int)Math.Floor((double)booking.TotalAmount);

                var loyaltyTransaction = new LoyaltyPointsTransaction
                {
                    TransactionId = Guid.NewGuid(),
                    UserId = booking.UserId,
                    BookingId = booking.BookingId,
                    Points = pointsEarned,
                    TransactionType = LoyaltyTransactionType.Earned,
                    Description = $"Earned points for {booking.Event?.Title ?? "event"} booking",
                    TransactionDate = booking.BookingDate,
                    CreatedAt = booking.CreatedAt
                };

                _context.LoyaltyPointsTransactions.Add(loyaltyTransaction);

                // Update user's loyalty points balance
                booking.User.LoyaltyPointsBalance += pointsEarned;
                loyaltyTransactionsCreated++;
            }

            if (loyaltyTransactionsCreated > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new loyalty point transactions.", loyaltyTransactionsCreated);
            }
            else
            {
                _logger.LogInformation("All loyalty points already exist, skipping loyalty point creation.");
            }
        }

        private async Task<T> LoadJsonDataAsync<T>(string filePath)
        {
            try
            {
                var jsonString = await File.ReadAllTextAsync(filePath);
                return JsonSerializer.Deserialize<T>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? throw new InvalidOperationException($"Failed to deserialize {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading JSON data from {FilePath}", filePath);
                throw;
            }
        }
    }
}