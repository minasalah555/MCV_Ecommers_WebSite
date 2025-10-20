using PWD.Models;

namespace PWD.Repositre
{
    public class DepartmentRepository : IDepartmentRepository
    {
        Context context;
        public DepartmentRepository(Context _context)
        {
            context = _context;   /// new Context();
        }
        public void Add(Department entity)
        {
            context.Departments.Add(entity);
        }

        public void Delete(int id)
        {
            Department department = GetByID(id);
            context.Departments.Remove(department);
        }

        public List<Department> GetAll()
        {
           return context.Departments.ToList();
        }

        public Department GetByID(int id)
        {
            return context.Departments.FirstOrDefault(d => d.ID==id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void Update(Department entity)
        {

            Department departmentFromDb= context.Departments.FirstOrDefault(d=>d.ID==entity.ID);
            departmentFromDb.Name = entity.Name;
            departmentFromDb.Manager = entity.Manager;
        }
    }
}
