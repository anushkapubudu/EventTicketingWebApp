using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;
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
        public async Task<bool> CreateVenueAsync(AdminVenueViewModel model)
        {
            try
            {
                var newVenue = new EventVenue
                {
                    VenueId = Guid.NewGuid(),
                    Name = model.Name,
                    Address = $"{model.Address}, {model.City}",
                    Capacity = model.Capacity
                };

                _context.EventVenues.Add(newVenue);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CreateVenueAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteVenueAsync(Guid venueId)
        {
            try
            {
                var venue = await _context.EventVenues.FirstOrDefaultAsync(v => v.VenueId == venueId);
                if (venue == null) return false;

                _context.EventVenues.Remove(venue);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in DeleteVenueAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<List<AdminVenueViewModel>> GetAllVenuesAsync()
        {
            try
            {
                var venues = await _context.EventVenues.ToListAsync();

                return venues.Select(v => new AdminVenueViewModel
                {
                    VenueID = v.VenueId.GetHashCode(), // You can also map Guid to string if needed
                    Name = v.Name,
                    Address = v.Address,
                    City = ExtractCityFromAddress(v.Address), // Optional helper method
                    Capacity = v.Capacity
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetAllVenuesAsync: {ex.Message}");
                return new List<AdminVenueViewModel>();
            }
        }
        // Optional helper method to extract city from Address if stored as "Street, City"
        private string ExtractCityFromAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return string.Empty;
            var parts = address.Split(',', StringSplitOptions.TrimEntries);
            return parts.Length > 1 ? parts.Last() : string.Empty;
        }

        public async Task<AdminVenueViewModel> GetVenueByIdAsync(Guid venueId)
        {
            try
            {
                var venue = await _context.EventVenues.FirstOrDefaultAsync(v => v.VenueId == venueId);
                if (venue == null) return null;

                return new AdminVenueViewModel
                {
                    VenueID = venue.VenueId.GetHashCode(),
                    Name = venue.Name,
                    Address = venue.Address,
                    City = ExtractCityFromAddress(venue.Address),
                    Capacity = venue.Capacity
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetVenueByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateVenueAsync(AdminVenueViewModel model)
        {
            try
            {
                var venue = await _context.EventVenues.FirstOrDefaultAsync(v => v.VenueId.GetHashCode() == model.VenueID);
                if (venue == null) return false;

                venue.Name = model.Name;
                venue.Address = $"{model.Address}, {model.City}";
                venue.Capacity = model.Capacity;

                _context.EventVenues.Update(venue);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateVenueAsync: {ex.Message}");
                return false;
            }
        }
    }
}
