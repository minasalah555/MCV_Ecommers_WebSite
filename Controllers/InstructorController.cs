using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PWD.Models;
using PWD.ViewModel;
using System.Linq;

namespace PWD.Controllers
{
    public class InstructorController : Controller
    {
        Context context=new Context();
        //  Instructor/GetAllCourses?deptId=deptId
        public IActionResult GetAllCourses(int deptId)
        {
           List<Course> courses= context.Courses.Where(c => c.DepartmentID == deptId).ToList();
            return Json(courses);
        }
        public IActionResult AddInstructor()
        {
            List<Department> departments=  context.Departments.ToList();
            List<Course> Courses=  context.Courses.ToList();
            AddInstructorData addInstructorData = new AddInstructorData();
            addInstructorData.Courses = Courses;
            addInstructorData.Departments = departments;


            return View(addInstructorData);
        }
        public IActionResult SaveInstructor(Instructor instructor)
        {
            if (instructor.Image != null)
            {
                context.Instructors.Add(instructor);
                context.SaveChanges();
              return Redirect("Index");
            }

            return View("AddInstructor");
        }
        public IActionResult Index(string name)
        {
            if (name != null)
            {
                List<Instructor> instructors = context.Instructors.Where(s => s.Name.Contains(name)).ToList();
                return View(instructors);

            }
            else
            {
                List<Instructor> instructors = context.Instructors.ToList();
                return View(instructors);

            }
        }
        public IActionResult Details(int id)
        {
           Instructor instructor = context.Instructors.FirstOrDefault(s => s.ID==id);
            return View(instructor);
        }
       public IActionResult SetInSession(int age, string name)
        {

            HttpContext.Session.SetInt32("age", age);
            HttpContext.Session.SetString("name", name);    
            return Content("Save Data");
        }
        public IActionResult GetInSession()
        {

          int age1=  HttpContext.Session.GetInt32("age").Value; 
          string name1=  HttpContext.Session.GetString("name");
            return Content($"Name = {name1} , Age = {age1}");
        }


    }
}
