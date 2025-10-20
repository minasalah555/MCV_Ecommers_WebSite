using System.ComponentModel.DataAnnotations;

namespace PWD.Models
{
    public class UniqueAttribute: ValidationAttribute
    {

        protected override ValidationResult? IsValid
            (object? value, ValidationContext validationContext)
        {
            string name = value.ToString();
            Context context = new Context();
            Course course = validationContext.ObjectInstance as Course;
           Course crs= context
                .Courses
                .FirstOrDefault(c => c.Name == name 
                && c.DepartmentID == course.DepartmentID);

            if (crs == null)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("A course with the same name already exists in this department.");


            //return base.IsValid(value, validationContext);
        }
    }
}
