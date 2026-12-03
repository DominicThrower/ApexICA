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
                new Event { EventId = 5, Title = "Wedding Reception", Date = new DateTime(2027, 3, 25) }
            );

            modelBuilder.Entity<Staff>().HasData(
                new Staff { StaffId = 1, FullName = "John Doe", Role = "Event Manager" },
                new Staff { StaffId = 2, FullName = "Jane Smith", Role = "Lead Chef" },
                new Staff { StaffId = 3, FullName = "Michael Johnson", Role = "Waiter" },
                new Staff { StaffId = 4, FullName = "Emily Davis", Role = "Waiter" },
                new Staff { StaffId = 5, FullName = "David Wilson", Role = "Chef" },
                new Staff { StaffId = 6, FullName = "Sarah Brown", Role = "Bartender" },
                new Staff { StaffId = 7, FullName = "James Taylor", Role = "Security" },
                new Staff { StaffId = 8, FullName = "Olivia Martinez", Role = "Photographer" },
                new Staff { StaffId = 9, FullName = "William Anderson", Role = "DJ" },
                new Staff { StaffId = 10, FullName = "Sophia Thomas", Role = "Event Coordinator" }
            );

            modelBuilder.Entity<Guest>().HasData(
                new Guest { GuestId = 1, Name = "Alice Johnson" },
                new Guest { GuestId = 2, Name = "Bob Smith" },
                new Guest { GuestId = 3, Name = "Charlie Brown" },
                new Guest { GuestId = 4, Name = "Diana Wilson" },
                new Guest { GuestId = 5, Name = "Eve Davis" },
                new Guest { GuestId = 6, Name = "Frank Miller" },
                new Guest { GuestId = 7, Name = "Grace Lee" },
                new Guest { GuestId = 8, Name = "Henry Clark" },
                new Guest { GuestId = 9, Name = "Isabella Lewis" },
                new Guest { GuestId = 10, Name = "Jack Walker" },
                new Guest { GuestId = 11, Name = "Karen Hall" },
                new Guest { GuestId = 12, Name = "Liam Allen" },
                new Guest { GuestId = 13, Name = "Mia Young" },
                new Guest { GuestId = 14, Name = "Noah King" },
                new Guest { GuestId = 15, Name = "Olivia Scott" }
            );

            modelBuilder.Entity<Staffing>().HasData(
                new Staffing { StaffId = 1, EventId = 1 },
                new Staffing { StaffId = 2, EventId = 1 },
                new Staffing { StaffId = 3, EventId = 1 },
                new Staffing { StaffId = 1, EventId = 2 },
                new Staffing { StaffId = 4, EventId = 2 },
                new Staffing { StaffId = 5, EventId = 2 },
                new Staffing { StaffId = 3, EventId = 3 },
                new Staffing { StaffId = 7, EventId = 3 },
                new Staffing { StaffId = 6, EventId = 3 },
                new Staffing { StaffId = 2, EventId = 4 },
                new Staffing { StaffId = 5, EventId = 4 },
                new Staffing { StaffId = 8, EventId = 4 },
                new Staffing { StaffId = 9, EventId = 4 },
                new Staffing { StaffId = 10, EventId = 5 },
                new Staffing { StaffId = 1, EventId = 5 },
                new Staffing { StaffId = 3, EventId = 5 },
                new Staffing { StaffId = 4, EventId = 5 }
            );
        }
    }
}