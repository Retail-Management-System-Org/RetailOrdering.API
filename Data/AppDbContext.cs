using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Models;

namespace RetailOrdering.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ── DbSets ──────────────────────────────────────────────
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<PackagingType> PackagingTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<CouponCode> CouponCodes { get; set; }
        public DbSet<LoyaltyPoints> LoyaltyPoints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Role ────────────────────────────────────────────
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.RoleId);
                entity.Property(r => r.RoleName).IsRequired().HasMaxLength(50);
            });

            // ── User ────────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.PhoneNumber).HasMaxLength(20);

                entity.HasOne(u => u.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Category ────────────────────────────────────────
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.CategoryId);
                entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.ImageUrl).HasMaxLength(255);
            });

            // ── Brand ───────────────────────────────────────────
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasKey(b => b.BrandId);
                entity.Property(b => b.BrandName).IsRequired().HasMaxLength(100);
                entity.Property(b => b.LogoUrl).HasMaxLength(255);
            });

            // ── PackagingType ───────────────────────────────────
            modelBuilder.Entity<PackagingType>(entity =>
            {
                entity.HasKey(p => p.PackagingId);
                entity.Property(p => p.PackagingName).IsRequired().HasMaxLength(50);
            });

            // ── Product ─────────────────────────────────────────
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.ProductId);
                entity.Property(p => p.ProductName).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Price).HasColumnType("decimal(10,2)");
                entity.Property(p => p.ImageUrl).HasMaxLength(255);

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Brand)
                      .WithMany(b => b.Products)
                      .HasForeignKey(p => p.BrandId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.PackagingType)
                      .WithMany(pt => pt.Products)
                      .HasForeignKey(p => p.PackagingId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Cart ────────────────────────────────────────────
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(c => c.CartId);

                entity.HasOne(c => c.User)
                      .WithOne(u => u.Cart)
                      .HasForeignKey<Cart>(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── CartItem ────────────────────────────────────────
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(ci => ci.CartItemId);
                entity.Property(ci => ci.UnitPrice).HasColumnType("decimal(10,2)");

                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.CartItems)
                      .HasForeignKey(ci => ci.CartId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Product)
                      .WithMany(p => p.CartItems)
                      .HasForeignKey(ci => ci.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── CouponCode ──────────────────────────────────────
            modelBuilder.Entity<CouponCode>(entity =>
            {
                entity.HasKey(c => c.CouponId);
                entity.Property(c => c.Code).IsRequired().HasMaxLength(50);
                entity.HasIndex(c => c.Code).IsUnique();
                entity.Property(c => c.DiscountPercent).HasColumnType("decimal(5,2)");
            });

            // ── Order ───────────────────────────────────────────
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.OrderId);
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(10,2)");
                entity.Property(o => o.DiscountAmount).HasColumnType("decimal(10,2)");
                entity.Property(o => o.FinalAmount).HasColumnType("decimal(10,2)");
                entity.Property(o => o.Status).IsRequired().HasMaxLength(50);
                entity.Property(o => o.DeliveryAddress).IsRequired();

                entity.HasOne(o => o.User)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Coupon)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CouponId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── OrderItem ───────────────────────────────────────
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.OrderItemId);
                entity.Property(oi => oi.UnitPrice).HasColumnType("decimal(10,2)");
                entity.Property(oi => oi.SubTotal).HasColumnType("decimal(10,2)");

                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(oi => oi.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(oi => oi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Promotion ───────────────────────────────────────
            modelBuilder.Entity<Promotion>(entity =>
            {
                entity.HasKey(p => p.PromotionId);
                entity.Property(p => p.Title).IsRequired().HasMaxLength(150);
                entity.Property(p => p.DiscountPercent).HasColumnType("decimal(5,2)");
            });

            // ── LoyaltyPoints ───────────────────────────────────
            modelBuilder.Entity<LoyaltyPoints>(entity =>
            {
                entity.HasKey(lp => lp.LoyaltyId);
                entity.HasIndex(lp => lp.UserId).IsUnique();

                entity.HasOne(lp => lp.User)
                      .WithOne(u => u.LoyaltyPoints)
                      .HasForeignKey<LoyaltyPoints>(lp => lp.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Seed Roles ──────────────────────────────────────
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Customer" }
            );

            // ── Seed Categories ─────────────────────────────────
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Pizza", Description = "Fresh baked pizzas" },
                new Category { CategoryId = 2, CategoryName = "Cold Drinks", Description = "Refreshing cold beverages" },
                new Category { CategoryId = 3, CategoryName = "Breads", Description = "Freshly baked breads" }
            );
        }
    }
}