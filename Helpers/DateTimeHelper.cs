using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Helpers
{
    public static class DateTimeHelper
    {
        public class FutureDateValidationAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value == null)
                {
                    return ValidationResult.Success;
                }

                if (value is DateTime dateValue)
                {
                    if (dateValue < DateTime.Now.AddMinutes(-5))
                    {
                        return new ValidationResult("Valid From date cannot be in the past.");
                    }
                }

                return ValidationResult.Success;
            }
        }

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

        public class DateRangeValidationAttribute : ValidationAttribute
        {
            private readonly string _startDatePropertyName;
            private readonly string _endDatePropertyName;

            public DateRangeValidationAttribute(string startDatePropertyName, string endDatePropertyName)
            {
                _startDatePropertyName = startDatePropertyName;
                _endDatePropertyName = endDatePropertyName;
            }

            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                var startDateProperty = validationContext.ObjectType.GetProperty(_startDatePropertyName);
                var endDateProperty = validationContext.ObjectType.GetProperty(_endDatePropertyName);

                if (startDateProperty == null || endDateProperty == null)
                {
                    return new ValidationResult($"Properties {_startDatePropertyName} and {_endDatePropertyName} not found.");
                }

                var startDateValue = startDateProperty.GetValue(validationContext.ObjectInstance);
                var endDateValue = endDateProperty.GetValue(validationContext.ObjectInstance);

                if (startDateValue == null || endDateValue == null || 
                    startDateValue.Equals(default(DateTime)) || endDateValue.Equals(default(DateTime)))
                {
                    return ValidationResult.Success;
                }

                var startDate = (DateTime)startDateValue;
                var endDate = (DateTime)endDateValue;

                if (startDate >= endDate)
                {
                    return new ValidationResult("Valid From date must be before Valid To date.");
                }

                return ValidationResult.Success;
            }
        }

        public static class Utils
        {
            public static DateTime GetDefaultStartDate()
            {
                return DateTime.Now.AddMinutes(2);
            }

            public static DateTime GetDefaultEndDate()
            {
                return DateTime.Today.AddMonths(1).AddHours(23).AddMinutes(59);
            }

            public static bool IsFutureDate(DateTime date, int toleranceMinutes = -5)
            {
                return date >= DateTime.Now.AddMinutes(toleranceMinutes);
            }

            public static bool IsValidDateRange(DateTime startDate, DateTime endDate)
            {
                return startDate < endDate;
            }

            public static string FormatForDateTimeLocal(DateTime date)
            {
                return date.ToString("yyyy-MM-ddTHH:mm");
            }
        }
    }
}