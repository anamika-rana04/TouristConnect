using Microsoft.AspNetCore.Mvc;

namespace TouristConnect.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}