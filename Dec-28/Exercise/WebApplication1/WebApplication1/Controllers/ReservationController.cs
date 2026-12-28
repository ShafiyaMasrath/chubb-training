using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            ViewData["Roon Tyoe"] = "Deluxe";
            ViewBag.HotelName = "Grand Hotel";
            TempData["Message"] = "Your hotel booking was successful!";

            return RedirectToAction("Confirmation");

        }
        public IActionResult Confirmation()
        {
            ViewBag.Message = TempData.Peek("Message");

            // Retain the value for the next request
            TempData.Keep("Message");

            return View();
        }
    }
}
