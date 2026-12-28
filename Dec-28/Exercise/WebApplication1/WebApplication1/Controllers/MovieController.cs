using Microsoft.AspNetCore.Mvc;

namespace MVCPractice.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Duration"] = "169 minutes";
            ViewData["ReleaseYear"] = 2014;

            // Retrieving ViewData using ViewBag
            ViewBag.MovieName = ViewData["MovieName"];

            return View();
        }

        public IActionResult Recommendations()
        {
            ViewBag.Recommendations = new List<string>
            {
                "Inception",
                "The Prestige",
                "The Dark Knight",
                "Dunkirk",
                "Tenet"
            };

            return View();
        }
    }
}