namespace TouristConnect.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public int Price { get; set; }

        public string? ImageUrl { get; set; }
    }
}