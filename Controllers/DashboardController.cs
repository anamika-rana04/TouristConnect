using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TouristConnect.Data;
using TouristConnect.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace TouristConnect.Controllers
{
    public class DashboardController : Controller
    {
        private readonly TouristDbContext _context;

        public DashboardController(TouristDbContext context)
        {
            _context = context;
        }

        private List<Booking> GetUserBookings(string userName)
        {
            return _context.Bookings.Where(b => b.UserName == userName).ToList();
        }

        private List<Place> GetExploredPlaces()
        {
            // For now, we return all places as "explored" for demonstration
            return _context.Places.ToList();
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.Find(userId);
            if (user == null)
            {
                return RedirectToAction("Logout", "Account");
            }

            var bookings = GetUserBookings(user.Name);
            var places = GetExploredPlaces();

            var dashboardData = new DashboardViewModel
            {
                UserId = user.Id,
                UserName = user.Name,
                UserEmail = user.Email,
                JoinDate = user.JoinDate,
                TotalBookings = bookings.Count,
                TotalExplorations = places.Count,
                UserBookings = bookings,
                ExploredPlaces = places
            };

            return View(dashboardData);
        }

        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.Find(userId);
            if (user == null)
            {
                return RedirectToAction("Logout", "Account");
            }

            var profileData = new DashboardViewModel
            {
                UserId = user.Id,
                UserName = user.Name,
                UserEmail = user.Email,
                JoinDate = user.JoinDate
            };

            return View(profileData);
        }

        public IActionResult Bookings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var userName = HttpContext.Session.GetString("UserName") ?? "Tourist User";
            var bookings = GetUserBookings(userName);

            return View(bookings);
        }

        public IActionResult Explorations()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var places = GetExploredPlaces();
            return View(places);
        }
    }

    public class DashboardViewModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; }
        public int TotalBookings { get; set; }
        public int TotalExplorations { get; set; }
        public List<Booking> UserBookings { get; set; } = new List<Booking>();
        public List<Place> ExploredPlaces { get; set; } = new List<Place>();
    }
}
