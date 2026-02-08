using System.ComponentModel.DataAnnotations;

namespace HealthcareApi.Web.Validation;

public class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime dateTime)
        {
            return dateTime <= DateTime.Now;
        }
        if (value is DateOnly dateOnly)
        {
            return dateOnly <= DateOnly.FromDateTime(DateTime.Now);
        }
        return true;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} cannot be in the future.";
    }
}
