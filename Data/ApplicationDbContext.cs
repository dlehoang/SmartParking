using Microsoft.EntityFrameworkCore;
using SmartParking.Models;

namespace SmartParking.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Vehicle> Vehicles { get; set; }

        public DbSet<ParkingLot> ParkingLots { get; set; }

        public DbSet<ParkingSlot> ParkingSlots { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Payment> Payments { get; set; }
    }
}