using System.ComponentModel.DataAnnotations;

namespace Domain.Attributes;

public class PreviousDateAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value is DateTime dateTime)
        {
            return dateTime <= DateTime.UtcNow;
        }
        return false;
    }
}