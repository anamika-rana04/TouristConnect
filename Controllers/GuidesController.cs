using Microsoft.AspNetCore.Mvc;
using TouristConnect.Data;
using System.Linq;

namespace TouristConnect.Controllers
{
    public class GuidesController : Controller
    {
        private readonly TouristDbContext _context;

        public GuidesController(TouristDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Register", "Account");
            }

            
            var guides = _context.Guides.ToList();
            return View(guides);
        }
    }
}
