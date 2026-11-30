using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Data
{
    public class EventDbContext : DbContext
    {
        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Staff> Staff { get; set; } = null!;
        public DbSet<Staffing> Staffings { get; set; } = null!;
        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<GuestBooking> GuestBookings { get; set; } = null!;
        private String DbPath { get; set; } = string.Empty;


        public EventDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "Apex.Events.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GuestBooking>()
                .HasKey(booking => new { booking.GuestId, booking.EventId });

            modelBuilder.Entity<GuestBooking>()
                .HasOne(booking => booking.Guest)
                .WithMany(guest => guest.Guestbookings)
                .HasForeignKey(booking => booking.GuestId);

            modelBuilder.Entity<GuestBooking>()
                .HasOne(booking => booking.Event)
                .WithMany(eventItem => eventItem.GuestBookings)
                .HasForeignKey(booking => booking.EventId);
        }
    }
}
