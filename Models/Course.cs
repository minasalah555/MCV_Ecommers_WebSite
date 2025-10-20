using Microsoft.AspNetCore.Mvc;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace PWD.Models
{
    public class Course
    {
        public int ID { get; set; }
        //[Unique]
        //[minLen]
        public string Name { get; set; }
        //[RangeDegree]
        public int Degree { get; set; }

        //[Remote(action: "CheckMinDegree", controller: "Course",
         //AdditionalFields = nameof(Degree),
         //ErrorMessage = "Minimum degree must be less than degree")]
        public int MinDegree { get; set; }


        public int Hours { get; set; }

        public int DepartmentID { get; set; }
        public Department? Department { get; set; }

        public Collection<CrsResult>? CrsResults { get; set; }
        public Collection<Instructor>? instructors { get; set; }


    }
}
