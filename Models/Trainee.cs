using System.Collections.ObjectModel;

namespace PWD.Models
{
    public class Trainee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }
        public int Grade { get; set; }
        public int DepartmentID { get; set; }
        public Department Department { get; set; }

        public Collection<CrsResult> CrsResults { get; set; }

    }
}
