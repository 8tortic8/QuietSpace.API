using CyberCafe.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberCafe.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);

                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.Username).IsUnique();

                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Phone).HasMaxLength(20);
                entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
                entity.Property(u => u.Balance).HasPrecision(18, 2).HasDefaultValue(0);
                entity.Property(u => u.Role).HasMaxLength(20).IsRequired().HasDefaultValue("User");
                entity.Property(u => u.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Zone>(entity =>
            {
                entity.ToTable("Zones");
                entity.HasKey(z => z.Id);

                entity.Property(z => z.Name).HasMaxLength(100).IsRequired();
                entity.Property(z => z.Description).HasMaxLength(500).IsRequired();
                entity.Property(z => z.ZoneType).HasMaxLength(20).IsRequired();
                entity.Property(z => z.PricePerHour).HasPrecision(18, 2).IsRequired();
                entity.Property(z => z.ImageUrl).HasMaxLength(255);
                entity.Property(z => z.IsAvailable).IsRequired().HasDefaultValue(true);
                entity.Property(z => z.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Bookings");
                entity.HasKey(b => b.Id);

                entity.Property(b => b.TotalPrice).HasPrecision(18, 2).IsRequired();
                entity.Property(b => b.Status).HasMaxLength(20).IsRequired().HasDefaultValue("Active");
                entity.Property(b => b.CreatedAt).IsRequired();

                entity.HasOne(b => b.User)
                    .WithMany(u => u.Bookings)
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(b => b.Zone)
                    .WithMany(z => z.Bookings)
                    .HasForeignKey(b => b.ZoneId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.ToTable("MenuItems");
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Name).HasMaxLength(100).IsRequired();
                entity.Property(m => m.Description).HasMaxLength(500).IsRequired();
                entity.Property(m => m.Price).HasPrecision(18, 2).IsRequired();
                entity.Property(m => m.Category).HasMaxLength(50).IsRequired();
                entity.Property(m => m.ImageUrl).HasMaxLength(255);
                entity.Property(m => m.IsAvailable).IsRequired().HasDefaultValue(true);
                entity.Property(m => m.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.ToTable("SubscriptionPlans");
                entity.HasKey(sp => sp.Id);

                entity.Property(sp => sp.Name).HasMaxLength(100).IsRequired();
                entity.Property(sp => sp.Description).HasMaxLength(500).IsRequired();
                entity.Property(sp => sp.PlanType).HasMaxLength(20).IsRequired();
                entity.Property(sp => sp.Price).HasPrecision(18, 2).IsRequired();
                entity.Property(sp => sp.IsActive).IsRequired().HasDefaultValue(true);
                entity.Property(sp => sp.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<UserSubscription>(entity =>
            {
                entity.ToTable("UserSubscriptions");
                entity.HasKey(us => us.Id);

                entity.Property(us => us.Status).HasMaxLength(20).IsRequired().HasDefaultValue("Active");
                entity.Property(us => us.CreatedAt).IsRequired();

                entity.HasOne(us => us.User)
                    .WithMany(u => u.Subscriptions)
                    .HasForeignKey(us => us.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(us => us.Plan)
                    .WithMany(p => p.UserSubscriptions)
                    .HasForeignKey(us => us.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}