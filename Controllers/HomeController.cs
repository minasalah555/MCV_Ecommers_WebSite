using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PWD.Models;

namespace PWD.Controllers
{
    public class HomeController : Controller
    {


        public IActionResult ShowEvenOrOdd(int id)
        {
            if (id % 2 == 0)
            {
                //ContentResult contentResult = new ContentResult();
                //contentResult.Content = "";
                //return contentResult;
                return Content("IS Even Number");
            }
            else
            {
                //ViewResult view = new ViewResult();
                //view.ViewName = "";
                return View("IsOdd",id);
            }
        }



        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
