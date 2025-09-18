using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    public class AdminEventViewModel
    {
        public Guid EventID { get; set; }            // changed from int
        [Required]
        public string Name { get; set; }
        [Required]
        public Guid CategoryID { get; set; }         // changed from int
        [Required]
        public Guid VenueID { get; set; }            // changed from int
        [Required]
        public DateTime DateTime { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Capacity { get; set; }
        public string Description { get; set; }

        // UI helpers
        public string CategoryName { get; set; }
        public string VenueName { get; set; }



    }
}
