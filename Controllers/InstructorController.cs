using Microsoft.AspNetCore.Mvc;
using PWD.Models;

namespace PWD.Controllers
{
    public class InstructorController : Controller
    {
        Context context=new Context();
        public IActionResult Index()
        {
            List<Instructor> instructors = context.Instructors.Select(s => s).ToList();

            return View(instructors);
        }
        public IActionResult Details(int id)
        {
           Instructor instructor = context.Instructors.FirstOrDefault(s => s.ID==id);

            return View(instructor);

        }
       
       
    }
}
