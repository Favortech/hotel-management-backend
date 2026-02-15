using HotelManagementDomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementInfrastructure.Data
{
    public class HotelDbContext(DbContextOptions<HotelDbContext> options) : DbContext(options)
    {
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomCategory> RoomCategories { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Room>()
        //        .HasMany(r => r.Amenities)
        //        .WithOne(a => a.Room)
        //        .OnDelete(DeleteBehavior.Cascade); // Enable cascading delete
        //}
    }
}
