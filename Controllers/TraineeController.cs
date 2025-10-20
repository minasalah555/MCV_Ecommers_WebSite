using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PWD.Models;
using PWD.ViewModel;

namespace PWD.Controllers
{
    public class TraineeController : Controller
    {
        Context context=new Context();

        [HttpGet("trinee/{id}/{crs}")]
        public IActionResult ShowResult(int id, int crs)
        {
            //CrsResult trinee = context.CrsResults
            //      .Include(crs => crs.Course)
            //      .Include(crs => crs.Trainee)
            //      .FirstOrDefault(t => t.TraineeID == id && t.CourseID == crs);


            var trinee =
                context.CrsResults
                .Where(t => t.TraineeID == id && crs == t.CourseID)
                .Select(t => new
                {
                    CourseName = t.Course.Name,
                    DegreeStudent = t.Degree,
                    TrineeName = t.Trainee.Name,
                    MinDegree = t.Course.MinDegree,
                });
            

            TrineeNameCourseNameColorDegreeViewModel TCColor = 
                new TrineeNameCourseNameColorDegreeViewModel();
            foreach (var item in trinee)
            {
                TCColor.CourseName = item.CourseName;
                TCColor.TrineeName = item.TrineeName;
                TCColor.Degree = item.DegreeStudent;
                if (item.DegreeStudent >=item.MinDegree)
                {
                    TCColor.Color = "green";
                    TCColor.Status = "Pass";
                }
                else
                {
                    TCColor.Color = "red";
                    TCColor.Status = "Fail";

                }
            }
          

          

            return View(TCColor);
        }
        public IActionResult GetAllStudentDegree(int id )
        {

            #region DiffWay of get Data From Database 
            /// select Data by use Include But this Get All Object 
            /// Like Make *  Not recommanded for use 
            //string name = context.Trainees.FirstOrDefault(s => s.ID == id).Name;
            //var crs = context.CrsResults
            //    .Include(s => s.Course)
            //    .Where(s => s.TraineeID == id);

            //var trinee = context.Trainees.Include(t => t.CrsResults).ThenInclude(r => r.Course).FirstOrDefault(d => d.ID == id);
            /// select Data by use Projection But this 
            /// specific Data from Database

            //var result= context.CrsResults
            //     .Where(s => s.TraineeID == id)
            //     .Select(t => new
            //     {
            //         CourseName = t.Course.Name,
            //         TrineeName=t.Trainee.Name,  
            //         grade=t.Degree,
            //         MinDegree = t.Course.MinDegree,
            //     });

            //Trainee trainee = context.Trainees.FirstOrDefault(s => s.ID == id); 
            //TrineeNameCoursesNameColorDegreeViewModel tr =
            //    new TrineeNameCoursesNameColorDegreeViewModel();
            //List<string> colors = new List<string>();
            //List<string> courses = new List<string>();
            //List<int> Degrees = new List<int>();



            //foreach (var item in result)
            //{
            //    tr.Name = item.TrineeName;
            //    courses.Add(item.CourseName);
            //    Degrees.Add(item.grade);
            //    if (item.grade >= item.MinDegree)
            //    {
            //        colors.Add("green");
            //    }
            //    else
            //    {
            //        colors.Add("red");
            //    }
            //}

            //tr.Name = name;
            // foreach (var item in crs)
            // {
            //     courses.Add(item.Course.Name);
            //     Degrees.Add(item.Degree);
            //     if (item.Degree >= item.Course.MinDegree)
            //     {
            //         colors.Add("green");
            //     }
            //     else
            //     {
            //         colors.Add("red");
            //     }
            // }
            //tr.Courses = courses;
            //tr.Degrees = Degrees;
            //tr.Colors = colors;
            //return View(tr);

            #endregion




            List<CourseDetails> result = context.CrsResults
               .Where(s => s.TraineeID == id)
               .Select(t => new CourseDetails
               {
                   stdName = t.Trainee.Name,
                   courseName = t.Course.Name,
                   grade = t.Degree,
                   Color = t.Degree >= t.Course.MinDegree ? "green" : "red",
                   Status = t.Degree >= t.Course.MinDegree ? "Pass" : "Fail"
                    
               }).ToList();
            string traineName = result.Select(x => x.stdName).FirstOrDefault();

            CourseDetailsTraineeName temp2 = new CourseDetailsTraineeName()
            {
                StudentName = traineName,
                CourseDetails = result
            };
            return View(temp2);
        }
        public IActionResult GetAllCourseStudents(int id)
        {
            var course = context.CrsResults
                 .Where(t => t.CourseID == id)
                 .Select(t => new
                 {
                     // new TrineesCourseGreedeColorSatausViewModel() { 
                     //     CourseName=t.Course.Name,
                     //     StudNames=t.Trainee.
                     ////}
                     CourseName = t.Course.Name,
                     TrineeName = t.Trainee.Name,
                     grade = t.Degree,
                     MinDegree = t.Course.MinDegree,
                 });

            TrineesCourseGreedeColorSatausViewModel tc =
                new TrineesCourseGreedeColorSatausViewModel();

            //tc.CourseName = course.Name;
            List<string> colors = new List<string>();
            List<string> trinees = new List<string>();
            List<string> Status = new List<string>();
            List<int> Degrees = new List<int>();
            foreach (var item in course)
            {
                tc.CourseName = item.CourseName;
                Degrees.Add(item.grade);
                trinees.Add(item.TrineeName);

                if(item.grade >= item.MinDegree)
                {

                    colors.Add("green");
                    Status.Add("Pass");
                }
                else
                {
                    colors.Add("red");
                    Status.Add("Fail");

                }
            }
            tc.Colors = colors;
            tc.StudNames = trinees;
            tc.Status = Status;
            tc.Grades = Degrees;
            return View("GetAllCourseStudents", tc);
        }
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("Username", "Mina");
            HttpContext.Session.SetInt32("Password", 123);

            return Content("Save Session");
        }
        public IActionResult GetSession()
        {
            string name = HttpContext.Session.GetString("Username");
            int password = HttpContext.Session.GetInt32("Password").Value;
            return Content($"UserName = {name} , Password = {password}");

        }
        ///Search on it Important 
        ///paraller programming  && banch park  && Projection
    }
}
