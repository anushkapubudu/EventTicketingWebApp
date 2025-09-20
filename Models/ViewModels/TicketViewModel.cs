using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    public class TicketViewModel
    {
        public int TicketID { get; set; }
        public int BookingID { get; set; }

        [Required]
        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [Display(Name = "Subtitle")]
        public string Subtitle { get; set; }

        [Display(Name = "Organizer")]
        public string Organizer { get; set; }

        [Display(Name = "Venue")]
        public string Venue { get; set; }

        [Required]
        [Display(Name = "Event Date")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Display(Name = "Event Time")]
        [DataType(DataType.Time)]
        public string EventTime { get; set; }

        [Display(Name = "Event Type")]
        public string Type { get; set; }

        [Display(Name = "Date Category")]
        public string DateType { get; set; }

        [Display(Name = "Attendee Name")]
        public string AttendeeName { get; set; }

        [Display(Name = "Ticket Type")]
        public string TicketType { get; set; }

        [Display(Name = "Seat Number")]
        public string SeatNumber { get; set; }

        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Total Amount Paid")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "QR Code Data")]
        public string QRCodeData { get; set; }

        [Display(Name = "Special Notes")]
        public string SpecialNotes { get; set; }

        [Display(Name = "Additional Notes")]
        public string Notes { get; set; }
    }
}
