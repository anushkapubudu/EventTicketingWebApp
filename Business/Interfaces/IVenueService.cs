using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IVenueService
    {
        Task<IEnumerable<EventVenue>> GetAllVenuesAsync();
        Task<EventVenue?> GetVenueByIdAsync(Guid venueId);
        Task<EventVenue> CreateVenueAsync(EventVenue venue);
        Task<EventVenue> UpdateVenueAsync(EventVenue venue);
        Task<bool> DeleteVenueAsync(Guid venueId);
        Task<bool> VenueExistsAsync(Guid venueId);
    }
}
