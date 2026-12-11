using InventoryManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "Audio & Headphones", Description = "Wired and wireless headphones, earbuds, and speakers." },
                    new() { Name = "Computer Peripherals", Description = "Keyboards, mice, webcams, and desktop accessories." },
                    new() { Name = "Displays & Monitors", Description = "LED, IPS, and gaming monitors for office and home." },
                    new() { Name = "Networking", Description = "Routers, switches, access points, and Ethernet cables." },
                    new() { Name = "Storage Devices", Description = "External SSDs, HDDs, USB flash drives, and memory cards." },
                    new() { Name = "Smart Home (Unreferenced)", Description = "Smart plugs, sensors, and lighting — currently no products." }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            if (!await context.Brands.AnyAsync())
            {
                var brands = new List<Brand>
                {
                    new() { Name = "LogiTech Pro", Description = "Precision peripherals and conferencing hardware." },
                    new() { Name = "SonicWave", Description = "High-fidelity consumer and studio audio gear." },
                    new() { Name = "ViewCore", Description = "High-refresh monitors and commercial displays." },
                    new() { Name = "NetPulse", Description = "Enterprise and home Wi-Fi networking solutions." },
                    new() { Name = "DataVault", Description = "Reliable solid-state and portable storage." },
                    new() { Name = "AeroHome (Unreferenced)", Description = "Connected home hardware — currently no products." }
                };
                context.Brands.AddRange(brands);
                await context.SaveChangesAsync();
            }

            if (!await context.Suppliers.AnyAsync())
            {
                var suppliers = new List<Supplier>
                {
                    new() { Name = "Apex Wholesale Distribution", Email = "orders@apexwholesale.example.com", Phone = "+1-555-0101" },
                    new() { Name = "Metro Tech Supply", Email = "sales@metrotech.example.com", Phone = "+1-555-0102" },
                    new() { Name = "Global Electronics Logistics", Email = "support@globalelec.example.com", Phone = "+1-555-0103" },
                    new() { Name = "Prime Office & IT Partners", Email = "contact@primeoffice.example.com", Phone = "+1-555-0104" },
                    new() { Name = "Northern Retail Distributors", Email = "info@northernretail.example.com", Phone = null },
                    new() { Name = "Horizon Direct (Unreferenced)", Email = "vendor@horizondirect.example.com", Phone = "+1-555-0106" }
                };
                context.Suppliers.AddRange(suppliers);
                await context.SaveChangesAsync();
            }

            if (!await context.Products.AnyAsync())
            {
                var catAudio = await context.Categories.FirstAsync(c => c.Name == "Audio & Headphones");
                var catPeriph = await context.Categories.FirstAsync(c => c.Name == "Computer Peripherals");
                var catDisplay = await context.Categories.FirstAsync(c => c.Name == "Displays & Monitors");
                var catNet = await context.Categories.FirstAsync(c => c.Name == "Networking");
                var catStorage = await context.Categories.FirstAsync(c => c.Name == "Storage Devices");

                var brandLogi = await context.Brands.FirstAsync(b => b.Name == "LogiTech Pro");
                var brandSonic = await context.Brands.FirstAsync(b => b.Name == "SonicWave");
                var brandView = await context.Brands.FirstAsync(b => b.Name == "ViewCore");
                var brandNet = await context.Brands.FirstAsync(b => b.Name == "NetPulse");
                var brandData = await context.Brands.FirstAsync(b => b.Name == "DataVault");

                var supApex = await context.Suppliers.FirstAsync(s => s.Name == "Apex Wholesale Distribution");
                var supMetro = await context.Suppliers.FirstAsync(s => s.Name == "Metro Tech Supply");
                var supGlobal = await context.Suppliers.FirstAsync(s => s.Name == "Global Electronics Logistics");
                var supPrime = await context.Suppliers.FirstAsync(s => s.Name == "Prime Office & IT Partners");
                var supNorth = await context.Suppliers.FirstAsync(s => s.Name == "Northern Retail Distributors");

                var products = new List<Product>
                {
                    new() { Name = "Studio Noise-Cancelling Headphones", SKU = "AUD-1001", Price = 149.99m, StockQuantity = 0, CategoryId = catAudio.Id, BrandId = brandSonic.Id, SupplierId = supApex.Id },
                    new() { Name = "Wireless Mechanical Keyboard", SKU = "PER-2001", Price = 89.50m, StockQuantity = 2, CategoryId = catPeriph.Id, BrandId = brandLogi.Id, SupplierId = supMetro.Id },
                    new() { Name = "27-Inch 4K IPS Monitor", SKU = "DSP-3001", Price = 329.00m, StockQuantity = 4, CategoryId = catDisplay.Id, BrandId = brandView.Id, SupplierId = supGlobal.Id },
                    new() { Name = "Wi-Fi 6 Dual-Band Router", SKU = "NET-4001", Price = 119.95m, StockQuantity = 5, CategoryId = catNet.Id, BrandId = brandNet.Id, SupplierId = supPrime.Id },
                    new() { Name = "1TB Portable NVMe SSD", SKU = "STR-5001", Price = 94.99m, StockQuantity = 18, CategoryId = catStorage.Id, BrandId = brandData.Id, SupplierId = supNorth.Id },
                    new() { Name = "Ergonomic Wireless Mouse", SKU = "PER-2002", Price = 45.00m, StockQuantity = 32, CategoryId = catPeriph.Id, BrandId = brandLogi.Id, SupplierId = supMetro.Id },
                    new() { Name = "USB-C Conference Speakerphone", SKU = "AUD-1002", Price = 129.00m, StockQuantity = 11, CategoryId = catAudio.Id, BrandId = brandSonic.Id, SupplierId = supApex.Id },
                    new() { Name = "24-Inch Full HD Office Monitor", SKU = "DSP-3002", Price = 179.99m, StockQuantity = 14, CategoryId = catDisplay.Id, BrandId = brandView.Id, SupplierId = supGlobal.Id },
                    new() { Name = "8-Port Gigabit Desktop Switch", SKU = "NET-4002", Price = 34.99m, StockQuantity = 25, CategoryId = catNet.Id, BrandId = brandNet.Id, SupplierId = supPrime.Id },
                    new() { Name = "2TB Desktop External HDD", SKU = "STR-5002", Price = 69.99m, StockQuantity = 9, CategoryId = catStorage.Id, BrandId = brandData.Id, SupplierId = supNorth.Id },
                    new() { Name = "1080p Autofocus Webcam", SKU = "PER-2003", Price = 59.99m, StockQuantity = 21, CategoryId = catPeriph.Id, BrandId = brandLogi.Id, SupplierId = supApex.Id },
                    new() { Name = "True Wireless Sport Earbuds", SKU = "AUD-1003", Price = 79.00m, StockQuantity = 16, CategoryId = catAudio.Id, BrandId = brandSonic.Id, SupplierId = supMetro.Id },
                    new() { Name = "256GB USB 3.2 Flash Drive", SKU = "STR-5003", Price = 24.50m, StockQuantity = 40, CategoryId = catStorage.Id, BrandId = brandData.Id, SupplierId = supPrime.Id }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
