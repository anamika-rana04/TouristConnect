using Microsoft.AspNetCore.Mvc;
using TouristConnect.Data;
using System.Linq;

namespace TouristConnect.Controllers
{
    public class HotelsController : Controller
    {
        private readonly TouristDbContext _context;

        public HotelsController(TouristDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Register", "Account");
            }

            var hotels = _context.Hotels.ToList();
            return View(hotels);
        }
    }
}
