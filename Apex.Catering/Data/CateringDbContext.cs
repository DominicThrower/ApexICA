using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Data
{
    public class CateringDbContext : DbContext
    {
        public DbSet<Menu> Menus { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<FoodBooking> FoodBookings { get; set; }
        public DbSet<MenuFoodItem> MenuFoodItems { get; set; }
        private String DbPath { get; set; } = string.Empty;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenuFoodItem>()
                   .HasKey(mf => new { mf.MenuId, mf.FoodItemId });
            modelBuilder.Entity<MenuFoodItem>()
                   .HasOne(mf => mf.Menu)
                   .WithMany(m => m.MenuFoodItems)
                   .HasForeignKey(mf => mf.MenuId);
            modelBuilder.Entity<MenuFoodItem>()
                   .HasOne(mf => mf.FoodItem)
                   .WithMany(f => f.MenuFoodItems)
                   .HasForeignKey(mf => mf.FoodItemId);

            //Add Test Data
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<FoodItem>().HasData(
                new FoodItem { FoodItemId = 1, Description = "Chicken Sandwich", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 2, Description = "Veggie Wrap", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 3, Description = "Caesar Salad", UnitPrice = 6.49f },
                new FoodItem { FoodItemId = 4, Description = "BLT Sandwich", UnitPrice = 5.49f },
                new FoodItem { FoodItemId = 5, Description = "Tuna Salad", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 6, Description = "Grilled Chicken Salad", UnitPrice = 7.99f },
                new FoodItem { FoodItemId = 7, Description = "Turkey Club Sandwich", UnitPrice = 6.49f },
                new FoodItem { FoodItemId = 8, Description = "Veggie Burger", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 9, Description = "Fish Tacos", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 10, Description = "Beef Tacos", UnitPrice = 7.49f },
                new FoodItem { FoodItemId = 11, Description = "Chicken Wings", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 12, Description = "French Fries", UnitPrice = 2.99f },
                new FoodItem { FoodItemId = 13, Description = "Onion Rings", UnitPrice = 3.49f },
                new FoodItem { FoodItemId = 14, Description = "Caesar Dressing", UnitPrice = 1.99f },
                new FoodItem { FoodItemId = 15, Description = "Ranch Dressing", UnitPrice = 1.99f },
                new FoodItem { FoodItemId = 16, Description = "Blue Cheese Dressing", UnitPrice = 1.99f },
                new FoodItem { FoodItemId = 17, Description = "Garlic Bread", UnitPrice = 2.49f },
                new FoodItem { FoodItemId = 18, Description = "Mozzarella Sticks", UnitPrice = 3.49f },
                new FoodItem { FoodItemId = 19, Description = "Chicken Nuggets", UnitPrice = 4.49f },
                new FoodItem { FoodItemId = 20, Description = "Fish Fillets", UnitPrice = 5.49f }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu { MenuId = 1, MenuName = "Classic Lunch" },
                new Menu { MenuId = 2, MenuName = "Vegetarian Lunch" },
                new Menu { MenuId = 3, MenuName = "Family Feast" }
            );

            modelBuilder.Entity<MenuFoodItem>().HasData(
                new MenuFoodItem { MenuId = 1, FoodItemId = 1 },
                new MenuFoodItem { MenuId = 1, FoodItemId = 12 },
                new MenuFoodItem { MenuId = 1, FoodItemId = 17 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 2 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 3 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 8 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 11 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 12 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 18 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 19 }
            );

            modelBuilder.Entity<FoodBooking>().HasData(
                new FoodBooking { FoodBookingId = 1, ClientReferenceId = 1001, NumberOfGuests = 2, MenuId = 1 },
                new FoodBooking { FoodBookingId = 2, ClientReferenceId = 1002, NumberOfGuests = 4, MenuId = 2 },
                new FoodBooking { FoodBookingId = 3, ClientReferenceId = 1003, NumberOfGuests = 6, MenuId = 3 },
                new FoodBooking { FoodBookingId = 4, ClientReferenceId = 1004, NumberOfGuests = 3, MenuId = 1 }
            );
        }

        public CateringDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "Catering.db");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }
    }
}
