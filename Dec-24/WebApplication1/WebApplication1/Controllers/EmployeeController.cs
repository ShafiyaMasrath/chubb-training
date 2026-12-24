using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        public String  Index()
        {
            return "Employee Controller";
        }
        public String Department()
        {
            return "Department";
        }
        public int Salary()
        {
            return 90;
        }

    }
}
