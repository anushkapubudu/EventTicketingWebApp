using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Business.Services
{
    public class VenueService : IVenueService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VenueService> _logger;

        public VenueService(ApplicationDbContext context, ILogger<VenueService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<EventVenue>> GetAllVenuesAsync()
        {
            try
            {
                return await _context.EventVenues
                    .Where(v => v.DeletedAt == null)
                    .OrderBy(v => v.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all venues");
                throw;
            }
        }

        public async Task<EventVenue?> GetVenueByIdAsync(Guid venueId)
        {
            try
            {
                return await _context.EventVenues
                    .Where(v => v.VenueId == venueId && v.DeletedAt == null)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving venue with ID: {VenueId}", venueId);
                throw;
            }
        }

        public async Task<EventVenue> CreateVenueAsync(EventVenue venue)
        {
            try
            {
                venue.VenueId = Guid.NewGuid();
                venue.CreatedAt = DateTime.Now;
                venue.ModifiedAt = DateTime.Now;

                _context.EventVenues.Add(venue);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Venue created successfully with ID: {VenueId}", venue.VenueId);
                return venue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating venue");
                throw;
            }
        }

        public async Task<EventVenue> UpdateVenueAsync(EventVenue venue)
        {
            try
            {
                var existingVenue = await _context.EventVenues
                    .Where(v => v.VenueId == venue.VenueId && v.DeletedAt == null)
                    .FirstOrDefaultAsync();

                if (existingVenue == null)
                {
                    throw new ArgumentException($"Venue with ID {venue.VenueId} not found");
                }

                existingVenue.Name = venue.Name;
                existingVenue.Address = venue.Address;
                existingVenue.Capacity = venue.Capacity;
                existingVenue.ContactInfo = venue.ContactInfo;
                existingVenue.MapUrl = venue.MapUrl;
                existingVenue.ModifiedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Venue updated successfully with ID: {VenueId}", venue.VenueId);
                return existingVenue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating venue with ID: {VenueId}", venue.VenueId);
                throw;
            }
        }

        public async Task<bool> DeleteVenueAsync(Guid venueId)
        {
            try
            {
                var venue = await _context.EventVenues
                    .Where(v => v.VenueId == venueId && v.DeletedAt == null)
                    .FirstOrDefaultAsync();

                if (venue == null)
                {
                    return false;
                }

                // Soft delete
                venue.DeletedAt = DateTime.Now;
                venue.ModifiedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Venue deleted successfully with ID: {VenueId}", venueId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting venue with ID: {VenueId}", venueId);
                throw;
            }
        }

        public async Task<bool> VenueExistsAsync(Guid venueId)
        {
            try
            {
                return await _context.EventVenues
                    .Where(v => v.VenueId == venueId && v.DeletedAt == null)
                    .AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if venue exists with ID: {VenueId}", venueId);
                throw;
            }
        }
    }
}
