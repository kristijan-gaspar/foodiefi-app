using System.ComponentModel.DataAnnotations;

namespace WebAPI.Attributes
{
    public class CustomDateValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime date)
            {
                return date <= DateTime.Today;

            }
            return false;
        }
    }
}
