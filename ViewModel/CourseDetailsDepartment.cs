using Microsoft.AspNetCore.Mvc;
using PWD.Models;
using System.ComponentModel.DataAnnotations;

namespace PWD.ViewModel
{
    public class CourseDetailsDepartment
    {
        [Unique]
        [minLen]
        public string Name { get; set; }
        [RangeDegree]

        public int Degree { get; set; }
         [Remote(action: "CheckMinDegree", controller: "Course",
         AdditionalFields = nameof(Degree),
         ErrorMessage = "Minimum degree must be less than degree")]
        public int MinDegree { get; set; }
        [Remote(action: "CheckHOurs", controller: "Course",
     
      ErrorMessage = "Must be Divied by 3")]
        public int Hours { get; set; }
        public List<Department> Departments { get; set; }
        [Display(Name="Department")]
        public int DepartmentID { get; set; }   

    }
}
