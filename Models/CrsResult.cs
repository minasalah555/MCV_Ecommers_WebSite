namespace PWD.Models
{
    public class CrsResult
    {
        public int ID { get; set; }
        public int Degree { get; set; }

        public int CourseID { get; set; }
        public Course Course { get; set; }

        public int TraineeID { get; set; }

        public Trainee Trainee { get; set; }


    }
}
