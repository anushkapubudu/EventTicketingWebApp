using EventTicketingWebApp.Helpers;
using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Data.Entities
{
    public class PromotionalDiscount : CommonProps
    {
        public Guid DiscountId { get; set; }

        [Required(ErrorMessage = "Promo code is required.")]
        [StringLength(50, ErrorMessage = "Promo code cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Promo code can only contain letters and numbers (no spaces or special characters).")]
        [Display(Name = "Promo Code")]
        public string PromoCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount value is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Discount value must be greater than 0.")]
        [Display(Name = "Discount Value")]
        public decimal Value { get; set; }

        [Required(ErrorMessage = "Valid from date is required.")]
        [DateTimeHelper.FutureDateValidation]
        [Display(Name = "Valid From")]
        public DateTime ValidFrom { get; set; }

        [Required(ErrorMessage = "Valid to date is required.")]
        [Display(Name = "Valid To")]
        [DateTimeHelper.DateRangeValidation("ValidFrom", "ValidTo")]
        public DateTime ValidTo { get; set; }

        [Required(ErrorMessage = "Total usage limit is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Total usage limit must be at least 1.")]
        [Display(Name = "Total Usage Limit")]
        public int TotalUsageLimit { get; set; }

        [Required(ErrorMessage = "Per user limit is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Per user limit must be at least 1.")]
        [ValidationHelper.PerUserLimitValidation("TotalUsageLimit")]
        [Display(Name = "Per User Limit")]
        public int PerUserLimit { get; set; }

        // Navigation properties
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<DiscountUsage> DiscountUsages { get; set; } = new List<DiscountUsage>();
    }
}
