using System.Threading.Tasks;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IVenueService
    {
        /// <summary>
        /// Get all venues (for admin view)
        /// </summary>
        Task<List<AdminVenueViewModel>> GetAllVenuesAsync();

        /// <summary>
        /// Get a single venue by ID
        /// </summary>
        Task<AdminVenueViewModel> GetVenueByIdAsync(Guid venueId);

        /// <summary>
        /// Create a new venue
        /// </summary>
        Task<bool> CreateVenueAsync(AdminVenueViewModel model);

        /// <summary>
        /// Update an existing venue
        /// </summary>
        Task<bool> UpdateVenueAsync(AdminVenueViewModel model);

        /// <summary>
        /// Delete a venue by ID
        /// </summary>
        Task<bool> DeleteVenueAsync(Guid venueId);

       
       

    }
}
