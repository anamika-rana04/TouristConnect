using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TouristConnect.Data;
using TouristConnect.Models;
using System;

namespace TouristConnect.Controllers
{
    public class BookingController : Controller
    {
        private readonly TouristDbContext _context;

        public BookingController(TouristDbContext context)
        {
            _context = context;
        }

        // GET: Booking Form
        public IActionResult Index(string type, string name, int price)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Register", "Account");
            }

            ViewBag.Type = type;
            ViewBag.Name = name;
            ViewBag.Price = price;

            return View();
        }

        // POST: Submit Form
        [HttpPost]
        public IActionResult Confirm(string customerName, string date, string type, string name, int price)
        {
            var booking = new Booking
            {
                UserName = customerName,
                ServiceName = name,
                BookingDate = DateTime.TryParse(date, out var d) ? d : DateTime.Now,
                Status = "Upcoming",
                Amount = price
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            ViewBag.CustomerName = customerName;
            ViewBag.Date = date;
            ViewBag.Type = type;
            ViewBag.Name = name;
            ViewBag.Price = price;

            return View("Receipt");
        }
    }
}
