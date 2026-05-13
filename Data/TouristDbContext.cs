using Microsoft.EntityFrameworkCore;
using TouristConnect.Models;

namespace TouristConnect.Data
{
    public class TouristDbContext : DbContext
    {
        public TouristDbContext(DbContextOptions<TouristDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Place> Places { get; set; }
        public DbSet<Guide> Guides { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed data for Hotels
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel { Id = 1, Name = "Ganga View Resort", Location = "Rishikesh", Price = 2500, ImageUrl = "/images/Hotel1.jpg" },
                new Hotel { Id = 2, Name = "Himalayan Stay", Location = "Rishikesh", Price = 1800, ImageUrl = "/images/hotel2.jpg" },
                new Hotel { Id = 3, Name = "Yoga Retreat Hotel", Location = "Rishikesh", Price = 3000, ImageUrl = "/images/hotel3.jpg" },
                new Hotel { Id = 4, Name = "River Side Inn", Location = "Rishikesh", Price = 2200, ImageUrl = "/images/hotel4.jpg" },
                new Hotel { Id = 5, Name = "Mountain Bliss Hotel", Location = "Rishikesh", Price = 2800, ImageUrl = "/images/hotel5.jpg" },
                new Hotel { Id = 6, Name = "Spiritual Stay Retreat", Location = "Rishikesh", Price = 3500, ImageUrl = "/images/hotel6.jpg" }
            );

            // Seed data for Places
            modelBuilder.Entity<Place>().HasData(
                new Place 
                { 
                    Id = 1, 
                    Name = "Lakshman Jhula", 
                    Description = "An iconic 450-feet long suspension bridge across the Ganges. It is a legendary landmark believed to be where Lord Lakshman crossed the river on jute ropes, offering breathtaking views of the Himalayas.", 
                    Category = "Bridge",
                    ImageUrl = "/images/laxmanJhula.jpg",
                    MapUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.123456789!2d78.3283!3d30.1306!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3909166f40000001%3A0x6b907578278f237f!2sLakshman%20Jhula!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin"
                },
                new Place 
                { 
                    Id = 2, 
                    Name = "Beatles Ashram", 
                    Description = "Also known as Chaurasi Kutia, this historic site is where the Beatles studied meditation in 1968. Now a beautiful ruin within a national park, it features vibrant murals and a serene atmosphere.", 
                    Category = "Historical",
                    ImageUrl = "/images/beatlesAsharm.jpg",
                    MapUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.5!2d78.31!3d30.11!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x390916365f583557%3A0x539c394c26425091!2sThe%20Beatles%20Ashram!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin"
                },
                new Place 
                { 
                    Id = 3, 
                    Name = "Triveni Ghat", 
                    Description = "The most sacred bathing spot in Rishikesh where three holy rivers meet. It is famous for the mesmerizing evening 'Ganga Aarti' ceremony filled with oil lamps, chants, and spiritual energy.", 
                    Category = "Religious",
                    ImageUrl = "/images/triveniGhat.jpg",
                    MapUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.8!2d78.29!3d30.10!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x39091617e47f717d%3A0xc3c6f49633e2b7e5!2sTriveni%20Ghat!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin"
                }
            );

            // Seed data for Guides
            modelBuilder.Entity<Guide>().HasData(
                new Guide { Id = 1, Name = "Rahul Sharma", Experience = "5 Years", Languages = "Hindi, English", Specialty = "River Rafting & Adventure Tours", ImageUrl = "/images/guide.jpg" },
                new Guide { Id = 2, Name = "Amit Negi", Experience = "8 Years", Languages = "Hindi, English, French", Specialty = "Spiritual & Ashram Tours", ImageUrl = "/images/guide2.jpg" },
                new Guide { Id = 3, Name = "Priya Bisht", Experience = "3 Years", Languages = "Hindi, English", Specialty = "Trekking & Nature Tours", ImageUrl = "/images/guide3.jpg" }
            );

            modelBuilder.Entity<Booking>()
                .Property(b => b.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}
