using Anvidha.Domain.Entities;
using Anvidha.Infrastructure.Data;
using Anvidha.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Anvidha.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.MigrateAsync();

            // Check if already seeded
            if (context.Roles.Any()) return;

            // Seed Roles
            var adminRole = new Role { Name = "Admin" };
            var customerRole = new Role { Name = "Customer" };
            context.Roles.AddRange(adminRole, customerRole);
            await context.SaveChangesAsync();

            // Seed Admin User
            var adminUser = new User
            {
                FullName = "Admin User",
                Email = "admin@anvidha.com",
                PasswordHash = PasswordHasher.HashPassword("Admin@123#"),
                PhoneNumber = "9885523230"
            };
            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            // Assign Admin Role
            var adminUserRole = new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id };
            context.UserRoles.Add(adminUserRole);

            // Create Cart and Wishlist for Admin
            var adminCart = new Cart { UserId = adminUser.Id };
            var adminWishlist = new Wishlist { UserId = adminUser.Id };
            context.Carts.Add(adminCart);
            context.Wishlists.Add(adminWishlist);

            // Seed Brands
            var brands = new[]
            {
             new Brand { Name = "Tektronix", Description = "Test & Measurement Equipment" },
             new Brand { Name = "Pacific Power", Description = "AC/DC Power Supplies" },
             new Brand { Name = "Magna-Power", Description = "High Power DC Supplies" },
             new Brand { Name = "ZES Zimmer", Description = "Precision Power Analyzers" },
             new Brand { Name = "Pico", Description = "PC Oscilloscopes" },
             new Brand { Name = "Digilent", Description = "Data Acquisition Systems" },
             new Brand { Name = "Fluke", Description = "Multimeters & Electrical Tools" }
            };
            context.Brands.AddRange(brands);
            await context.SaveChangesAsync();


            // Seed Categories
            var electronics = new Category { Name = "Electronics", Description = "Electronic devices and gadgets" };
            context.Categories.AddRange(electronics);
            await context.SaveChangesAsync();

            // Seed SubCategories
            var mobiles = new Category { Name = "Fluke", ParentCategoryId = electronics.Id };
            var laptops = new Category { Name = "motors", ParentCategoryId = electronics.Id };
            context.Categories.AddRange(mobiles, laptops);
            await context.SaveChangesAsync();

            // Seed Products (Test & Measurement Equipment)
            var products = new[]
            {
                new Product
                {
            Name = "Tektronix MSO 2000",
        Description = "Mixed Signal Oscilloscope, 100 MHz, 1 GS/s.",
        SKU = "TEK-MSO2000-001",
        Price = 310000,
        DiscountPrice = 275000,
        StockQuantity = 10,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Tektronix").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "Pacific Power AFX",
        Description = "Programmable AC/DC Source 15 kVA.",
        SKU = "PAC-AFX-001",
        Price = 1000000,
        DiscountPrice = 940000,
        StockQuantity = 5,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Pacific Power").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "Magna-Power TS Series",
        Description = "Programmable DC Power Supply, 5 kW–100 kW.",
        SKU = "MAG-TS-001",
        Price = 840000,
        DiscountPrice = 780000,
        StockQuantity = 5,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Magna-Power").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "ZES Zimmer LMG671",
        Description = "Power Analyzer, 7 channels, DC–10 MHz.",
        SKU = "ZES-LMG671-001",
        Price = 1320000,
        DiscountPrice = 1250000,
        StockQuantity = 4,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "ZES Zimmer").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "PicoScope 6000 Series",
        Description = "PC Oscilloscope, 1 GHz, USB 3.0.",
        SKU = "PICO-6000-001",
        Price = 210000,
        DiscountPrice = 190000,
        StockQuantity = 10,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Pico").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "Digilent Data Logger",
        Description = "USB Data Acquisition System.",
        SKU = "DIG-DATALOGGER-001",
        Price = 130000,
        DiscountPrice = 110000,
        StockQuantity = 15,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Digilent").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    },
    new Product
    {
        Name = "Fluke 101 Digital Multimeter",
        Description = "6000 Counts Volt Meter, AC/DC Voltage, Resistance, Continuity.",
        SKU = "FLUKE-101-001",
        Price = 5400,
        DiscountPrice = 4299,
        StockQuantity = 150,
        ContactNumber = "+91 9885523230",
        BrandId = brands.First(b => b.Name == "Fluke").Id,
        CategoryId = electronics.Id,
        IsAvailable = true
    }
};

            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            Console.WriteLine("Database seeded successfully!");
        }
    }
}

