using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;

namespace PWD.Models
{
    public class minLenAttribute: ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string name = value.ToString();
           
           

            if (name.Length>= 2)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("A course name is Less Than 2 Char.");
        }
      
    }

}
