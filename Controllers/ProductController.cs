using Microsoft.AspNetCore.Mvc;
using PWD.Models;

namespace PWD.Controllers
{
    public class ProductController : Controller
    {

        public IActionResult GetAll() {
            SampleData sampleData=new SampleData();
            List<Product> products = sampleData.Products;

            return View("ShowAll",products);
            // Views/Product/ShowAll => Model=>List<Product>
        }
        public IActionResult Details(int id)
        {
            
            SampleData sampleData = new SampleData();
            Product product = sampleData.Products.FirstOrDefault(p => p.ID == id);
            
            return View("ShowDetails", product);
            // Views/Product/ShowAll => Model=>List<Product>
        }


        // Product/ShowMSG
        public string ShowMSG()
        {
            return "Hello MCV";
        }
        /// ContentResult Contain string and Other things
        public ContentResult ShowMsg2()
        {
            /// if you make function return Employee what will this function do
            /// 1- declare Employee 
            /// 2- set value from Database Or Set static by my self
            /// 3- return object from employee

            // declare
            ContentResult contentResult = new ContentResult();
            // set
            contentResult.Content = "Mina";
            //return 
            return contentResult;

        }
        // if you Want to declare function return View

        public ViewResult ShowMSG3()
        {
            /// declare
            ViewResult view = new ViewResult();
            /// set it need name of view i will return it 
            // Views/Product/View1.cshtml // this is the pass it will Seach onit 
            // Views/Shared/View1.cshtml // Second Solution Search on this pass  
            
            view.ViewName = "View1";

            /// return 
            return view;
        }

        /// /product/ShowMix/1
        public IActionResult ShowMix(int id)
        {
            if (id % 2 == 0)
            {
                //ContentResult contentResult = new ContentResult();
                //contentResult.Content = "Mina";
                //return contentResult;
                // == 
                return Content("Mina");
            }
            else
            {
                //ViewResult view = new ViewResult();
                //view.ViewName = "View1";
                //return view;
                // == 
                return View("View1");
            }
        }

        // You Can return some Type 
        //for every type You Want to return it make Class 
        // every type have Function make Three Steps that you make it inhert from controller
        //string ====>ContentResult  --> Content
        //view  ===> ViewResult ==> View 
        //file  ===>fileResult   --> File
        //json  ===>jsonResult   ==> Json 
        //javaScript ===>javaScriptResult
        //redirect  =====> redirectResult


        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
