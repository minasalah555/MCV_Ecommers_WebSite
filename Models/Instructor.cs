namespace PWD.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Image   { get; set; }
        public int Salary { get; set; }
        public string? Address { get; set; }

        public int DepartmentID { get; set; }
        public Department Department { get; set; }

        public int CourseID { get; set; }
        public Course Course { get; set; }

    }
}
