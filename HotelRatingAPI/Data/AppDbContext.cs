using Microsoft.EntityFrameworkCore;
using HotelRatingAPI.Models;

namespace HotelRatingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hotel>(b =>
            {
                b.Property(p => p.HotelId).UseIdentityColumn(seed: 101, increment: 1);
                b.Property(p => p.HotelName).HasMaxLength(30).IsRequired();
                b.Property(p => p.ContactInfo).HasMaxLength(40).IsRequired();
            });

            modelBuilder.Entity<Rating>().HasData(
                new Rating { RatingId = 1, RatingValue = "5 star" },
                new Rating { RatingId = 2, RatingValue = "4 star" },
                new Rating { RatingId = 3, RatingValue = "3 star" }
            );
        }
    }
}
