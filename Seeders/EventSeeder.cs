using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EventTicketingWebApp.Seeders
{
    public class EventSeeder
    {
        private readonly ApplicationDbContext _context;

        public EventSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            // Optional: Ensure the database is created/updated (use migrations instead if set up)
            // await _context.Database.EnsureCreatedAsync();

            // Check for existing organizer by email
            var organizer = _context.Users.FirstOrDefault(u => u.Email == "organizer@example.com");
            var organizerId = organizer?.UserId ?? Guid.NewGuid();
            if (organizer == null)
            {
                _context.Users.Add(new User
                {
                    UserId = organizerId,
                    Username = "default_organizer",
                    Email = "organizer@example.com",
                    PasswordHash = "hashed_password", // Replace with actual hashing if needed
                    FirstName = "Default",
                    LastName = "Organizer",
                    Role = UserRole.Organizer,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now // Changed from UpdatedAt
                });
                await _context.SaveChangesAsync(); // Save organizer immediately
            }

            // Categories - Use existing or create only if missing
            var categoryNames = new[] { "Concert", "Theater", "Cultural", "Conference" };
            var existingCategories = await _context.EventCategories
                .Where(c => categoryNames.Contains(c.Name))
                .ToListAsync();
            
            var existingCategoryDict = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
            foreach (var cat in existingCategories)
            {
                existingCategoryDict[cat.Name] = cat.CategoryId;
            }
            
            var categoriesToAdd = categoryNames
                .Where(name => !existingCategoryDict.ContainsKey(name))
                .Select(name => new { Name = name, Id = Guid.NewGuid() });
            foreach (var category in categoriesToAdd)
            {
                _context.EventCategories.Add(new EventCategory
                {
                    CategoryId = category.Id,
                    Name = category.Name,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now // Changed from UpdatedAt
                });
            }
            await _context.SaveChangesAsync(); // Save any new categories
            
            // Rebuild category dictionary after potential new additions
            var allCategories = await _context.EventCategories
                .Where(c => categoryNames.Contains(c.Name))
                .ToListAsync();
            
            var categoryDict = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
            foreach (var cat in allCategories)
            {
                categoryDict[cat.Name] = cat.CategoryId;
            }

            // Venues - Use existing or create new
            var existingVenues = await _context.EventVenues
                .Where(v => new[] { "stadium", "outdoor", "theater", "concert-hall" }.Contains(v.Name))
                .ToDictionaryAsync(v => v.Name, v => v.VenueId, StringComparer.OrdinalIgnoreCase);
            var venuesToAdd = new[]
            {
                new { Name = "stadium", Address = "Central Stadium Address" },
                new { Name = "outdoor", Address = "Central Park Address" },
                new { Name = "theater", Address = "Comedy Club Address" },
                new { Name = "concert-hall", Address = "Convention Center Address" }
            }.ExceptBy(existingVenues.Keys, v => v.Name, StringComparer.OrdinalIgnoreCase);
            foreach (var venue in venuesToAdd)
            {
                var venueId = Guid.NewGuid();
                _context.EventVenues.Add(new EventVenue
                {
                    VenueId = venueId,
                    Name = venue.Name == "stadium" ? "Central Stadium" :
                           venue.Name == "outdoor" ? "Central Park" :
                           venue.Name == "theater" ? "Comedy Club" :
                           "Convention Center",
                    Address = venue.Address,
                    Capacity = 1000,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now // Changed from UpdatedAt
                });
                existingVenues[venue.Name] = venueId;
            }
            await _context.SaveChangesAsync(); // Save any new venues
            var venueDict = existingVenues;

            // Events
            var eventsData = new[]
            {
                new { Id = 1, Title = "Rock Concert 2024", Category = "Concert", Venue = "stadium", Date = "2024-12-15", Time = "8:00 PM", Price = 89.99m, Image = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?w=400&h=200&fit=crop", Location = "Central Stadium", Description = "An electrifying night of rock music featuring top artists" },
                new { Id = 2, Title = "Shakespeare in the Park", Category = "Theater", Venue = "outdoor", Date = "2024-12-18", Time = "6:00 PM", Price = 45.00m, Image = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=200&fit=crop", Location = "Central Park", Description = "Classic Shakespeare performed under the stars" },
                new { Id = 3, Title = "Comedy Night", Category = "Cultural", Venue = "theater", Date = "2024-12-22", Time = "9:00 PM", Price = 35.99m, Image = "https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?w=400&h=200&fit=crop", Location = "Comedy Club", Description = "Laugh your night away with top comedians" },
                new { Id = 4, Title = "Family Movie Night", Category = "Cultural", Venue = "outdoor", Date = "2024-12-25", Time = "7:00 PM", Price = 15.00m, Image = "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400&h=200&fit=crop", Location = "City Park", Description = "Family-friendly movies under the open sky" },
                new { Id = 5, Title = "Business Conference 2024", Category = "Conference", Venue = "concert-hall", Date = "2024-12-30", Time = "9:00 AM", Price = 199.99m, Image = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?w=400&h=200&fit=crop", Location = "Convention Center", Description = "Annual business conference with industry leaders" },
                new { Id = 6, Title = "Jazz Festival", Category = "Concert", Venue = "concert-hall", Date = "2024-12-28", Time = "7:00 PM", Price = 75.00m, Image = "https://images.unsplash.com/photo-1415201364774-f6f0bb35f28f?w=400&h=200&fit=crop", Location = "Jazz Hall", Description = "Smooth jazz melodies in an intimate setting" },
                new { Id = 7, Title = "Classical Symphony", Category = "Concert", Venue = "concert-hall", Date = "2024-12-19", Time = "7:30 PM", Price = 65.00m, Image = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?w=400&h=200&fit=crop", Location = "Symphony Hall", Description = "Beethoven's 9th Symphony performed by the city orchestra" },
                new { Id = 8, Title = "Modern Art Exhibition", Category = "Cultural", Venue = "theater", Date = "2024-12-26", Time = "10:00 AM", Price = 25.00m, Image = "https://images.unsplash.com/photo-1541961017774-22349e4a1262?w=400&h=200&fit=crop", Location = "Art Gallery", Description = "Contemporary art showcase featuring local artists" },
                new { Id = 9, Title = "Opera Night", Category = "Theater", Venue = "theater", Date = "2024-12-29", Time = "8:00 PM", Price = 120.00m, Image = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=200&fit=crop", Location = "Opera House", Description = "La Traviata performed by international opera stars" },
                new { Id = 10, Title = "Dance Performance", Category = "Cultural", Venue = "theater", Date = "2024-12-31", Time = "7:00 PM", Price = 85.00m, Image = "https://images.unsplash.com/photo-1504609773096-104ff2c73ba4?w=400&h=200&fit=crop", Location = "Dance Theater", Description = "Contemporary dance showcase featuring local dance companies" },
                new { Id = 11, Title = "Rock Band Live", Category = "Concert", Venue = "stadium", Date = "2025-01-05", Time = "9:00 PM", Price = 95.00m, Image = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?w=400&h=200&fit=crop", Location = "Rock Arena", Description = "High-energy rock concert with multiple bands" },
                new { Id = 12, Title = "Film Festival", Category = "Cultural", Venue = "outdoor", Date = "2025-01-10", Time = "6:00 PM", Price = 40.00m, Image = "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=400&h=200&fit=crop", Location = "City Square", Description = "International film festival under the stars" },
                // Past events for testing
                new { Id = 13, Title = "Summer Music Festival", Category = "Concert", Venue = "stadium", Date = "2024-08-15", Time = "7:00 PM", Price = 75.00m, Image = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?w=400&h=200&fit=crop", Location = "Summer Stadium", Description = "Annual summer music festival with multiple artists" },
                new { Id = 14, Title = "Art Gallery Opening", Category = "Cultural", Venue = "theater", Date = "2024-09-20", Time = "6:00 PM", Price = 30.00m, Image = "https://images.unsplash.com/photo-1541961017774-22349e4a1262?w=400&h=200&fit=crop", Location = "Modern Art Gallery", Description = "Opening of new contemporary art exhibition" },
                new { Id = 15, Title = "Tech Conference 2024", Category = "Conference", Venue = "concert-hall", Date = "2024-10-10", Time = "9:00 AM", Price = 150.00m, Image = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?w=400&h=200&fit=crop", Location = "Tech Center", Description = "Annual technology conference with industry leaders" }
            };

            foreach (var eventData in eventsData)
            {
                if (!_context.Events.Any(e => e.Title == eventData.Title)) // Avoid duplicates
                {
                    var eventId = Guid.NewGuid();
                    var eventDateTime = DateTime.Parse($"{eventData.Date} {eventData.Time}");

                    var ev = new Event
                    {
                        EventId = eventId,
                        Title = eventData.Title,
                        Description = eventData.Description,
                        Date = eventDateTime,
                        OrganizerId = organizerId,
                        CategoryId = categoryDict[eventData.Category],
                        VenueId = venueDict[eventData.Venue],
                        Status = EventStatus.Published,
                        EventBanner = eventData.Image,
                        CreatedAt = DateTime.Now,
                        ModifiedAt = DateTime.Now // Changed from UpdatedAt
                    };

                    _context.Events.Add(ev);
                }
            }
            await _context.SaveChangesAsync(); // Save events first

            // Add TicketTypes after Events are saved
            foreach (var eventData in eventsData)
            {
                var eventEntity = _context.Events.First(e => e.Title == eventData.Title);
                if (!_context.TicketTypes.Any(t => t.EventId == eventEntity.EventId))
                {
                    var eventDateTime = DateTime.Parse($"{eventData.Date} {eventData.Time}"); // Recalculate here
                    _context.TicketTypes.Add(new TicketType
                    {
                        TicketTypeId = Guid.NewGuid(),
                        EventId = eventEntity.EventId,
                        Name = "Standard",
                        Description = $"Standard ticket for {eventData.Title}",
                        Price = eventData.Price,
                        AvailableQuantity = 100,
                        TotalQuantity = 100,
                        SaleStartDate = DateTime.Now.AddDays(-1), // Start yesterday
                        SaleEndDate = eventDateTime.AddDays(7), // End 7 days after event
                        CreatedAt = DateTime.Now,
                        ModifiedAt = DateTime.Now // Changed from UpdatedAt
                    });
                }
            }
            await _context.SaveChangesAsync(); // Save ticket types

            Console.WriteLine("Data seeded successfully!");
        }
    }
}