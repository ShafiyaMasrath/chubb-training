using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        /*public string Index()
        {



            return "This is the Index action method of the StudentController."; 
        }
        public IActionResult FirstName()
        {
            return View();
        }
        public IActionResult LastName()
        {
            return View();
        }*/

        /* ViewData["Name"] = "John Doe";
         ViewData["Age"] = 25;
         ViewData["Course"] = "Computer Science";
         ViewData["Marks"] = 90;
         return View();*/
        /*List<string> students = new List<string>
         {
             "John Doe",
             "Jane Smith",
             "Michael Johnson",
             "Emily Davis"
         };
         ViewData["Students"] = students;
         return View();
     }*/
        public IActionResult Index()
        {
            /*ViewBag.Name = "John Doe";
            ViewBag.Age = 25;
            ViewBag.Course = "Computer Science";
            ViewBag.Marks = 90;
            return View();*/
            /*List<string> students = new List<string>
             {
                 "John Doe",
                 "Jane Smith",
                 "Michael Johnson",
                 "Emily Davis"
             };
                        ViewBag.Students = students;
                        return View();*/
            ViewData["Name"] = "Rahul";
            ViewBag.Course = "BCA";
            TempData["Message"] = "Welcome to the Student Controller!";
            return RedirectToAction("Details");
        } 
        public IActionResult Details()
        {
            return View();
        }




        }
}
