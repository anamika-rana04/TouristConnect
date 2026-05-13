using System.Collections.Generic;
using TouristConnect.Models;

namespace TouristConnect.Models
{
    public class AdminStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<User> AllUsers { get; set; } = new List<User>();
        public List<Booking> AllBookings { get; set; } = new List<Booking>();
    }
}
