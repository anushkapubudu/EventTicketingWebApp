using System.ComponentModel.DataAnnotations;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Models.ViewModels
{
    public class OrganizerProfileViewModel
    {
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(200, ErrorMessage = "Organization name cannot exceed 200 characters.")]
        [Display(Name = "Organization Name")]
        public string? OrganizationName { get; set; }

        [Phone(ErrorMessage = "Please enter a valid organization telephone number.")]
        [StringLength(20, ErrorMessage = "Organization telephone cannot exceed 20 characters.")]
        [Display(Name = "Organization Telephone")]
        public string? OrganizationTelephone { get; set; }

        [StringLength(500, ErrorMessage = "Organization address cannot exceed 500 characters.")]
        [Display(Name = "Organization Address")]
        public string? OrganizationAddress { get; set; }

        [StringLength(1000, ErrorMessage = "Organization description cannot exceed 1000 characters.")]
        [Display(Name = "Organization Description")]
        public string? OrganizationDescription { get; set; }

        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
    }
}
