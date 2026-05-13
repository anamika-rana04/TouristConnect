using Microsoft.AspNetCore.Mvc;
using TouristConnect.Data;
using System.Linq;

namespace TouristConnect.Controllers
{
    public class PlacesController : Controller
    {
        private readonly TouristDbContext _context;

        public PlacesController(TouristDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Register", "Account");
            }

            var places = _context.Places.ToList();
            return View(places);
        }
    }
}
