using System.ComponentModel.DataAnnotations;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Models.ViewModels
{
    public class EditEventViewModel
    {
        public Guid EventId { get; set; }

        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(200, ErrorMessage = "Event title cannot exceed 200 characters.")]
        [Display(Name = "Event Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        [DateTimeHelper.FutureDate(ErrorMessage = "Event date must be in the future.")]
        [Display(Name = "Event Date")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Venue is required.")]
        [Display(Name = "Venue")]
        public Guid VenueId { get; set; }

        [Display(Name = "Event Banner URL")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? EventBanner { get; set; }

        [Display(Name = "Status")]
        public EventStatus Status { get; set; }

        public List<EditTicketTypeViewModel> TicketTypes { get; set; } = new List<EditTicketTypeViewModel>();

        // For dropdown population
        public List<EventCategory> Categories { get; set; } = new List<EventCategory>();
        public List<EventVenue> Venues { get; set; } = new List<EventVenue>();
    }

    public class EditTicketTypeViewModel
    {
        public Guid? TicketTypeId { get; set; }

        [Required(ErrorMessage = "Ticket type name is required.")]
        [StringLength(100, ErrorMessage = "Ticket type name cannot exceed 100 characters.")]
        [Display(Name = "Ticket Type Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Available quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Available quantity must be at least 1.")]
        [Display(Name = "Available Quantity")]
        public int AvailableQuantity { get; set; }
    }
}
