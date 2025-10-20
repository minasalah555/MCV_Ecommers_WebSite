using PWD.Models;

namespace PWD.Repositre
{
    public class CourseRepository : ICourseRepository
    {
        Context context;
        public CourseRepository(Context _context)
        {
            context = _context;  //////new Context();

        }
        public void Add(Course course)
        {
            context.Courses.Add(course);
        }

        public List<Course> GetAll()
        {
            return context.Courses.ToList();
        }

        public Course GetByID(int id)
        {
            return context.Courses.FirstOrDefault(c => c.ID == id);
        }

        public void Update(Course entity)
        {
            Course courseFromDB = GetByID(entity.ID);
            courseFromDB.Name = entity.Name;
            courseFromDB.Degree = entity.Degree;
            courseFromDB.MinDegree = entity.MinDegree;
            courseFromDB.Hours = entity.Hours;
            courseFromDB.DepartmentID = entity.DepartmentID;
        }
        public void Save()
        {
            context.SaveChanges();
        }
        public void Delete(int id)
        {
            Course course=  GetByID(id);
            context.Courses.Remove(course);
        }

      
    }
}
