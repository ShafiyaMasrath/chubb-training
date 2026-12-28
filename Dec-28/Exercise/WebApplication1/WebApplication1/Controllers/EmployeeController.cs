using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Display registration form
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Receive submitted form data
        [HttpPost]
        public IActionResult Register(Employee employee)
        {
            if (ModelState.IsValid)
            {
                return View("Details", employee);
            }

            return View(employee);
        }
    }
}
    
