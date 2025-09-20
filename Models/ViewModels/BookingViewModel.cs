using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    public class BookingViewModel
    {
        [Required]
        [Display(Name = "Booking ID")]
        public int BookingID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [Display(Name = "Event Date")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required]
        public string UserID { get; set; }

        [Display(Name = "Attendee Name")]
        public string AttendeeName { get; set; }

        [Display(Name = "Ticket Type")]
        public string TicketType { get; set; } // e.g., "VIP", "Regular"

        [Display(Name = "Seat Number")]
        public string SeatNumber { get; set; } // e.g., "A12"

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 20, ErrorMessage = "You can only book between 1 and 20 tickets.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Please select a payment method.")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } // e.g., "Credit Card", "Cash"

        [DataType(DataType.Currency)]
        [Display(Name = "Total Paid")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Booking Status")]
        public string BookingStatus { get; set; } // e.g., "Confirmed", "Pending", "Cancelled"

        [Display(Name = "Special Notes")]
        [StringLength(250, ErrorMessage = "Special notes cannot exceed 250 characters.")]
        public string SpecialNotes { get; set; }
    }
}
