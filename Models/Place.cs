using System;

namespace TouristConnect.Models
{
    public class Place
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? MapUrl { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime? VisitDate { get; set; }
    }
}
