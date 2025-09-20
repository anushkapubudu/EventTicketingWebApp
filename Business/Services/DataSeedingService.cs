using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Business.Services
{
    public class DataSeedingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DataSeedingService> _logger;

        public DataSeedingService(ApplicationDbContext context, ILogger<DataSeedingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedDataAsync()
        {
            try
            {
                // Check if data already exists
                if (await _context.Events.AnyAsync())
                {
                    _logger.LogInformation("Data already seeded. Skipping seeding process.");
                    return;
                }

                _logger.LogInformation("Starting data seeding process...");

                // Seed Event Categories
                await SeedEventCategoriesAsync();

                // Seed Event Venues
                await SeedEventVenuesAsync();

                // Seed Users (Organizers)
                await SeedOrganizersAsync();

                // Seed Events
                await SeedEventsAsync();

                // Seed Ticket Types
                await SeedTicketTypesAsync();

                // Seed Promotional Discounts
                await SeedPromotionalDiscountsAsync();

                await _context.SaveChangesAsync();
                _logger.LogInformation("Data seeding completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during data seeding");
                throw;
            }
        }

        private async Task SeedEventCategoriesAsync()
        {
            var categories = new List<EventCategory>
            {
                new EventCategory { CategoryId = Guid.NewGuid(), Name = "Concert", Description = "Live music performances" },
                new EventCategory { CategoryId = Guid.NewGuid(), Name = "Classical", Description = "Classical music and symphony performances" },
                new EventCategory { CategoryId = Guid.NewGuid(), Name = "Jazz", Description = "Jazz music performances" },
                new EventCategory { CategoryId = Guid.NewGuid(), Name = "Sports", Description = "Sports events and tournaments" },
                new EventCategory { CategoryId = Guid.NewGuid(), Name = "Theater", Description = "Theater and drama performances" }
            };

            _context.EventCategories.AddRange(categories);
            await _context.SaveChangesAsync();
        }

        private async Task SeedEventVenuesAsync()
        {
            var venues = new List<EventVenue>
            {
                new EventVenue { VenueId = Guid.NewGuid(), Name = "Madison Square Garden", Address = "4 Pennsylvania Plaza, New York, NY 10001", Capacity = 20789 },
                new EventVenue { VenueId = Guid.NewGuid(), Name = "Carnegie Hall", Address = "881 7th Ave, New York, NY 10019", Capacity = 2804 },
                new EventVenue { VenueId = Guid.NewGuid(), Name = "Blue Note Club", Address = "131 W 3rd St, New York, NY 10012", Capacity = 200 },
                new EventVenue { VenueId = Guid.NewGuid(), Name = "Yankee Stadium", Address = "1 E 161st St, Bronx, NY 10451", Capacity = 47309 },
                new EventVenue { VenueId = Guid.NewGuid(), Name = "Broadway Theater", Address = "1681 Broadway, New York, NY 10019", Capacity = 1200 }
            };

            _context.EventVenues.AddRange(venues);
            await _context.SaveChangesAsync();
        }

        private async Task SeedOrganizersAsync()
        {
            var organizerEmails = new[] { "info@musiceventspro.com", "contact@theaterproductions.com", "hello@culturalevents.com" };
            
            // Check which organizers already exist
            var existingOrganizers = await _context.Users
                .Where(u => organizerEmails.Contains(u.Email))
                .Select(u => u.Email)
                .ToListAsync();

            var organizers = new List<User>();

            if (!existingOrganizers.Contains("info@musiceventspro.com"))
            {
                organizers.Add(new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "music_events_pro",
                    Email = "info@musiceventspro.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    FirstName = "John",
                    LastName = "Smith",
                    PhoneNumber = "+1 (555) 234-5678",
                    Role = UserRole.Organizer,
                    OrganizationName = "Music Events Pro",
                    OrganizationTelephone = "+1 (555) 234-5678",
                    OrganizationAddress = "123 Music Street, New York, NY 10001",
                    OrganizationDescription = "Leading concert promoter with 15+ years of experience organizing major music events.",
                    IsActive = true
                });
            }

            if (!existingOrganizers.Contains("contact@theaterproductions.com"))
            {
                organizers.Add(new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "theater_productions",
                    Email = "contact@theaterproductions.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    PhoneNumber = "+1 (555) 345-6789",
                    Role = UserRole.Organizer,
                    OrganizationName = "Theater Productions Inc.",
                    OrganizationTelephone = "+1 (555) 345-6789",
                    OrganizationAddress = "456 Theater Avenue, New York, NY 10002",
                    OrganizationDescription = "Professional theater company specializing in classical and contemporary performances.",
                    IsActive = true
                });
            }

            if (!existingOrganizers.Contains("hello@culturalevents.com"))
            {
                organizers.Add(new User
                {
                    UserId = Guid.NewGuid(),
                    Username = "cultural_events",
                    Email = "hello@culturalevents.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    FirstName = "Michael",
                    LastName = "Brown",
                    PhoneNumber = "+1 (555) 456-7890",
                    Role = UserRole.Organizer,
                    OrganizationName = "Cultural Events Management",
                    OrganizationTelephone = "+1 (555) 456-7890",
                    OrganizationAddress = "789 Culture Lane, New York, NY 10003",
                    OrganizationDescription = "Dedicated to bringing diverse cultural experiences to our community.",
                    IsActive = true
                });
            }

            if (organizers.Any())
            {
                _context.Users.AddRange(organizers);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} new organizers", organizers.Count);
            }
            else
            {
                _logger.LogInformation("All organizers already exist, skipping organizer creation");
            }
        }

        private async Task SeedEventsAsync()
        {
            var categories = await _context.EventCategories.ToListAsync();
            var venues = await _context.EventVenues.ToListAsync();
            var organizers = await _context.Users.Where(u => u.Role == UserRole.Organizer).ToListAsync();

            var events = new List<Event>
            {
                new Event
                {
                    EventId = Guid.NewGuid(),
                    Title = "Rock Concert 2024",
                    Description = "Experience the ultimate rock concert featuring top artists from around the world. This electrifying event promises an unforgettable night of music, energy, and pure entertainment.",
                    Date = DateTime.Now.AddDays(30),
                    OrganizerId = organizers[0].UserId,
                    CategoryId = categories[0].CategoryId, // Concert
                    VenueId = venues[0].VenueId, // Madison Square Garden
                    Status = EventStatus.Published,
                    EventBanner = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd3?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=2070&q=80"
                },
                new Event
                {
                    EventId = Guid.NewGuid(),
                    Title = "Classical Symphony Night",
                    Description = "Immerse yourself in the beauty of classical music with our world-renowned symphony orchestra. A night of elegance, sophistication, and musical excellence.",
                    Date = DateTime.Now.AddDays(45),
                    OrganizerId = organizers[1].UserId,
                    CategoryId = categories[1].CategoryId, // Classical
                    VenueId = venues[1].VenueId, // Carnegie Hall
                    Status = EventStatus.Published,
                    EventBanner = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=2070&q=80"
                },
                new Event
                {
                    EventId = Guid.NewGuid(),
                    Title = "Jazz Night Live",
                    Description = "Join us for an intimate evening of smooth jazz featuring talented musicians in a cozy, atmospheric setting. Perfect for jazz enthusiasts and music lovers.",
                    Date = DateTime.Now.AddDays(20),
                    OrganizerId = organizers[2].UserId,
                    CategoryId = categories[2].CategoryId, // Jazz
                    VenueId = venues[2].VenueId, // Blue Note Club
                    Status = EventStatus.Published,
                    EventBanner = "https://images.unsplash.com/photo-1415201364774-f6f0bb35f28f?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=2070&q=80"
                }
            };

            _context.Events.AddRange(events);
            await _context.SaveChangesAsync();
        }

        private async Task SeedTicketTypesAsync()
        {
            var events = await _context.Events.ToListAsync();

            var ticketTypes = new List<TicketType>();

            foreach (var evt in events)
            {
                // Add Normal ticket type
                ticketTypes.Add(new TicketType
                {
                    TicketTypeId = Guid.NewGuid(),
                    EventId = evt.EventId,
                    Name = "Normal",
                    Description = "Standard seating with great views",
                    Price = evt.Title.Contains("Rock") ? 75.00m : evt.Title.Contains("Classical") ? 95.00m : 45.00m,
                    AvailableQuantity = 100,
                    TotalQuantity = 100,
                    SaleStartDate = DateTime.Now.AddDays(-30),
                    SaleEndDate = evt.Date.AddDays(-1)
                });

                // Add VIP ticket type
                ticketTypes.Add(new TicketType
                {
                    TicketTypeId = Guid.NewGuid(),
                    EventId = evt.EventId,
                    Name = "VIP",
                    Description = "Premium seating with exclusive benefits",
                    Price = evt.Title.Contains("Rock") ? 150.00m : evt.Title.Contains("Classical") ? 180.00m : 85.00m,
                    AvailableQuantity = 50,
                    TotalQuantity = 50,
                    SaleStartDate = DateTime.Now.AddDays(-30),
                    SaleEndDate = evt.Date.AddDays(-1)
                });
            }

            _context.TicketTypes.AddRange(ticketTypes);
            await _context.SaveChangesAsync();
        }

        private async Task SeedPromotionalDiscountsAsync()
        {
            var discounts = new List<PromotionalDiscount>
            {
                new PromotionalDiscount
                {
                    DiscountId = Guid.NewGuid(),
                    PromoCode = "WELCOME10",
                    Description = "Welcome discount for new users",
                    Value = 10.00m,
                    ValidFrom = DateTime.Now.AddDays(-30),
                    ValidTo = DateTime.Now.AddDays(30),
                    TotalUsageLimit = 1000,
                    PerUserLimit = 1
                },
                new PromotionalDiscount
                {
                    DiscountId = Guid.NewGuid(),
                    PromoCode = "EARLYBIRD",
                    Description = "Early bird discount for advance bookings",
                    Value = 15.00m,
                    ValidFrom = DateTime.Now.AddDays(-30),
                    ValidTo = DateTime.Now.AddDays(15),
                    TotalUsageLimit = 500,
                    PerUserLimit = 2
                },
                new PromotionalDiscount
                {
                    DiscountId = Guid.NewGuid(),
                    PromoCode = "VIP20",
                    Description = "VIP ticket discount",
                    Value = 20.00m,
                    ValidFrom = DateTime.Now.AddDays(-30),
                    ValidTo = DateTime.Now.AddDays(60),
                    TotalUsageLimit = 200,
                    PerUserLimit = 1
                }
            };

            _context.PromotionalDiscounts.AddRange(discounts);
            await _context.SaveChangesAsync();
        }
    }
}
