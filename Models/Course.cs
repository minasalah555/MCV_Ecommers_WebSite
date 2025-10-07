using System.Collections.ObjectModel;

namespace PWD.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public int Hours { get; set; }

        public int DepartmentID { get; set; }
        public Department Department { get; set; }

        public Collection<CrsResult> CrsResults { get; set; }

        public Collection<Instructor> instructors { get; set; }


    }
}
