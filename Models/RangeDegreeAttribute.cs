using System.ComponentModel.DataAnnotations;

namespace PWD.Models
{
    public class RangeDegreeAttribute: ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            int Degree = int.Parse(value.ToString());
             
            if (Degree>=50 && Degree<=100)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult("Degree is out of Range (50 - 100) ");
        }
    }
}
