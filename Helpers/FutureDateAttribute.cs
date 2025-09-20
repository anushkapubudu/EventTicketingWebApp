using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Helpers
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime date)
            {
                return date > DateTime.Now;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"The {name} must be a future date and time.";
        }
    }
}
