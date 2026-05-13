namespace TouristConnect.Models
{
    public class Guide
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
