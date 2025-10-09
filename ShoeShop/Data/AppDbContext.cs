using Microsoft.EntityFrameworkCore;
using ShoeShop.Models;

namespace ShoeShop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // 📦 Tables
        public DbSet<Shoe> Shoes { get; set; }
        public DbSet<ShoeColorVariation> ShoeColorVariations { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        // ⚙️ Configure relationships and seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🧩 Relationships
            modelBuilder.Entity<Shoe>()
                .HasOne(s => s.Supplier)
                .WithMany(su => su.Shoes)
                .HasForeignKey(s => s.SupplierId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(p => p.Shoe)
                .WithMany()
                .HasForeignKey(p => p.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🧾 Seed sample data
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Name = "Acme Shoes Co.", ContactNumber = "0917-000-1111", Address = "Manila" },
                new Supplier { Id = 2, Name = "Beta Supply", ContactNumber = "0917-222-3333", Address = "Cebu" }
            );
        }
    }
}
