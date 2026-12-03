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

            //Add Test Data
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Event>().HasData(
                new Event { EventId = 1, Title = "Annual Gala", Date = new DateTime(2026, 11, 15) },
                new Event { EventId = 2, Title = "Charity Auction", Date = new DateTime(2026, 12, 5) },
                new Event { EventId = 3, Title = "Corporate Retreat", Date = new DateTime(2027, 1, 20) },
                new Event { EventId = 4, Title = "Product Launch", Date = new DateTime(2027, 2, 10) },
                new Event { EventId = 5, Title = "Wedding Reception", Date = new DateTime(2027, 3, 25) },
                new Event { EventId = 6, Title = "Birthday Party", Date = new DateTime(2027, 4, 15) },
                new Event { EventId = 7, Title = "Music Festival", Date = new DateTime(2027, 5, 30) },
                new Event { EventId = 8, Title = "Art Exhibition", Date = new DateTime(2027, 6, 20) },
                new Event { EventId = 9, Title = "Film Premiere", Date = new DateTime(2027, 7, 10) },
                new Event { EventId = 10, Title = "Fashion Show", Date = new DateTime(2027, 8, 5) }
            );
        }
    }
}