using EventTicketingWebApp.Helpers;
using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Data.Entities
{
    public class EventVenue : CommonProps
    {
        public Guid VenueId { get; set; }

        [Required(ErrorMessage = "Venue name is required.")]
        [StringLength(100, ErrorMessage = "Venue name cannot exceed 100 characters.")]
        [Display(Name = "Venue Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1.")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [StringLength(100, ErrorMessage = "Contact information cannot exceed 100 characters.")]
        [Display(Name = "Contact Information")]
        public string? ContactInfo { get; set; }

        [StringLength(500, ErrorMessage = "Map URL cannot exceed 500 characters.")]
        [Display(Name = "Map URL")]
        public string? MapUrl { get; set; }

        // Navigation properties
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
