using System.Collections.ObjectModel;

namespace PWD.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public string Manager { get; set; }

        public Collection<Instructor> Instructors { get; set; }
        public Collection<Course> Courses { get; set; }
        public Collection<Trainee> Trainees { get; set; }



    }
}
