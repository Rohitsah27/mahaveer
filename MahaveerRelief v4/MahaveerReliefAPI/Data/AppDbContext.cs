// Data/AppDbContext.cs
using MahaveerReliefAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // ✅ Add Coupon Table
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // -------------------------
            // PRODUCT CONFIGURATION
            // -------------------------
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Product>()
                .Property(p => p.Stock)
                .HasDefaultValue(0);

            modelBuilder.Entity<Product>()
                .Property(p => p.Status)
                .HasDefaultValue("active");

            modelBuilder.Entity<Product>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");


            // -------------------------
            // ORDER CONFIGURATION
            // -------------------------
            modelBuilder.Entity<Order>()
                .Property(o => o.OrderNumber)
                .IsRequired(false);

            modelBuilder.Entity<Order>()
                .Property(o => o.Subtotal)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.Discount)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            modelBuilder.Entity<Order>()
                .Property(o => o.Total)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasDefaultValue("pending");

            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Order>()
                .Property(o => o.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");


            // -------------------------
            // ORDER ITEM CONFIGURATION
            // -------------------------
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasColumnType("decimal(10,2)");


            // -------------------------
            // COUPON CONFIGURATION
            // -------------------------
            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountValue)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MinOrderAmount)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.Status)
                .HasDefaultValue("active");

            modelBuilder.Entity<Coupon>()
                .Property(c => c.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");


            base.OnModelCreating(modelBuilder);
        }
    }
}
