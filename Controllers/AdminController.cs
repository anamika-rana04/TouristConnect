using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristConnect.Data;
using TouristConnect.Models;

namespace TouristConnect.Controllers
{
    public class AdminController : Controller
    {
        private readonly TouristDbContext _context;

        public AdminController(TouristDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.OrderByDescending(u => u.JoinDate).ToListAsync();
            var bookings = await _context.Bookings.OrderByDescending(b => b.BookingDate).ToListAsync();

            var viewModel = new AdminStatsViewModel
            {
                TotalUsers = users.Count,
                TotalBookings = bookings.Count,
                TotalRevenue = bookings.Sum(b => b.Amount),
                AllUsers = users,
                AllBookings = bookings
            };

            return View(viewModel);
        }
    }
}
