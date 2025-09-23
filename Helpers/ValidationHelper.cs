using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Helpers
{
    public static class ValidationHelper
    {
        public class PerUserLimitValidationAttribute : ValidationAttribute
        {
            private readonly string _totalUsageLimitPropertyName;

            public PerUserLimitValidationAttribute(string totalUsageLimitPropertyName)
            {
                _totalUsageLimitPropertyName = totalUsageLimitPropertyName;
            }

            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                var totalUsageLimitProperty = validationContext.ObjectType.GetProperty(_totalUsageLimitPropertyName);

                if (totalUsageLimitProperty == null)
                {
                    return new ValidationResult($"Property {_totalUsageLimitPropertyName} not found.");
                }

                var perUserLimitValue = value;
                var totalUsageLimitValue = totalUsageLimitProperty.GetValue(validationContext.ObjectInstance);

                if (perUserLimitValue == null || totalUsageLimitValue == null || 
                    perUserLimitValue.Equals(default(int)) || totalUsageLimitValue.Equals(default(int)))
                {
                    return ValidationResult.Success;
                }

                var perUserLimit = (int)perUserLimitValue;
                var totalUsageLimit = (int)totalUsageLimitValue;

                if (perUserLimit > totalUsageLimit)
                {
                    return new ValidationResult("Per user limit cannot be greater than total usage limit.");
                }

                return ValidationResult.Success;
            }
        }

        public class UniquePromoCodeValidationAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return ValidationResult.Success;
                }

                return ValidationResult.Success;
            }
        }

        public class RangeValidationAttribute : ValidationAttribute
        {
            private readonly double _minimum;
            private readonly double _maximum;

            public RangeValidationAttribute(double minimum, double maximum)
            {
                _minimum = minimum;
                _maximum = maximum;
            }

            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value == null)
                {
                    return ValidationResult.Success;
                }

                if (value is IConvertible convertible)
                {
                    try
                    {
                        var doubleValue = Convert.ToDouble(convertible);
                        
                        if (doubleValue < _minimum || doubleValue > _maximum)
                        {
                            return new ValidationResult($"The {validationContext.DisplayName} must be between {_minimum} and {_maximum}.");
                        }
                    }
                    catch
                    {
                        return new ValidationResult($"The {validationContext.DisplayName} is not a valid number.");
                    }
                }

                return ValidationResult.Success;
            }
        }

        public static class Utils
        {
            public static bool IsValidPerUserLimit(int perUserLimit, int totalUsageLimit)
            {
                return perUserLimit <= totalUsageLimit;
            }

            public static bool IsValidPromoCodeFormat(string promoCode)
            {
                if (string.IsNullOrWhiteSpace(promoCode))
                    return false;

                return System.Text.RegularExpressions.Regex.IsMatch(promoCode, @"^[A-Za-z0-9]+$");
            }

            public static bool IsInRange(double value, double minimum, double maximum)
            {
                return value >= minimum && value <= maximum;
            }
        }
    }
}