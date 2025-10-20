using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PWD.Models;
using PWD.Repositre;
using PWD.ViewModel;

namespace PWD.Controllers
{
    public class CourseController : Controller
    {

        //Context context = new Context();
        ICourseRepository courseRepo;
        IDepartmentRepository deptRepo;
        public CourseController(ICourseRepository courseRepository,IDepartmentRepository departmentRepository)
        {
            courseRepo = courseRepository;
            deptRepo = departmentRepository;
        }
        public IActionResult Index()
        {
            List<Course> courses = courseRepo.GetAll();  ///context.Courses.ToList();
            return View(courses);
        }
        public IActionResult New()
        {

            List<Department> departments = deptRepo.GetAll(); ///context.Departments.ToList();
            CourseDetailsDepartment sd = new CourseDetailsDepartment();
            sd.Departments= departments;    
            return View(sd);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddNew(Course course)
        {
            if (ModelState.IsValid)
            {
                courseRepo.Add(course);
                //context.Courses.Add(course);
                courseRepo.Save();
                //context.SaveChanges();
                return RedirectToAction("Index", "Course");
            }
            List<Department> departments = deptRepo.GetAll(); //context.Departments.ToList();
            
            CourseDetailsDepartment sd = new CourseDetailsDepartment();
            sd.Departments = departments;
            sd.Name = course.Name;
            sd.Hours = course.Hours;
            sd.Degree = course.Degree;
            sd.MinDegree = course.MinDegree;
            return View("New",sd);
        }
        public IActionResult CheckMinDegree(int MinDegree, int Degree)
        {
            if (MinDegree >= Degree)
                return Json($"Minimum degree must be less than degree ({Degree}).");
            return Json(true);
        }

        public IActionResult CheckHOurs(int Hours)
        {
            if (Hours %3!=0)
                return Json($"Hours Must be Divide by 3 ({Hours}).");
            return Json(true);
        }
    }
}
