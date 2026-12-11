using InventoryManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Brand> Brands => Set<Brand>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).IsRequired().HasMaxLength(120);
                entity.Property(p => p.SKU).IsRequired().HasMaxLength(40);
                entity.HasIndex(p => p.SKU).IsUnique();
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Brand)
                      .WithMany(b => b.Products)
                      .HasForeignKey(p => p.BrandId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Supplier)
                      .WithMany(s => s.Products)
                      .HasForeignKey(p => p.SupplierId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.Property(s => s.Name).IsRequired().HasMaxLength(120);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(254);
                entity.Property(s => s.Phone).HasMaxLength(30);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).IsRequired().HasMaxLength(80);
                entity.HasIndex(c => c.Name).IsUnique();
                entity.Property(c => c.Description).HasMaxLength(250);
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.Property(b => b.Name).IsRequired().HasMaxLength(80);
                entity.HasIndex(b => b.Name).IsUnique();
                entity.Property(b => b.Description).HasMaxLength(250);
            });
        }
    }
}
